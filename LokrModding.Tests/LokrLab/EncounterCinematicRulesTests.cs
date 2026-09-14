using System;
using System.Collections.Generic;
using LokrLab.Encounter;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class EncounterCinematicRulesTests
	{
		private static EncounterExplorationRules.HexPos Hex(int q, int r)
		{
			return new EncounterExplorationRules.HexPos(q, r, -q - r);
		}

		[Fact]
		public void HasCue_EmptyIsNoCue()
		{
			Assert.False(EncounterCinematicRules.HasCue(string.Empty));
			Assert.False(EncounterCinematicRules.HasCue(null));
			Assert.True(EncounterCinematicRules.HasCue("intro"));
		}

		[Fact]
		public void Consume_FirstCatalogCueWinsAndConsumesOverlap()
		{
			EncounterExplorationRules.HexPos here = Hex(0, 0);
			List<EncounterTriggerModel> catalog = new List<EncounterTriggerModel>
			{
				new EncounterTriggerModel { Id = "a", Cinematic = "intro_a" },
				new EncounterTriggerModel { Id = "b", Cinematic = "intro_b" }
			};
			Dictionary<string, HashSet<EncounterExplorationRules.HexPos>> regions =
				new Dictionary<string, HashSet<EncounterExplorationRules.HexPos>>
				{
					["a"] = new HashSet<EncounterExplorationRules.HexPos> { here },
					["b"] = new HashSet<EncounterExplorationRules.HexPos> { here }
				};
			HashSet<string> fired = new HashSet<string>(StringComparer.Ordinal);

			string first = EncounterCinematicRules.Consume(catalog, regions, new[] { here }, fired);
			Assert.Equal("intro_a", first);
			Assert.Contains("a", fired);
			Assert.Contains("b", fired);

			string second = EncounterCinematicRules.Consume(catalog, regions, new[] { here }, fired);
			Assert.Null(second);
		}

		[Fact]
		public void Consume_SkipsEmptyCinematicButStillFires()
		{
			EncounterExplorationRules.HexPos here = Hex(1, 0);
			List<EncounterTriggerModel> catalog = new List<EncounterTriggerModel>
			{
				new EncounterTriggerModel { Id = "silent", Cinematic = "" },
				new EncounterTriggerModel { Id = "loud", Cinematic = "boss_reveal" }
			};
			Dictionary<string, HashSet<EncounterExplorationRules.HexPos>> regions =
				new Dictionary<string, HashSet<EncounterExplorationRules.HexPos>>
				{
					["silent"] = new HashSet<EncounterExplorationRules.HexPos> { here },
					["loud"] = new HashSet<EncounterExplorationRules.HexPos> { here }
				};
			HashSet<string> fired = new HashSet<string>(StringComparer.Ordinal);

			string cue = EncounterCinematicRules.Consume(catalog, regions, new[] { here }, fired);
			Assert.Equal("boss_reveal", cue);
			Assert.Contains("silent", fired);
			Assert.Contains("loud", fired);
		}

		[Fact]
		public void Consume_SkipsTriggerOwnedByAPocket()
		{
			EncounterExplorationRules.HexPos here = Hex(0, 0);
			List<EncounterTriggerModel> catalog = new List<EncounterTriggerModel>
			{
				new EncounterTriggerModel { Id = "gate", PocketKey = "island", Cinematic = "intro" }
			};
			Dictionary<string, HashSet<EncounterExplorationRules.HexPos>> regions =
				new Dictionary<string, HashSet<EncounterExplorationRules.HexPos>>
				{
					["gate"] = new HashSet<EncounterExplorationRules.HexPos> { here }
				};
			HashSet<string> fired = new HashSet<string>(StringComparer.Ordinal);

			Assert.Null(EncounterCinematicRules.Consume(catalog, regions, new[] { here }, fired));
			Assert.Empty(fired);
		}

		[Fact]
		public void Consume_IndependentOfMusicFired()
		{
			// A trigger already consumed by EncounterMusicRules' own fired set must still be able
			// to fire its cinematic -- the two systems track consumption independently.
			EncounterExplorationRules.HexPos here = Hex(2, 0);
			List<EncounterTriggerModel> catalog = new List<EncounterTriggerModel>
			{
				new EncounterTriggerModel { Id = "gate", Music = "music/gate.wav", Cinematic = "gate_reveal" }
			};
			Dictionary<string, HashSet<EncounterExplorationRules.HexPos>> musicRegions =
				new Dictionary<string, HashSet<EncounterExplorationRules.HexPos>>
				{
					["gate"] = new HashSet<EncounterExplorationRules.HexPos> { here }
				};
			Dictionary<string, HashSet<EncounterExplorationRules.HexPos>> cinematicRegions =
				new Dictionary<string, HashSet<EncounterExplorationRules.HexPos>>
				{
					["gate"] = new HashSet<EncounterExplorationRules.HexPos> { here }
				};
			HashSet<string> musicFired = new HashSet<string>(StringComparer.Ordinal);
			HashSet<string> cinematicFired = new HashSet<string>(StringComparer.Ordinal);

			string music = EncounterMusicRules.Consume(catalog, musicRegions, new[] { here }, musicFired);
			Assert.Equal("music/gate.wav", music);
			Assert.Contains("gate", musicFired);

			string cinematic = EncounterCinematicRules.Consume(catalog, cinematicRegions, new[] { here }, cinematicFired);
			Assert.Equal("gate_reveal", cinematic);
			Assert.Contains("gate", cinematicFired);
		}

		[Fact]
		public void Find_ReturnsMatchOrNull()
		{
			List<EncounterCinematicModel> catalog = new List<EncounterCinematicModel>
			{
				new EncounterCinematicModel { Id = "intro" },
				new EncounterCinematicModel { Id = "boss_reveal" }
			};

			Assert.Same(catalog[1], EncounterCinematicRules.Find(catalog, "boss_reveal"));
			Assert.Null(EncounterCinematicRules.Find(catalog, "missing"));
			Assert.Null(EncounterCinematicRules.Find(catalog, string.Empty));
			Assert.Null(EncounterCinematicRules.Find(null, "intro"));
		}

		[Fact]
		public void ContainsStartFight_FindsNestedLeafAtAnyDepth()
		{
			List<EncounterCinematicStep> flat = new List<EncounterCinematicStep>
			{
				new EncounterCinematicStep { Kind = EncounterCinematicStep.KindWait, Seconds = 1f }
			};
			Assert.False(EncounterCinematicRules.ContainsStartFight(flat));

			List<EncounterCinematicStep> nested = new List<EncounterCinematicStep>
			{
				new EncounterCinematicStep
				{
					Kind = EncounterCinematicStep.KindSequence,
					Children = new List<EncounterCinematicStep>
					{
						new EncounterCinematicStep { Kind = EncounterCinematicStep.KindWait, Seconds = 0.5f },
						new EncounterCinematicStep
						{
							Kind = EncounterCinematicStep.KindParallel,
							Children = new List<EncounterCinematicStep>
							{
								new EncounterCinematicStep { Kind = EncounterCinematicStep.KindStartFight }
							}
						}
					}
				}
			};
			Assert.True(EncounterCinematicRules.ContainsStartFight(nested));
			Assert.False(EncounterCinematicRules.ContainsStartFight(null));
		}

		[Fact]
		public void ValidateForContext_RejectsStartFightOutsideOnStart()
		{
			EncounterCinematicModel model = new EncounterCinematicModel
			{
				Id = "ambush",
				Steps = new List<EncounterCinematicStep>
				{
					new EncounterCinematicStep { Kind = EncounterCinematicStep.KindStartFight }
				}
			};

			Assert.Null(EncounterCinematicRules.ValidateForContext(model, isOnStart: true));
			Assert.NotNull(EncounterCinematicRules.ValidateForContext(model, isOnStart: false));
		}

		[Fact]
		public void ValidateForContext_RejectsMissingModelOrId()
		{
			Assert.NotNull(EncounterCinematicRules.ValidateForContext(null, isOnStart: false));
			Assert.NotNull(EncounterCinematicRules.ValidateForContext(new EncounterCinematicModel { Id = "" }, isOnStart: false));
		}

		[Fact]
		public void MintCinematicId_SkipsUsedIds()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Cinematics.Add(new EncounterCinematicModel { Id = "cinematic_1" });
			string minted = EncounterCinematicRules.MintCinematicId(file);
			Assert.Equal("cinematic_2", minted);
		}

		[Fact]
		public void Add_RejectsIllegalOrDuplicateId()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			Assert.True(EncounterCinematicRules.Add(file, "intro"));
			Assert.False(EncounterCinematicRules.Add(file, "intro"));
			Assert.False(EncounterCinematicRules.Add(file, "Bad-Id"));
			Assert.Single(file.Cinematics);
		}

		[Fact]
		public void Rename_CascadesToOnStartAndTriggers()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			Assert.True(EncounterCinematicRules.Add(file, "intro"));
			file.OnStartCinematic = "intro";
			file.Triggers.Add(new EncounterTriggerModel { Id = "gate", Cinematic = "intro" });

			Assert.True(EncounterCinematicRules.Rename(file, "intro", "opening"));
			Assert.Equal("opening", file.OnStartCinematic);
			Assert.Equal("opening", file.Triggers[0].Cinematic);
			Assert.Equal("opening", file.Cinematics[0].Id);
		}

		[Fact]
		public void Remove_ClearsOnStartAndTriggerReferences()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			Assert.True(EncounterCinematicRules.Add(file, "intro"));
			file.OnStartCinematic = "intro";
			file.Triggers.Add(new EncounterTriggerModel { Id = "gate", Cinematic = "intro" });

			Assert.True(EncounterCinematicRules.Remove(file, "intro"));
			Assert.Empty(file.Cinematics);
			Assert.Equal(string.Empty, file.OnStartCinematic);
			Assert.Equal(string.Empty, file.Triggers[0].Cinematic);
			Assert.False(EncounterCinematicRules.Remove(file, "intro"));
		}
	}
}
