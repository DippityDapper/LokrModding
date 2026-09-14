using System.Linq;
using LokrCharacterLoader;
using Xunit;

namespace LokrModding.Tests.CharacterLoader
{
	public sealed class VanillaTavernRecruitCatalogTests
	{
		[Fact]
		public void BuildOffers_TavernNew_HasTwelveConfirmedHeroes()
		{
			var offers = VanillaTavernRecruitCatalog.BuildOffers("TavernNew");

			Assert.Equal(12, offers.Count);
			Assert.Contains(offers, o => o.HeroId == "OrcCleaver" && o.ArchetypeId == "MinionOrcCleaver");
		}

		[Fact]
		public void BuildOffers_WastelandTavern_UsesLvl2Archetypes()
		{
			var offers = VanillaTavernRecruitCatalog.BuildOffers("WastelandTavern");
			var orcCleaver = offers.Single(o => o.HeroId == "OrcCleaver");

			Assert.Equal("MinionOrcCleaverLvl2", orcCleaver.ArchetypeId);
		}

		[Fact]
		public void BuildOffers_TavernNewAndSilveroak_ShareBaseArchetypes()
		{
			var atForest = VanillaTavernRecruitCatalog.BuildOffers("TavernNew").Single(o => o.HeroId == "OrcCleaver");
			var atSilveroak = VanillaTavernRecruitCatalog.BuildOffers("SilveroakTavern").Single(o => o.HeroId == "OrcCleaver");

			Assert.Equal("MinionOrcCleaver", atForest.ArchetypeId);
			Assert.Equal("MinionOrcCleaver", atSilveroak.ArchetypeId);
		}

		[Fact]
		public void BuildOffers_EveryEntry_ReusesAVanillaOptionKey()
		{
			var offers = VanillaTavernRecruitCatalog.BuildOffers("TavernNew");

			Assert.All(offers, o => Assert.False(string.IsNullOrEmpty(o.VanillaOptionKey)));
			Assert.All(offers, o => Assert.False(o.NeedsCinematicBranch));
		}

		[Fact]
		public void BuildOffers_EveryEntry_IsFreeByDefault()
		{
			var offers = VanillaTavernRecruitCatalog.BuildOffers("TavernNew");

			Assert.All(offers, o => Assert.Equal(0, o.GoldCost));
			Assert.All(offers, o => Assert.Equal(0, o.GemCost));
		}
	}
}
