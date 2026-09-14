using System.Linq;
using LokrCharacterLoader;
using Xunit;

namespace LokrModding.Tests.CharacterLoader
{
	[Collection(RecruitPoolRegistryCollection.Name)]
	public sealed class TavernRecruitResolverTests
	{
		public TavernRecruitResolverTests()
		{
			RecruitPoolRegistry.Clear();
		}

		[Fact]
		public void GetOffers_NoRegistrations_ReturnsOnlyBuiltInVanillaCatalog()
		{
			var offers = TavernRecruitResolver.GetOffers("TavernNew");

			Assert.Equal(12, offers.Count);
			Assert.All(offers, o => Assert.False(o.NeedsCinematicBranch));
		}

		[Fact]
		public void GetOffers_CustomHeroRegistered_IsAddedAndNeedsCinematicBranch()
		{
			RecruitPoolRegistry.Register("MyCustomHero", new RecruitConfig
			{
				Mode = RecruitMode.All,
				RecruitCheckTag = "MyCustomHero",
				Properties = new RecruitPropertySet { GoldCost = 25, DialogText = "Care to join?" }
			});

			var offers = TavernRecruitResolver.GetOffers("TavernNew");
			var custom = offers.Single(o => o.HeroId == "MyCustomHero");

			Assert.Equal(13, offers.Count);
			Assert.True(custom.NeedsCinematicBranch);
			Assert.Equal(25, custom.GoldCost);
			Assert.Equal("Care to join?", custom.FlavorText);
			Assert.StartsWith("lokrRecruit:", custom.OptionKey);
		}

		[Fact]
		public void GetOffers_OverridingVanillaHeroId_ReplacesBuiltInDefault_AndKeepsVanillaOptionKey()
		{
			RecruitPoolRegistry.Register("OrcCleaver", new RecruitConfig
			{
				Mode = RecruitMode.All,
				ArchetypeId = "MinionOrcCleaver",
				Properties = new RecruitPropertySet { GoldCost = 200, DialogText = "Custom greeting" }
			});

			var offers = TavernRecruitResolver.GetOffers("TavernNew");
			var orcCleaver = offers.Single(o => o.HeroId == "OrcCleaver");

			Assert.Equal(12, offers.Count);
			Assert.Equal(200, orcCleaver.GoldCost);
			Assert.Equal("Custom greeting", orcCleaver.FlavorText);
			Assert.Equal("recruitOrcCleaver", orcCleaver.OptionKey);
			Assert.False(orcCleaver.NeedsCinematicBranch);
		}

		[Fact]
		public void GetOffers_WhitelistedForOtherTavernOnly_NotOfferedHere()
		{
			RecruitConfig config = new RecruitConfig { Mode = RecruitMode.Whitelist };
			config.Taverns.Add(new RecruitTavernEntry { TavernId = "SilveroakTavern", Properties = new RecruitPropertySet() });
			RecruitPoolRegistry.Register("SilveroakOnlyHero", config);

			var offers = TavernRecruitResolver.GetOffers("TavernNew");

			Assert.DoesNotContain(offers, o => o.HeroId == "SilveroakOnlyHero");
		}
	}
}
