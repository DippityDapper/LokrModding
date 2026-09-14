using LokrLab.Adventure;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class VanillaQuestPortsTests
	{
		[Fact]
		public void WolfRoad_MatchesVerifiedVanillaShape()
		{
			AdventureQuestModel quest = VanillaQuestPorts.WolfRoad();

			Assert.Equal("WolfRoad", quest.Id);
			Assert.Equal(VanillaQuestPorts.WolfRoadId, quest.Id);
			Assert.Equal("Combat", quest.Kind);
			Assert.Equal(new[] { "COMBAT", "EASY", "TERRAIN_PLAINS", "TERRAIN_WOODS" }, quest.Tags);
			Assert.Equal("combat_wolfRoad", quest.Encounter);
			Assert.Equal(string.Empty, quest.LabEncounterId);
			Assert.Equal(1f, quest.RevealDistance);
			Assert.Equal("MidWolf", quest.Visual);
		}

		[Fact]
		public void WolfRoad_RewardTiersMatchSampleLua()
		{
			AdventureQuestModel quest = VanillaQuestPorts.WolfRoad();

			Assert.Equal("low", quest.SimpleLootTier);
			Assert.Equal("low", quest.SimpleXpTier);
			Assert.Equal("lowHealing", quest.SimpleItemLootTableId);
			Assert.Equal("mid", quest.ComplexLootTier);
			Assert.Equal("mid", quest.ComplexXpTier);
			Assert.Equal("midHealing", quest.ComplexItemLootTableId);
			Assert.Equal("rewards.itemChance.mid", quest.ItemChanceKey);
			Assert.Equal("rewards.darkness.leave", quest.LeaveDarknessKey);
		}
	}
}
