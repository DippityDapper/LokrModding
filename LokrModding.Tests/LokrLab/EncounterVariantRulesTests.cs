using System.Collections.Generic;
using LokrLab.Encounter;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class EncounterVariantRulesTests
	{
		[Fact]
		public void UngroupedRow_AlwaysAppears()
		{
			EncounterFileModel file = FileWith(
				Unit("goblin_1", string.Empty, 4, 5));
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, CampaignEval());
			Assert.Contains("goblin_1", ids);
		}

		[Fact]
		public void SetupFilter_EmptySelectionShowsEveryRow()
		{
			EncounterFileModel file = TwoVariantsSameHex();
			EncounterSpawnEval eval = new EncounterSpawnEval { SetupPreview = true };
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, eval);
			Assert.Contains("orcarcher_1", ids);
			Assert.Contains("orcwarrior_2", ids);
			Assert.Contains("goblin_3", ids);
		}

		[Fact]
		public void SetupFilter_NamedVariantShowsUngroupedPlusMembers()
		{
			EncounterFileModel file = TwoVariantsSameHex();
			Assert.True(EncounterVariantRules.VisibleInSetup("variant_a", "variant_a"));
			Assert.False(EncounterVariantRules.VisibleInSetup("variant_b", "variant_a"));
			Assert.True(EncounterVariantRules.VisibleInSetup(string.Empty, "variant_a"));
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(
				file, new EncounterSpawnEval { SetupPreview = true, SelectedVariantId = "variant_a" });
			Assert.Contains("orcarcher_1", ids);
			Assert.DoesNotContain("orcwarrior_2", ids);
			Assert.Contains("goblin_3", ids);
		}

		[Fact]
		public void ExclusivePick_AfterChanceKeepsOnePerHex()
		{
			EncounterFileModel file = TwoVariantsSameHex();
			EncounterSpawnEval eval = new EncounterSpawnEval
			{
				RollChance = true,
				ChanceRolls = new Dictionary<string, float>
				{
					{ "variant_a", 0.9f },
					{ "variant_b", 0.9f }
				}
			};
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, eval);
			Assert.Contains("goblin_3", ids);
			bool archer = ids.Contains("orcarcher_1");
			bool warrior = ids.Contains("orcwarrior_2");
			Assert.True(archer ^ warrior);
		}

		[Fact]
		public void ExclusivePick_PrefersSelectedVariantOnSharedHex()
		{
			EncounterFileModel file = TwoVariantsSameHex();
			EncounterSpawnEval eval = new EncounterSpawnEval
			{
				SelectedVariantId = "variant_b",
				RollChance = true,
				ChanceRolls = new Dictionary<string, float>
				{
					{ "variant_a", 0.9f },
					{ "variant_b", 0.9f }
				}
			};
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, eval);
			Assert.Contains("orcwarrior_2", ids);
			Assert.DoesNotContain("orcarcher_1", ids);
		}

		[Fact]
		public void Chance_VanillaComparisonFailsWhenRollIsBelowChance()
		{
			EncounterFileModel file = FileWith(Unit("raider_1", "variant_chance", 8, 8));
			file.Variants.Add(new EncounterVariantModel { Id = "variant_chance", Chance = 0.5f });
			Assert.False(EncounterVariantRules.PassesRules(file.Variants[0], new EncounterSpawnEval
			{
				RollChance = true,
				ChanceRolls = new Dictionary<string, float> { { "variant_chance", 0.3f } }
			}));
			Assert.True(EncounterVariantRules.PassesRules(file.Variants[0], new EncounterSpawnEval
			{
				RollChance = true,
				ChanceRolls = new Dictionary<string, float> { { "variant_chance", 0.7f } }
			}));
		}

		[Fact]
		public void Chance_IndependentVariantsOnDifferentHexesBothSpawn()
		{
			EncounterFileModel file = FileWith(
				Unit("raider_a", "variant_a", 4, 5),
				Unit("raider_b", "variant_b", 8, 9),
				Unit("villager", string.Empty, 2, 2));
			file.Variants.Add(new EncounterVariantModel { Id = "variant_a", Chance = 0.5f });
			file.Variants.Add(new EncounterVariantModel { Id = "variant_b", Chance = 0.5f });
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				ChanceRolls = new Dictionary<string, float>
				{
					{ "variant_a", 0.9f },
					{ "variant_b", 0.9f }
				}
			});
			Assert.Contains("raider_a", ids);
			Assert.Contains("raider_b", ids);
			Assert.Contains("villager", ids);
		}

		[Fact]
		public void Weight_SlicesMatchOneToSevenThenEightToSeventeen()
		{
			List<EncounterVariantModel> pool = new List<EncounterVariantModel>
			{
				new EncounterVariantModel { Id = "variant_a", Weight = 7 },
				new EncounterVariantModel { Id = "variant_b", Weight = 10 }
			};
			Assert.Equal("variant_a", EncounterVariantRules.PickWeightedId(pool, 1));
			Assert.Equal("variant_a", EncounterVariantRules.PickWeightedId(pool, 7));
			Assert.Equal("variant_b", EncounterVariantRules.PickWeightedId(pool, 8));
			Assert.Equal("variant_b", EncounterVariantRules.PickWeightedId(pool, 17));
		}

		[Fact]
		public void Weight_RollPicksExactlyOneVariantAndKeepsUngrouped()
		{
			EncounterFileModel file = FileWith(
				Unit("raider_a", "variant_a", 4, 5),
				Unit("raider_b", "variant_b", 8, 9),
				Unit("villager", string.Empty, 2, 2));
			file.Variants.Add(new EncounterVariantModel { Id = "variant_a", Weight = 7 });
			file.Variants.Add(new EncounterVariantModel { Id = "variant_b", Weight = 10 });
			HashSet<string> first = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				WeightRoll = 7
			});
			Assert.Contains("raider_a", first);
			Assert.DoesNotContain("raider_b", first);
			Assert.Contains("villager", first);
			HashSet<string> second = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				WeightRoll = 8
			});
			Assert.DoesNotContain("raider_a", second);
			Assert.Contains("raider_b", second);
			Assert.Contains("villager", second);
		}

		[Fact]
		public void Weight_FailedContextStillReachesWeight()
		{
			EncounterFileModel file = FileWith(
				Unit("raider_a", "variant_a", 4, 5),
				Unit("raider_b", "variant_b", 8, 9));
			file.Variants.Add(new EncounterVariantModel { Id = "variant_a", Weight = 7, DarknessMin = 3 });
			file.Variants.Add(new EncounterVariantModel { Id = "variant_b", Weight = 10 });
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				LiveQuest = true,
				Darkness = 1,
				WeightRoll = 1
			});
			Assert.Contains("raider_a", ids);
			Assert.DoesNotContain("raider_b", ids);
		}

		[Fact]
		public void DarknessOnly_FailsWhenBelowMin()
		{
			EncounterFileModel file = FileWith(Unit("raider_a", "variant_a", 4, 5));
			file.Variants.Add(new EncounterVariantModel { Id = "variant_a", DarknessMin = 3 });
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				LiveQuest = true,
				Darkness = 1
			});
			Assert.DoesNotContain("raider_a", ids);
		}

		[Fact]
		public void Weight_IndependentChanceVariantStillSpawnsAlongsideWinner()
		{
			EncounterFileModel file = FileWith(
				Unit("raider_a", "variant_a", 4, 5),
				Unit("raider_b", "variant_b", 8, 9),
				Unit("raider_c", "variant_c", 10, 11));
			file.Variants.Add(new EncounterVariantModel { Id = "variant_a", Weight = 7 });
			file.Variants.Add(new EncounterVariantModel { Id = "variant_b", Weight = 10 });
			file.Variants.Add(new EncounterVariantModel { Id = "variant_c", Chance = 0.5f });
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				WeightRoll = 1,
				ChanceRolls = new Dictionary<string, float> { { "variant_c", 0.9f } }
			});
			Assert.Contains("raider_a", ids);
			Assert.DoesNotContain("raider_b", ids);
			Assert.Contains("raider_c", ids);
		}

		[Fact]
		public void Weight_SetupDoesNotRoll()
		{
			EncounterFileModel file = FileWith(
				Unit("raider_a", "variant_a", 4, 5),
				Unit("raider_b", "variant_b", 8, 9));
			file.Variants.Add(new EncounterVariantModel { Id = "variant_a", Weight = 7 });
			file.Variants.Add(new EncounterVariantModel { Id = "variant_b", Weight = 10 });
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				SetupPreview = true
			});
			Assert.Contains("raider_a", ids);
			Assert.Contains("raider_b", ids);
		}

		[Fact]
		public void Weight_OneRollForTheWholeFight()
		{
			EncounterFileModel file = FileWith(
				Unit("raider_a", "variant_a", 4, 5),
				Unit("raider_b", "variant_b", 8, 9));
			file.Variants.Add(new EncounterVariantModel { Id = "variant_a", Weight = 1 });
			file.Variants.Add(new EncounterVariantModel { Id = "variant_b", Weight = 2 });
			int rolls = 0;
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				NextWeightRoll = total =>
				{
					rolls++;
					return rolls == 1 ? 1 : total;
				}
			});
			Assert.Equal(1, rolls);
			Assert.Contains("raider_a", ids);
			Assert.DoesNotContain("raider_b", ids);
		}

		[Fact]
		public void LiveQuestContext_MatchesKeyValue()
		{
			EncounterVariantModel variant = new EncounterVariantModel
			{
				Id = "variant_quest",
				QuestContext = "path=woods"
			};
			EncounterSpawnEval eval = new EncounterSpawnEval
			{
				LiveQuest = true,
				QuestValues = new Dictionary<string, string> { { "path", "woods" } }
			};
			Assert.True(EncounterVariantRules.PassesRules(variant, eval));
			eval.QuestValues["path"] = "swamp";
			Assert.False(EncounterVariantRules.PassesRules(variant, eval));
		}

		[Fact]
		public void LiveDarkness_RespectsMinMax()
		{
			EncounterVariantModel variant = new EncounterVariantModel
			{
				Id = "variant_dark",
				DarknessMin = 2,
				DarknessMax = 4
			};
			EncounterSpawnEval eval = new EncounterSpawnEval { LiveQuest = true, Darkness = 3 };
			Assert.True(EncounterVariantRules.PassesRules(variant, eval));
			eval.Darkness = 1;
			Assert.False(EncounterVariantRules.PassesRules(variant, eval));
			eval.Darkness = 5;
			Assert.False(EncounterVariantRules.PassesRules(variant, eval));
		}

		[Fact]
		public void LiveQuestContext_WoodsStyleVariantsPickMatchingGroup()
		{
			EncounterFileModel file = FileWith(
				Unit("orc_v1", "variant_1", 12, 16),
				Unit("orc_v2", "variant_2", 12, 16),
				Unit("villager", string.Empty, 4, 5));
			file.Variants.Add(new EncounterVariantModel { Id = "variant_1", QuestContext = "variant=1" });
			file.Variants.Add(new EncounterVariantModel { Id = "variant_2", QuestContext = "variant=2" });
			EncounterSpawnEval eval = new EncounterSpawnEval
			{
				LiveQuest = true,
				InQuest = true,
				QuestValues = new Dictionary<string, string> { { "variant", "1" } }
			};
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, eval);
			Assert.Contains("orc_v1", ids);
			Assert.DoesNotContain("orc_v2", ids);
			Assert.Contains("villager", ids);
		}

		[Fact]
		public void LiveQuestContext_MissingBagDropsGatedRows()
		{
			EncounterFileModel file = FileWith(
				Unit("orc_v1", "variant_1", 12, 16),
				Unit("villager", string.Empty, 4, 5));
			file.Variants.Add(new EncounterVariantModel { Id = "variant_1", QuestContext = "variant=1" });
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, CampaignEval());
			Assert.DoesNotContain("orc_v1", ids);
			Assert.Contains("villager", ids);
		}

		[Fact]
		public void LiveQuestContext_NegatedValuePassesWhenDifferent()
		{
			EncounterVariantModel variant = new EncounterVariantModel
			{
				Id = "variant_not",
				QuestContext = "variant=!1"
			};
			EncounterSpawnEval eval = new EncounterSpawnEval
			{
				LiveQuest = true,
				QuestValues = new Dictionary<string, string> { { "variant", "2" } }
			};
			Assert.True(EncounterVariantRules.PassesRules(variant, eval));
			eval.QuestValues["variant"] = "1";
			Assert.False(EncounterVariantRules.PassesRules(variant, eval));
		}

		[Fact]
		public void NotInQuest_FailsInLiveQuestFight()
		{
			EncounterVariantModel variant = new EncounterVariantModel
			{
				Id = "variant_editor",
				NotInQuest = true
			};
			Assert.False(EncounterVariantRules.PassesRules(variant, new EncounterSpawnEval
			{
				LiveQuest = true,
				InQuest = true
			}));
			Assert.True(EncounterVariantRules.PassesRules(variant, new EncounterSpawnEval
			{
				LiveQuest = true,
				InQuest = false
			}));
		}

		[Fact]
		public void GateKey_GroupsIdenticalCheckCanSpawnTuples()
		{
			Assert.Equal(
				EncounterVariantRules.GateKey(true, 0.5f, 1, 3, "path=woods"),
				EncounterVariantRules.GateKey(true, 0.5f, 1, 3, "path=woods"));
			Assert.NotEqual(
				EncounterVariantRules.GateKey(true, 0.5f, 1, 3, "path=woods"),
				EncounterVariantRules.GateKey(true, 0.4f, 1, 3, "path=woods"));
			Assert.False(EncounterVariantRules.IsGated(null, null, null, null, string.Empty));
			Assert.True(EncounterVariantRules.IsGated(null, 0.5f, null, null, string.Empty));
			Assert.Contains("path=woods", EncounterVariantRules.NameForGate(null, null, null, null, "path=woods"));
			Assert.Contains("chance", EncounterVariantRules.NameForGate(null, 0.5f, null, null, string.Empty));
		}

		[Fact]
		public void MigrateLegacyGroups_CopiesVariantGroupOntoNamedVariant()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Combatants.Add(Unit("orcarcher_1", string.Empty, 12, 16));
			file.Combatants[0].VariantGroupId = "variant_1";
			file.VariantGroups.Add(new EncounterVariantGroupModel
			{
				Id = "variant_1",
				MemberIds = { "orcarcher_1" },
				ActiveId = "orcarcher_1"
			});
			EncounterVariantRules.MigrateLegacyGroups(file);
			Assert.Empty(file.VariantGroups);
			Assert.Single(file.Variants);
			Assert.Equal("variant_1", file.Variants[0].Id);
			Assert.Equal("variant_1", file.Combatants[0].VariantId);
		}

		[Fact]
		public void Catalog_ChanceAndWeightCannotShareAnOwner()
		{
			List<EncounterSpawnRule> rules = new List<EncounterSpawnRule>();
			Assert.True(EncounterSpawnRule.CanAdd(rules, EncounterSpawnRule.TypeChance));
			Assert.True(EncounterSpawnRule.CanAdd(rules, EncounterSpawnRule.TypeWeight));
			rules.Add(new EncounterSpawnRule { Type = EncounterSpawnRule.TypeChance, Chance = 0.5f });
			Assert.False(EncounterSpawnRule.CanAdd(rules, EncounterSpawnRule.TypeChance));
			Assert.False(EncounterSpawnRule.CanAdd(rules, EncounterSpawnRule.TypeWeight));
			Assert.True(EncounterSpawnRule.CanAdd(rules, EncounterSpawnRule.TypeQuestContext));
			rules.Add(new EncounterSpawnRule { Type = EncounterSpawnRule.TypeQuestContext, QuestContext = "a=1" });
			Assert.True(EncounterSpawnRule.CanAdd(rules, EncounterSpawnRule.TypeQuestContext));
			rules.Add(new EncounterSpawnRule { Type = EncounterSpawnRule.TypeDarkness, DarknessMin = 1 });
			Assert.False(EncounterSpawnRule.CanAdd(rules, EncounterSpawnRule.TypeDarkness));
		}

		[Fact]
		public void FirstMatch_UnitChancePassSkipsVariant()
		{
			EncounterFileModel file = FileWith(Unit("raider_1", "variant_a", 4, 5));
			file.Combatants[0].Rules.Add(new EncounterSpawnRule
			{
				Type = EncounterSpawnRule.TypeChance,
				Chance = 0.5f
			});
			file.Variants.Add(new EncounterVariantModel
			{
				Id = "variant_a",
				QuestContext = "variant=1"
			});
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				LiveQuest = true,
				QuestValues = new Dictionary<string, string> { { "variant", "2" } },
				ChanceRolls = new Dictionary<string, float> { { "combatant:raider_1", 0.9f } }
			});
			Assert.Contains("raider_1", ids);
		}

		[Fact]
		public void FirstMatch_UnitChanceFailThenVariantQuestGrants()
		{
			EncounterFileModel file = FileWith(Unit("raider_1", "variant_a", 4, 5));
			file.Combatants[0].Rules.Add(new EncounterSpawnRule
			{
				Type = EncounterSpawnRule.TypeChance,
				Chance = 0.5f
			});
			file.Variants.Add(new EncounterVariantModel
			{
				Id = "variant_a",
				QuestContext = "variant=1"
			});
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				LiveQuest = true,
				QuestValues = new Dictionary<string, string> { { "variant", "1" } },
				ChanceRolls = new Dictionary<string, float> { { "combatant:raider_1", 0.1f } }
			});
			Assert.Contains("raider_1", ids);
		}

		[Fact]
		public void FirstMatch_UnitChanceFailThenVariantChanceGrants()
		{
			EncounterFileModel file = FileWith(Unit("raider_1", "variant_a", 4, 5));
			file.Combatants[0].Rules.Add(new EncounterSpawnRule
			{
				Type = EncounterSpawnRule.TypeChance,
				Chance = 0.5f
			});
			file.Variants.Add(new EncounterVariantModel { Id = "variant_a", Chance = 0.5f });
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				ChanceRolls = new Dictionary<string, float>
				{
					{ "combatant:raider_1", 0.1f },
					{ "variant:variant_a", 0.9f }
				}
			});
			Assert.Contains("raider_1", ids);
		}

		[Fact]
		public void FirstMatch_BothChanceFailIsAbsent()
		{
			EncounterFileModel file = FileWith(Unit("raider_1", "variant_a", 4, 5));
			file.Combatants[0].Rules.Add(new EncounterSpawnRule
			{
				Type = EncounterSpawnRule.TypeChance,
				Chance = 0.5f
			});
			file.Variants.Add(new EncounterVariantModel { Id = "variant_a", Chance = 0.5f });
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				ChanceRolls = new Dictionary<string, float>
				{
					{ "combatant:raider_1", 0.1f },
					{ "variant:variant_a", 0.1f }
				}
			});
			Assert.DoesNotContain("raider_1", ids);
		}

		[Fact]
		public void Weight_UnitAndVariantShareOnePoolAndOneRoll()
		{
			EncounterFileModel file = FileWith(
				Unit("raider_a", "variant_a", 4, 5),
				Unit("raider_b", "variant_b", 8, 9));
			file.Combatants[0].Rules.Add(new EncounterSpawnRule
			{
				Type = EncounterSpawnRule.TypeWeight,
				Weight = 1
			});
			file.Variants.Add(new EncounterVariantModel { Id = "variant_a" });
			file.Variants.Add(new EncounterVariantModel { Id = "variant_b", Weight = 2 });
			int rolls = 0;
			HashSet<string> first = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				NextWeightRoll = total =>
				{
					rolls++;
					return 3;
				}
			});
			Assert.Equal(1, rolls);
			Assert.Contains("raider_a", first);
			Assert.DoesNotContain("raider_b", first);
			HashSet<string> second = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				WeightRoll = 1
			});
			Assert.DoesNotContain("raider_a", second);
			Assert.Contains("raider_b", second);
		}

		[Fact]
		public void Weight_UnitGrantDoesNotJoinVariantSlice()
		{
			EncounterFileModel file = FileWith(
				Unit("raider_a", "variant_a", 4, 5),
				Unit("raider_b", "variant_b", 8, 9));
			file.Combatants[0].Rules.Add(new EncounterSpawnRule
			{
				Type = EncounterSpawnRule.TypeChance,
				Chance = 0.5f
			});
			file.Variants.Add(new EncounterVariantModel { Id = "variant_a", Weight = 1 });
			file.Variants.Add(new EncounterVariantModel { Id = "variant_b", Weight = 1 });
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				ChanceRolls = new Dictionary<string, float> { { "combatant:raider_a", 0.9f } },
				WeightRoll = 1
			});
			Assert.Contains("raider_a", ids);
			Assert.Contains("raider_b", ids);
		}

		[Fact]
		public void FirstMatch_UnitChanceFailThenVariantWeightGrants()
		{
			EncounterFileModel file = FileWith(Unit("raider_1", "variant_a", 4, 5));
			file.Combatants[0].Rules.Add(new EncounterSpawnRule
			{
				Type = EncounterSpawnRule.TypeChance,
				Chance = 0.5f
			});
			file.Variants.Add(new EncounterVariantModel { Id = "variant_a", Weight = 1 });
			HashSet<string> ids = EncounterVariantRules.ResolveCombatantIds(file, new EncounterSpawnEval
			{
				RollChance = true,
				ChanceRolls = new Dictionary<string, float> { { "combatant:raider_1", 0.1f } },
				WeightRoll = 1
			});
			Assert.Contains("raider_1", ids);
		}

		private static EncounterSpawnEval CampaignEval()
		{
			return new EncounterSpawnEval { LiveQuest = true, InQuest = true, RollChance = true };
		}

		private static EncounterFileModel TwoVariantsSameHex()
		{
			EncounterFileModel file = FileWith(
				Unit("orcarcher_1", "variant_a", 12, 16),
				Unit("orcwarrior_2", "variant_b", 12, 16),
				Unit("goblin_3", string.Empty, 4, 5));
			file.Variants.Add(new EncounterVariantModel { Id = "variant_a", Chance = 0.5f });
			file.Variants.Add(new EncounterVariantModel { Id = "variant_b", Chance = 0.5f });
			return file;
		}

		private static EncounterFileModel FileWith(params EncounterCombatantModel[] combatants)
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			for (int i = 0; i < combatants.Length; i++)
			{
				file.Combatants.Add(combatants[i]);
			}

			return file;
		}

		private static EncounterCombatantModel Unit(string id, string variantId, int col, int row)
		{
			return new EncounterCombatantModel
			{
				Id = id,
				Side = EncounterFileModel.BadSide,
				Source = EncounterFileModel.SourceUnit,
				UnitId = "OrcArcher",
				Col = col,
				Row = row,
				VariantId = variantId
			};
		}
	}
}
