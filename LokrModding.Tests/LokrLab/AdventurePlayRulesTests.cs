using LokrLab.Adventure;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class AdventurePlayRulesTests
	{
		[Theory]
		[InlineData("map")]
		[InlineData("MAP")]
		[InlineData("KRLegendsMap_Roguelike")]
		[InlineData("fight")]
		[InlineData("KRLegendsFightGameplay02")]
		[InlineData("comic")]
		[InlineData("KRLegendsComic")]
		public void Classify_InternalScenes(string sceneName)
		{
			Assert.Equal(AdventureTransitionKind.Internal, AdventurePlayRules.Classify(sceneName));
		}

		[Theory]
		[InlineData("victory")]
		[InlineData("defeat")]
		[InlineData("victoryArena")]
		[InlineData("KRLegendsVictory")]
		[InlineData("KRLegendsVictoryArena")]
		public void Classify_VictoryOrDefeat_ReturnsToMap(string sceneName)
		{
			Assert.Equal(AdventureTransitionKind.ReturnToMap, AdventurePlayRules.Classify(sceneName));
		}

		[Theory]
		[InlineData(null)]
		[InlineData("")]
		[InlineData("atlasGame")]
		[InlineData("KRLegendsAtlasScreen")]
		[InlineData("mainScreen")]
		[InlineData("KRLegendsMainMenu")]
		[InlineData("transition")]
		public void Classify_LeaveScenes(string sceneName)
		{
			Assert.Equal(AdventureTransitionKind.Leave, AdventurePlayRules.Classify(sceneName));
		}

		[Fact]
		public void RestoreSlotIndex_ReplacesTestSlotWithPlayerDefault()
		{
			Assert.Equal(1, AdventurePlayRules.RestoreSlotIndex(AdventurePlayRules.TestSlotIndex));
			Assert.Equal(2, AdventurePlayRules.RestoreSlotIndex(2));
			Assert.True(AdventurePlayRules.IsTestSlot(99));
			Assert.False(AdventurePlayRules.IsTestSlot(1));
		}
	}
}
