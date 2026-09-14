using System.Linq;
using LokrCharacterLoader;
using Xunit;

namespace LokrModding.Tests.CharacterLoader
{
	/// <summary>
	/// Shared xUnit collection for every test class that mutates the static
	/// <see cref="RecruitPoolRegistry"/> -- xUnit runs different test classes in parallel by
	/// default, and this registry has no per-test isolation, so two such classes running
	/// concurrently can interleave Clear()/Register() calls and leak state between tests
	/// (confirmed: flaky failures in <see cref="RecruitPoolRegistryTests"/> once
	/// <c>TavernRecruitResolverTests</c> was added). Every class touching the registry must
	/// carry <c>[Collection(Name)]</c> to force sequential execution.
	/// </summary>
	[CollectionDefinition(Name)]
	public sealed class RecruitPoolRegistryCollection
	{
		internal const string Name = "RecruitPoolRegistry";
	}

	[Collection(RecruitPoolRegistryCollection.Name)]
	public sealed class RecruitPoolRegistryTests
	{
		public RecruitPoolRegistryTests()
		{
			RecruitPoolRegistry.Clear();
		}

		[Fact]
		public void AllMode_EligibleAtAnyTavern()
		{
			RecruitPoolRegistry.Register("MinionKnight", new RecruitConfig
			{
				Mode = RecruitMode.All,
				Properties = new RecruitPropertySet { GoldCost = 50 }
			});

			var atForest = RecruitPoolRegistry.GetEligibleRecruits("TavernNew");
			var atSilveroak = RecruitPoolRegistry.GetEligibleRecruits("SilveroakTavern");

			Assert.Equal("MinionKnight", Assert.Single(atForest).HeroId);
			Assert.Equal(50, Assert.Single(atForest).Properties.GoldCost);
			Assert.Equal("MinionKnight", Assert.Single(atSilveroak).HeroId);
		}

		[Fact]
		public void WhitelistMode_OnlyEligibleAtListedTaverns_WithPerTavernProperties()
		{
			RecruitConfig config = new RecruitConfig { Mode = RecruitMode.Whitelist };
			config.Taverns.Add(new RecruitTavernEntry { TavernId = "TavernNew", Properties = new RecruitPropertySet { GoldCost = 50 } });
			RecruitPoolRegistry.Register("MinionRanger", config);

			var atForest = RecruitPoolRegistry.GetEligibleRecruits("TavernNew");
			var atSilveroak = RecruitPoolRegistry.GetEligibleRecruits("SilveroakTavern");

			Assert.Equal(50, Assert.Single(atForest).Properties.GoldCost);
			Assert.Empty(atSilveroak);
		}

		[Fact]
		public void BlacklistMode_EligibleEverywhereExceptExcluded()
		{
			RecruitConfig config = new RecruitConfig
			{
				Mode = RecruitMode.Blacklist,
				Properties = new RecruitPropertySet { GoldCost = 10 }
			};
			config.ExcludedTavernIds.Add("WastelandTavern");
			RecruitPoolRegistry.Register("MinionSorceress", config);

			Assert.Single(RecruitPoolRegistry.GetEligibleRecruits("TavernNew"));
			Assert.Single(RecruitPoolRegistry.GetEligibleRecruits("SilveroakTavern"));
			Assert.Empty(RecruitPoolRegistry.GetEligibleRecruits("WastelandTavern"));
		}

		[Fact]
		public void Register_SameHeroIdTwice_LastWriteWins()
		{
			RecruitPoolRegistry.Register("MinionKnight", new RecruitConfig { Mode = RecruitMode.All, Properties = new RecruitPropertySet { GoldCost = 10 } });
			RecruitPoolRegistry.Register("MinionKnight", new RecruitConfig { Mode = RecruitMode.All, Properties = new RecruitPropertySet { GoldCost = 20 } });

			Assert.Equal(20, RecruitPoolRegistry.Get("MinionKnight").Properties.GoldCost);
		}

