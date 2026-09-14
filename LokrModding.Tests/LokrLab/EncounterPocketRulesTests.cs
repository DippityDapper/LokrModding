using System.Collections.Generic;
using LokrLab.Encounter;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class EncounterPocketRulesTests
	{
		[Fact]
		public void MusicCue_PrefersPocketNodeOverTrigger()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Pockets.Add(new EncounterPocketModel { Id = "island", Music = "music/pocket.wav" });
			file.Triggers.Add(new EncounterTriggerModel
			{
				Id = "gate",
				PocketKey = "island",
				Music = "music/trigger.wav"
			});

			Assert.Equal("music/pocket.wav", EncounterPocketRules.MusicCue(file, "island"));
		}

		[Fact]
		public void MusicCue_DoesNotReadTriggerFields()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Triggers.Add(new EncounterTriggerModel
			{
				Id = "gate",
				PocketKey = "island",
				Music = "music/gate.wav"
			});

			Assert.Null(EncounterPocketRules.MusicCue(file, "island"));
		}

		[Fact]
		public void CinematicCue_DoesNotReadTriggerFields()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Triggers.Add(new EncounterTriggerModel
			{
				Id = "gate",
				PocketKey = "island",
				Cinematic = "cinematic_1"
			});

			Assert.Null(EncounterPocketRules.CinematicCue(file, "island"));
		}

		[Fact]
		public void EnsureFromLegacy_CreatesPocketAndCopiesTriggerCues()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Combatants.Add(new EncounterCombatantModel
			{
				Id = "bandit",
				Side = EncounterFileModel.BadSide,
				Pocket = "island"
			});
			file.Triggers.Add(new EncounterTriggerModel
			{
				Id = "gate",
				PocketKey = "island",
				Music = "music/gate.wav",
				Cinematic = "intro"
			});

			EncounterPocketRules.EnsureFromLegacy(file);

			EncounterPocketModel pocket = EncounterPocketRules.Find(file, "island");
			Assert.NotNull(pocket);
			Assert.Equal("music/gate.wav", pocket.Music);
			Assert.Equal("intro", pocket.Cinematic);
			Assert.Equal(string.Empty, file.Triggers[0].Music);
			Assert.Equal(string.Empty, file.Triggers[0].Cinematic);
		}

		[Fact]
		public void EnsureFromLegacy_FillsEmptyPocketFromTriggerThenStrips()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Pockets.Add(new EncounterPocketModel { Id = "island" });
			file.Triggers.Add(new EncounterTriggerModel
			{
				Id = "gate",
				PocketKey = "island",
				Music = "music/gate.wav",
				Cinematic = "intro"
			});

			EncounterPocketRules.EnsureFromLegacy(file);

			Assert.Single(file.Pockets);
			Assert.Equal("music/gate.wav", file.Pockets[0].Music);
			Assert.Equal("intro", file.Pockets[0].Cinematic);
			Assert.Equal(string.Empty, file.Triggers[0].Music);
			Assert.Equal(string.Empty, file.Triggers[0].Cinematic);
		}

		[Fact]
		public void EnsureFromLegacy_DoesNotOverwriteExistingPocket()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Pockets.Add(new EncounterPocketModel { Id = "island", Music = "music/kept.wav" });
			file.Triggers.Add(new EncounterTriggerModel
			{
				Id = "gate",
				PocketKey = "island",
				Music = "music/gate.wav"
			});

			EncounterPocketRules.EnsureFromLegacy(file);

			Assert.Single(file.Pockets);
			Assert.Equal("music/kept.wav", file.Pockets[0].Music);
		}

		[Fact]
		public void Rename_CascadesCombatantAndTrigger()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			Assert.True(EncounterPocketRules.Add(file, "island"));
			file.Combatants.Add(new EncounterCombatantModel { Id = "a", Pocket = "island" });
			file.Triggers.Add(new EncounterTriggerModel { Id = "gate", PocketKey = "island" });

			Assert.True(EncounterPocketRules.Rename(file, "island", "shore"));
			Assert.Equal("shore", file.Combatants[0].Pocket);
			Assert.Equal("shore", file.Triggers[0].PocketKey);
			Assert.Null(EncounterPocketRules.Find(file, "island"));
		}

		[Fact]
		public void MarkTriggersFired_AddsEveryTriggerForThatPocket()
		{
			List<EncounterTriggerModel> catalog = new List<EncounterTriggerModel>
			{
				new EncounterTriggerModel { Id = "a", PocketKey = "island" },
				new EncounterTriggerModel { Id = "b", PocketKey = "other" },
				new EncounterTriggerModel { Id = "c", PocketKey = "island" }
			};
			HashSet<string> fired = new HashSet<string>(System.StringComparer.Ordinal);
			EncounterPocketRules.MarkTriggersFired(catalog, "island", fired);
			Assert.Contains("a", fired);
			Assert.Contains("c", fired);
			Assert.DoesNotContain("b", fired);
		}

		[Fact]
		public void PocketOwnsTrigger_WhenPocketKeyIsSet()
		{
			Assert.False(EncounterPocketRules.PocketOwnsTrigger(new EncounterTriggerModel { Id = "a" }));
			Assert.True(EncounterPocketRules.PocketOwnsTrigger(
				new EncounterTriggerModel { Id = "a", PocketKey = "island" }));
		}

		[Fact]
		public void Remove_ClearsCombatantAndTriggerReferences()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			Assert.True(EncounterPocketRules.Add(file, "island"));
			file.Combatants.Add(new EncounterCombatantModel { Id = "a", Pocket = "island" });
			file.Triggers.Add(new EncounterTriggerModel { Id = "gate", PocketKey = "island" });

			Assert.True(EncounterPocketRules.Remove(file, "island"));
			Assert.Equal(string.Empty, file.Combatants[0].Pocket);
			Assert.Equal(string.Empty, file.Triggers[0].PocketKey);
			Assert.Empty(file.Pockets);
		}
	}
}
