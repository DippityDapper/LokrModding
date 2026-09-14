using System.Collections.Generic;
using LokrLab.Encounter;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class EncounterCinematicMoveRulesTests
	{
		[Fact]
		public void TryPreview_RelativeUsesActorStartPlusDelta()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Combatants.Add(Placed("raider", EncounterFileModel.SourceUnit, 10, 4));
			EncounterCinematicStep step = new EncounterCinematicStep
			{
				Kind = EncounterCinematicStep.KindMove,
				Actor = "combatant:raider",
				DCol = -2,
				DRow = 1
			};

			Assert.True(EncounterCinematicMoveRules.TryPreview(file, step, out EncounterCinematicMoveRules.MovePreview preview));
			Assert.True(preview.HasStart);
			Assert.Equal(10, preview.StartCol);
			Assert.Equal(4, preview.StartRow);
			Assert.Equal(8, preview.DestCol);
			Assert.Equal(5, preview.DestRow);
			Assert.False(preview.Absolute);
		}

		[Fact]
		public void TryPreview_AbsoluteIgnoresDelta()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Combatants.Add(Placed("raider", EncounterFileModel.SourceUnit, 10, 4));
			EncounterCinematicStep step = new EncounterCinematicStep
			{
				Kind = EncounterCinematicStep.KindMove,
				Actor = "combatant:raider",
				Absolute = true,
				Col = 3,
				Row = 7,
				DCol = 99,
				DRow = 99
			};

			Assert.True(EncounterCinematicMoveRules.TryPreview(file, step, out EncounterCinematicMoveRules.MovePreview preview));
			Assert.Equal(3, preview.DestCol);
			Assert.Equal(7, preview.DestRow);
			Assert.True(preview.Absolute);
			Assert.True(preview.HasStart);
		}

		[Fact]
		public void TryPreview_HeroUsesNthPlacedSpawn()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Combatants.Add(Placed("s1", EncounterFileModel.SourceSpawn, 1, 2));
			file.Combatants.Add(new EncounterCombatantModel
			{
				Id = "s_unplaced",
				Source = EncounterFileModel.SourceSpawn
			});
			file.Combatants.Add(Placed("s2", EncounterFileModel.SourceSpawn, 8, 9));
			EncounterCinematicStep step = new EncounterCinematicStep
			{
				Kind = EncounterCinematicStep.KindMove,
				Actor = "hero:2",
				DCol = 1,
				DRow = 0
			};

			Assert.True(EncounterCinematicMoveRules.TryPreview(file, step, out EncounterCinematicMoveRules.MovePreview preview));
			Assert.Equal(8, preview.StartCol);
			Assert.Equal(9, preview.StartRow);
			Assert.Equal(9, preview.DestCol);
		}

		[Fact]
		public void TryPreview_CinematicTagMatchesPipeList()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			EncounterCombatantModel tagged = Placed("villager", EncounterFileModel.SourceUnit, 4, 4);
			tagged.CinematicIds = "heroPos1|villager";
			file.Combatants.Add(tagged);
			EncounterCinematicStep step = new EncounterCinematicStep
			{
				Kind = EncounterCinematicStep.KindMove,
				Actor = "cinematic:villager",
				DCol = 0,
				DRow = -1
			};

			Assert.True(EncounterCinematicMoveRules.TryPreview(file, step, out EncounterCinematicMoveRules.MovePreview preview));
			Assert.Equal(4, preview.StartCol);
			Assert.Equal(3, preview.DestRow);
		}

		[Fact]
		public void TryPreview_TriggerRelativeHasNoStart()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			EncounterCinematicStep step = new EncounterCinematicStep
			{
				Kind = EncounterCinematicStep.KindMove,
				Actor = EncounterCinematicMoveRules.TriggerId,
				DCol = 2,
				DRow = 0
			};

			Assert.False(EncounterCinematicMoveRules.TryPreview(file, step, out _));
		}

		[Fact]
		public void TryPreview_TriggerAbsoluteShowsDestWithoutStart()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			EncounterCinematicStep step = new EncounterCinematicStep
			{
				Kind = EncounterCinematicStep.KindMove,
				Actor = EncounterCinematicMoveRules.TriggerId,
				Absolute = true,
				Col = 12,
				Row = 8
			};

			Assert.True(EncounterCinematicMoveRules.TryPreview(file, step, out EncounterCinematicMoveRules.MovePreview preview));
			Assert.False(preview.HasStart);
			Assert.Equal(12, preview.DestCol);
			Assert.Equal(8, preview.DestRow);
		}

		[Fact]
		public void CollectMoves_WalksNestedGroups()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Combatants.Add(Placed("hero_slot", EncounterFileModel.SourceSpawn, 0, 0));
			EncounterCinematicModel cinematic = new EncounterCinematicModel
			{
				Id = "intro",
				Steps = new List<EncounterCinematicStep>
				{
					new EncounterCinematicStep
					{
						Kind = EncounterCinematicStep.KindSequence,
						Children = new List<EncounterCinematicStep>
						{
							new EncounterCinematicStep
							{
								Kind = EncounterCinematicStep.KindMove,
								Actor = "hero:1",
								DCol = 2,
								DRow = 0
							},
							new EncounterCinematicStep { Kind = EncounterCinematicStep.KindWait, Seconds = 1f }
						}
					}
				}
			};

			List<EncounterCinematicMoveRules.MovePreview> moves =
				EncounterCinematicMoveRules.CollectMoves(file, cinematic);
			Assert.Single(moves);
			Assert.Equal(2, moves[0].DestCol);
		}

		[Fact]
		public void ApplyAbsolute_ConvertsCurrentRelativeDest()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Combatants.Add(Placed("raider", EncounterFileModel.SourceUnit, 5, 5));
			EncounterCinematicStep step = new EncounterCinematicStep
			{
				Kind = EncounterCinematicStep.KindMove,
				Actor = "combatant:raider",
				DCol = 3,
				DRow = -1
			};

			EncounterCinematicMoveRules.ApplyAbsolute(file, step);
			Assert.True(step.Absolute);
			Assert.Equal(8, step.Col);
			Assert.Equal(4, step.Row);

			EncounterCinematicMoveRules.ApplyRelative(file, step);
			Assert.False(step.Absolute);
			Assert.Equal(3, step.DCol);
			Assert.Equal(-1, step.DRow);
		}

		[Fact]
		public void IsTrigger_MatchesExactToken()
		{
			Assert.True(EncounterCinematicMoveRules.IsTrigger("trigger"));
			Assert.False(EncounterCinematicMoveRules.IsTrigger("trigger:1"));
			Assert.False(EncounterCinematicMoveRules.IsTrigger("hero:1"));
		}

		[Fact]
		public void IsNonTrigger_MatchesPrefix()
		{
			Assert.True(EncounterCinematicMoveRules.IsNonTrigger("nontrigger:1"));
			Assert.False(EncounterCinematicMoveRules.IsNonTrigger("trigger"));
			Assert.False(EncounterCinematicMoveRules.IsNonTrigger("hero:1"));
			Assert.False(EncounterCinematicMoveRules.IsNonTrigger(null));
		}

		[Fact]
		public void DestIsCurrent_AbsoluteSameHex()
		{
			Assert.True(EncounterCinematicMoveRules.DestIsCurrent(
				absolute: true, dCol: 9, dRow: 9, destCol: 4, destRow: 7, currentCol: 4, currentRow: 7));
			Assert.False(EncounterCinematicMoveRules.DestIsCurrent(
				absolute: true, dCol: 0, dRow: 0, destCol: 4, destRow: 7, currentCol: 4, currentRow: 8));
		}

		[Fact]
		public void DestIsCurrent_RelativeZeroDelta()
		{
			Assert.True(EncounterCinematicMoveRules.DestIsCurrent(
				absolute: false, dCol: 0, dRow: 0, destCol: 0, destRow: 0, currentCol: 3, currentRow: 3));
			Assert.False(EncounterCinematicMoveRules.DestIsCurrent(
				absolute: false, dCol: 1, dRow: 0, destCol: 0, destRow: 0, currentCol: 3, currentRow: 3));
		}

		[Fact]
		public void TryMapNonTrigger_SkipsTriggerIndex()
		{
			int hero;
			Assert.True(EncounterCinematicMoveRules.TryMapNonTrigger(4, 2, 1, out hero));
			Assert.Equal(1, hero);
			Assert.True(EncounterCinematicMoveRules.TryMapNonTrigger(4, 2, 2, out hero));
			Assert.Equal(3, hero);
			Assert.True(EncounterCinematicMoveRules.TryMapNonTrigger(4, 2, 3, out hero));
			Assert.Equal(4, hero);
			Assert.False(EncounterCinematicMoveRules.TryMapNonTrigger(4, 2, 4, out hero));
		}

		[Fact]
		public void TryMapNonTrigger_UnknownTriggerUsesFullTeam()
		{
			int hero;
			Assert.True(EncounterCinematicMoveRules.TryMapNonTrigger(4, 0, 2, out hero));
			Assert.Equal(2, hero);
			Assert.False(EncounterCinematicMoveRules.TryMapNonTrigger(1, 1, 1, out hero));
			Assert.False(EncounterCinematicMoveRules.TryMapNonTrigger(4, 1, 0, out hero));
		}

		[Fact]
		public void TryPreview_NonTriggerRelativeHasNoStart()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			EncounterCinematicStep step = new EncounterCinematicStep
			{
				Kind = EncounterCinematicStep.KindMove,
				Actor = EncounterCinematicMoveRules.NonTriggerPrefix + "1",
				DCol = 2,
				DRow = 0
			};

			Assert.False(EncounterCinematicMoveRules.TryPreview(file, step, out _));
		}

		[Fact]
		public void TryPreview_NonTriggerAbsoluteShowsDestWithoutStart()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			EncounterCinematicStep step = new EncounterCinematicStep
			{
				Kind = EncounterCinematicStep.KindMove,
				Actor = EncounterCinematicMoveRules.NonTriggerPrefix + "1",
				Absolute = true,
				Col = 5,
				Row = 6
			};

			Assert.True(EncounterCinematicMoveRules.TryPreview(file, step, out EncounterCinematicMoveRules.MovePreview preview));
			Assert.False(preview.HasStart);
			Assert.Equal(5, preview.DestCol);
			Assert.Equal(6, preview.DestRow);
		}

		[Fact]
		public void SplitJoinActor_RoundTripsKnownKinds()
		{
			AssertSplitJoin("", EncounterCinematicMoveRules.ActorKindNone, "");
			AssertSplitJoin("trigger", EncounterCinematicMoveRules.ActorKindTrigger, "");
			AssertSplitJoin("hero:2", EncounterCinematicMoveRules.ActorKindHero, "2");
			AssertSplitJoin("nontrigger:3", EncounterCinematicMoveRules.ActorKindNonTrigger, "3");
			AssertSplitJoin("combatant:raider", EncounterCinematicMoveRules.ActorKindCombatant, "raider");
			AssertSplitJoin("cinematic:villager", EncounterCinematicMoveRules.ActorKindCinematic, "villager");
		}

		[Fact]
		public void SplitActor_UnknownTextMapsToCinematic()
		{
			string kind;
			string value;
			EncounterCinematicMoveRules.SplitActor("villager", out kind, out value);
			Assert.Equal(EncounterCinematicMoveRules.ActorKindCinematic, kind);
			Assert.Equal("villager", value);
		}

		[Fact]
		public void ValueChoices_CombatantSkipsSpawnAndKeepsCurrent()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Combatants.Add(Placed("s1", EncounterFileModel.SourceSpawn, 0, 0));
			file.Combatants.Add(Placed("raider", EncounterFileModel.SourceUnit, 1, 1));
			List<EncounterCinematicMoveRules.ActorChoice> choices =
				EncounterCinematicMoveRules.ValueChoices(
					file, EncounterCinematicMoveRules.ActorKindCombatant, "missing");
			Assert.Equal("missing", choices[0].Value);
			Assert.Equal("raider", choices[1].Value);
			Assert.Equal(2, choices.Count);
		}

		[Fact]
		public void ValueChoices_CinematicIncludesPipeTags()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			EncounterCombatantModel tagged = Placed("villager", EncounterFileModel.SourceUnit, 4, 4);
			tagged.CinematicIds = "heroPos1|villager";
			file.Combatants.Add(tagged);
			List<EncounterCinematicMoveRules.ActorChoice> choices =
				EncounterCinematicMoveRules.ValueChoices(
					file, EncounterCinematicMoveRules.ActorKindCinematic, string.Empty);
			Assert.Equal(2, choices.Count);
			Assert.Equal("heroPos1", choices[0].Value);
			Assert.Equal("villager", choices[1].Value);
		}

		[Fact]
		public void KindChoices_IncludeTriggerAndOtherHeroes()
		{
			List<EncounterCinematicMoveRules.ActorChoice> kinds = EncounterCinematicMoveRules.KindChoices();
			Assert.Equal(6, kinds.Count);
			Assert.True(EncounterCinematicMoveRules.KindNeedsValue(EncounterCinematicMoveRules.ActorKindHero));
			Assert.True(EncounterCinematicMoveRules.KindNeedsValue(EncounterCinematicMoveRules.ActorKindNonTrigger));
			Assert.False(EncounterCinematicMoveRules.KindNeedsValue(EncounterCinematicMoveRules.ActorKindTrigger));
			Assert.False(EncounterCinematicMoveRules.KindNeedsValue(EncounterCinematicMoveRules.ActorKindNone));
		}

		private static void AssertSplitJoin(string actorId, string kind, string value)
		{
			string splitKind;
			string splitValue;
			EncounterCinematicMoveRules.SplitActor(actorId, out splitKind, out splitValue);
			Assert.Equal(kind, splitKind);
			Assert.Equal(value, splitValue);
			Assert.Equal(actorId, EncounterCinematicMoveRules.JoinActor(kind, value));
		}

		private static EncounterCombatantModel Placed(string id, string source, int col, int row)
		{
			return new EncounterCombatantModel
			{
				Id = id,
				Source = source,
				Col = col,
				Row = row
			};
		}
	}
}