		[Fact]
		public void Clear_RemovesEveryRegistration()
		{
			RecruitPoolRegistry.Register("MinionKnight", new RecruitConfig());
			RecruitPoolRegistry.Clear();

			Assert.Empty(RecruitPoolRegistry.RegisteredHeroIds);
			Assert.Empty(RecruitPoolRegistry.GetEligibleRecruits("TavernNew"));
		}

		[Fact]
		public void GetEligibleRecruits_NoArchetypeIdSet_FallsBackToHeroId()
		{
			RecruitPoolRegistry.Register("CustomHero", new RecruitConfig { Mode = RecruitMode.All, Properties = new RecruitPropertySet() });

			RecruitPoolRegistry.Entry entry = Assert.Single(RecruitPoolRegistry.GetEligibleRecruits("TavernNew"));

			Assert.Equal("CustomHero", entry.HeroId);
			Assert.Equal("CustomHero", entry.ArchetypeId);
		}

		[Fact]
		public void GetEligibleRecruits_ArchetypeIdSet_UsesItInsteadOfHeroId()
		{
			// Real vanilla mismatch confirmed in-game 2026-08-18: roster id "OrcCleaver" vs the
			// archetype id CreateHero/ShowTeamManage actually need, "MinionOrcCleaver".
			RecruitPoolRegistry.Register("OrcCleaver", new RecruitConfig
			{
				Mode = RecruitMode.All,
				ArchetypeId = "MinionOrcCleaver",
				Properties = new RecruitPropertySet()
			});

			RecruitPoolRegistry.Entry entry = Assert.Single(RecruitPoolRegistry.GetEligibleRecruits("TavernNew"));

			Assert.Equal("OrcCleaver", entry.HeroId);
			Assert.Equal("MinionOrcCleaver", entry.ArchetypeId);
		}

		[Fact]
		public void GetEligibleRecruits_NoRecruitCheckTagSet_FallsBackToArchetypeId()
		{
			RecruitPoolRegistry.Register("OrcCleaver", new RecruitConfig
			{
				Mode = RecruitMode.All,
				ArchetypeId = "MinionOrcCleaver",
				Properties = new RecruitPropertySet()
			});

			RecruitPoolRegistry.Entry entry = Assert.Single(RecruitPoolRegistry.GetEligibleRecruits("TavernNew"));

			Assert.Equal("MinionOrcCleaver", entry.RecruitCheckTag);
		}

		[Fact]
		public void GetEligibleRecruits_RecruitCheckTagSet_UsesItInsteadOfArchetypeId()
		{
			RecruitPoolRegistry.Register("OrcCleaver", new RecruitConfig
			{
				Mode = RecruitMode.All,
				ArchetypeId = "MinionOrcCleaver",
				RecruitCheckTag = "OrcCleaver",
				Properties = new RecruitPropertySet()
			});

			RecruitPoolRegistry.Entry entry = Assert.Single(RecruitPoolRegistry.GetEligibleRecruits("TavernNew"));

			Assert.Equal("OrcCleaver", entry.RecruitCheckTag);
		}

		[Fact]
		public void GetEligibleRecruits_MultipleHeroes_ReturnsOnlyEligibleOnes()
		{
			RecruitPoolRegistry.Register("AllHero", new RecruitConfig { Mode = RecruitMode.All, Properties = new RecruitPropertySet() });
			RecruitConfig whitelistOnlySilveroak = new RecruitConfig { Mode = RecruitMode.Whitelist };
			whitelistOnlySilveroak.Taverns.Add(new RecruitTavernEntry { TavernId = "SilveroakTavern", Properties = new RecruitPropertySet() });
			RecruitPoolRegistry.Register("SilveroakOnlyHero", whitelistOnlySilveroak);

			var atForest = RecruitPoolRegistry.GetEligibleRecruits("TavernNew").Select(e => e.HeroId).ToList();

			Assert.Contains("AllHero", atForest);
			Assert.DoesNotContain("SilveroakOnlyHero", atForest);
		}
	}
}
