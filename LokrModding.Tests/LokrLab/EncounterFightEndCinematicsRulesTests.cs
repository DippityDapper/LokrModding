using LokrLab.Encounter;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class EncounterFightEndCinematicsRulesTests
	{
		[Theory]
		[InlineData(false, false, false, false)]
		[InlineData(false, true, false, false)]
		[InlineData(false, false, true, false)]
		[InlineData(true, true, false, false)]
		[InlineData(true, false, false, true)]
		[InlineData(true, true, true, true)]
		[InlineData(true, false, true, true)]
		public void NeedsOnEnd_LabEmptyArenaOrMissingKey(
			bool labLive, bool hasOnEnd, bool emptyArena, bool expected)
		{
			Assert.Equal(expected, EncounterFightEndCinematicsRules.NeedsOnEnd(labLive, hasOnEnd, emptyArena));
		}

		[Theory]
		[InlineData(false, false, false, false)]
		[InlineData(false, true, false, false)]
		[InlineData(false, false, true, false)]
		[InlineData(true, true, false, false)]
		[InlineData(true, false, false, true)]
		[InlineData(true, true, true, true)]
		[InlineData(true, false, true, true)]
		public void NeedsOnLose_LabEmptyArenaOrMissingKey(
			bool labLive, bool hasOnLose, bool emptyArena, bool expected)
		{
			Assert.Equal(expected, EncounterFightEndCinematicsRules.NeedsOnLose(labLive, hasOnLose, emptyArena));
		}

		[Theory]
		[InlineData(false, false)]
		[InlineData(true, true)]
		public void SuppressVanillaEndCinematics_OnlyWhileEmbedIsActive(bool embedActive, bool expected)
		{
			Assert.Equal(expected, EncounterFightEndCinematicsRules.SuppressVanillaEndCinematics(embedActive));
		}
	}
}
