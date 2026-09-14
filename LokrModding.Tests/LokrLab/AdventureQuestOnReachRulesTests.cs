using LokrLab.Adventure;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class AdventureQuestOnReachRulesTests
	{
		[Fact]
		public void RoomVariants_AreTheFourWolfRoadRolls()
		{
			Assert.Equal(new[] { "1", "2", "3", "4" }, AdventureQuestOnReachRules.RoomVariants);
		}

		[Fact]
		public void PickRoomVariant_WrapsIntoRange()
		{
			Assert.Equal("1", AdventureQuestOnReachRules.PickRoomVariant(0));
			Assert.Equal("4", AdventureQuestOnReachRules.PickRoomVariant(3));
			Assert.Equal("1", AdventureQuestOnReachRules.PickRoomVariant(4));
			Assert.Equal("4", AdventureQuestOnReachRules.PickRoomVariant(-1));
		}

		[Fact]
		public void DiffVariantValue_MatchesWolfRoadLua()
		{
			Assert.Equal("0", AdventureQuestOnReachRules.DiffVariantValue(false));
			Assert.Equal("1", AdventureQuestOnReachRules.DiffVariantValue(true));
		}

		[Fact]
		public void ContextKeys_MatchCheckCanSpawnAndLua()
		{
			Assert.Equal("variant", AdventureQuestOnReachRules.VariantContextKey);
			Assert.Equal("diffVariant", AdventureQuestOnReachRules.DiffVariantContextKey);
		}

		[Fact]
		public void EndsAdventureOnWin_OnlyTheReservedBossNode()
		{
			Assert.True(AdventureQuestOnReachRules.EndsAdventureOnWin(AdventureMapRules.BossNodeId));
			Assert.False(AdventureQuestOnReachRules.EndsAdventureOnWin(AdventureMapRules.StartNodeId));
			Assert.False(AdventureQuestOnReachRules.EndsAdventureOnWin("plains1"));
			Assert.False(AdventureQuestOnReachRules.EndsAdventureOnWin(null));
			Assert.False(AdventureQuestOnReachRules.EndsAdventureOnWin(string.Empty));
		}
	}
}
