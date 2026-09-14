using System.Collections.Generic;
using LokrLab.Encounter;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class EncounterFileModelTests
	{
		[Fact]
		public void EmptyRoundTrip_KeepsDefaultTemplate()
		{
			EncounterFileModel empty = EncounterFileModel.CreateEmpty();
			string json = empty.ToJson();
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(EncounterFileModel.CurrentSchemaVersion, parsed.SchemaVersion);
			Assert.Equal(EncounterFileModel.DefaultTemplate, parsed.Template);
			Assert.Empty(parsed.Combatants);
			Assert.Empty(parsed.Pockets);
			Assert.Empty(parsed.Overrides);
			Assert.Empty(parsed.Tiles);
			Assert.Empty(parsed.Terrains);
			Assert.Empty(parsed.Props);
			Assert.Empty(parsed.Decorations);
			Assert.Empty(parsed.Variants);
			Assert.Null(parsed.Camera);
			Assert.DoesNotContain("\"camera\"", json);
			Assert.DoesNotContain("variantGroups", json);
			Assert.False(parsed.WalkableDefault);
			Assert.False(parsed.TilesDefault);
			Assert.Contains("\"overrides\": []", json);
			Assert.Contains("\"tiles\": []", json);
			Assert.Contains("\"terrains\": []", json);
			Assert.Contains("\"props\": []", json);
			Assert.Contains("\"decorations\": []", json);
			Assert.Contains("\"variants\": []", json);
			Assert.Contains("\"tilesDefault\": false", json);
		}

		[Fact]
		public void DecorationsRoundTrip_KeepsUnitIdAndPlacement()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Template = "combat_goblinraid";
			model.Decorations.Add(new EncounterDecorationModel
			{
				Id = "farmer_1",
				UnitId = "Farmer",
				Col = 8,
				Row = 12,
				Flipped = true
			});
			model.Decorations.Add(new EncounterDecorationModel
			{
				Id = "farmer_2",
				UnitId = string.Empty
			});

			Assert.True(EncounterFileModel.TryParse(model.ToJson(), out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(2, parsed.Decorations.Count);
			Assert.Equal("farmer_1", parsed.Decorations[0].Id);
			Assert.Equal("Farmer", parsed.Decorations[0].UnitId);
			Assert.Equal(8, parsed.Decorations[0].Col);
			Assert.Equal(12, parsed.Decorations[0].Row);
			Assert.True(parsed.Decorations[0].Flipped);
			Assert.Equal("farmer_2", parsed.Decorations[1].Id);
			Assert.Equal(string.Empty, parsed.Decorations[1].UnitId);
			Assert.Null(parsed.Decorations[1].Col);
			Assert.Null(parsed.Decorations[1].Row);
		}

		[Fact]
		public void ValidateDecoration_RejectsBadIdButAllowsEmptyUnitId()
		{
			Assert.Null(EncounterFileModel.ValidateDecoration(
				new EncounterDecorationModel { Id = "farmer_1", UnitId = string.Empty },
				new HashSet<string>()));
			Assert.NotNull(EncounterFileModel.ValidateDecoration(
				new EncounterDecorationModel { Id = "Bad Id!", UnitId = "Farmer" },
				new HashSet<string>()));
			Assert.NotNull(EncounterFileModel.ValidateDecoration(
				new EncounterDecorationModel { Id = "farmer_1", UnitId = "Farmer" },
				new HashSet<string> { "farmer_1" }));
		}

		[Fact]
		public void CombatantsRoundTrip_KeepsCharacterAndUnit()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Template = "combat_wip";
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "gerald_1",
				Side = EncounterFileModel.GoodSide,
				Source = EncounterFileModel.SourceCharacter,
				ProjectId = "necromancer_ad8174",
				Level = 2,
				Col = 6,
				Row = 10,
				Flipped = false
			});
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "banditraider_1",
				Side = EncounterFileModel.BadSide,
				Source = EncounterFileModel.SourceUnit,
				UnitId = "BanditRaider",
				Flipped = true
			});

			Assert.True(EncounterFileModel.TryParse(model.ToJson(), out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal("combat_wip", parsed.Template);
			Assert.Equal(2, parsed.Combatants.Count);
			Assert.Equal("gerald_1", parsed.Combatants[0].Id);
			Assert.Equal("necromancer_ad8174", parsed.Combatants[0].ProjectId);
			Assert.Equal(2, parsed.Combatants[0].Level);
			Assert.Equal(6, parsed.Combatants[0].Col);
			Assert.Equal(10, parsed.Combatants[0].Row);
			Assert.Equal("BanditRaider", parsed.Combatants[1].UnitId);
			Assert.True(parsed.Combatants[1].Flipped);
			Assert.Equal(1, parsed.CountSide(EncounterFileModel.GoodSide));
			Assert.Equal(1, parsed.CountSide(EncounterFileModel.BadSide));
		}

		[Fact]
		public void ValidateCombatant_RejectsUnknownSideAndBadId()
		{
			HashSet<string> used = new HashSet<string>();
			Assert.Equal("Combatant id must be a legal slug.",
				EncounterFileModel.ValidateCombatant(new EncounterCombatantModel
				{
					Id = "1bad",
					Side = EncounterFileModel.GoodSide,
					Source = EncounterFileModel.SourceUnit,
					UnitId = "BanditRaider"
				}, used));
			Assert.Equal("Combatant side must be GoodSide or BadSide.",
				EncounterFileModel.ValidateCombatant(new EncounterCombatantModel
				{
					Id = "raider_1",
					Side = "OwnSide",
					Source = EncounterFileModel.SourceUnit,
					UnitId = "BanditRaider"
				}, used));
		}

		[Fact]
		public void ValidateCombatant_RejectsSpawnPointOnBadSide()
		{
			Assert.Equal("Hero spawn points must be GoodSide.",
				EncounterFileModel.ValidateCombatant(new EncounterCombatantModel
				{
					Id = "hero_spawn_1",
					Side = EncounterFileModel.BadSide,
					Source = EncounterFileModel.SourceSpawn
				}, null));
		}

		[Fact]
		public void ValidateCombatant_AcceptsSpawnPointOnGoodSide()
		{
			Assert.Null(EncounterFileModel.ValidateCombatant(new EncounterCombatantModel
			{
				Id = "hero_spawn_1",
				Side = EncounterFileModel.GoodSide,
				Source = EncounterFileModel.SourceSpawn
			}, null));
		}

		[Fact]
		public void SpawnPointRoundTrip_KeepsPlacementAndNoIdentity()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "hero_spawn_1",
				Side = EncounterFileModel.GoodSide,
				Source = EncounterFileModel.SourceSpawn,
				Col = 6,
				Row = 10,
				Flipped = true
			});

			string json = model.ToJson();
			Assert.DoesNotContain("\"projectId\"", json);
			Assert.DoesNotContain("\"unitId\"", json);
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Single(parsed.Combatants);
			EncounterCombatantModel spawnPoint = parsed.Combatants[0];
			Assert.Equal(EncounterFileModel.SourceSpawn, spawnPoint.Source);
			Assert.Equal(EncounterFileModel.GoodSide, spawnPoint.Side);
			Assert.Equal(6, spawnPoint.Col);
			Assert.Equal(10, spawnPoint.Row);
			Assert.True(spawnPoint.Flipped);
			Assert.Equal(string.Empty, spawnPoint.ProjectId);
			Assert.Equal(string.Empty, spawnPoint.UnitId);
		}

		[Fact]
		public void MintCombatantId_IncrementsUntilUnused()
		{
			HashSet<string> used = new HashSet<string> { "banditraider_1" };
			Assert.Equal("banditraider_2", EncounterFileModel.MintCombatantId("BanditRaider", used));
			Assert.Equal("combatant_1", EncounterFileModel.MintCombatantId(" ", null));
			Assert.Equal("c1bad_1", EncounterFileModel.MintCombatantId("1bad", used));
		}

		[Fact]
		public void CameraRoundTrip_KeepsBoundsAndLock()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Camera = EncounterCameraRules.FromCorners(1.5f, -2f, 20f, 14f);
			model.Camera.LockZoom = true;
			model.Camera.OrthoSize = 6.25f;
			Assert.True(EncounterFileModel.TryParse(model.ToJson(), out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.NotNull(parsed.Camera);
			Assert.Equal(1.5f, parsed.Camera.MinX);
			Assert.Equal(-2f, parsed.Camera.MinY);
			Assert.Equal(20f, parsed.Camera.MaxX);
			Assert.Equal(14f, parsed.Camera.MaxY);
			Assert.True(parsed.Camera.LockZoom);
			Assert.Equal(6.25f, parsed.Camera.OrthoSize);
		}

		[Fact]
		public void TryParse_V7WithoutCamera_StaysUnclamped()
		{
			string json = "{\n  \"schemaVersion\": 7,\n  \"template\": \"fighttesterempty\",\n  \"props\": [],\n  \"combatants\": []\n}\n";
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Null(parsed.Camera);
		}

		[Fact]
		public void TryParse_MissingLocked_DefaultsFalse()
		{
			string json = "{\n  \"schemaVersion\": 14,\n  \"template\": \"combat_banditambush\",\n  \"props\": [],\n  \"combatants\": []\n}\n";
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.False(parsed.Locked);
		}

		[Fact]
		public void CinematicTagsRoundTrip_SurvivesOnCombatantDecorationAndProp()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Template = "combat_woodscrossroads";
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "orcarcher_1",
				Side = EncounterFileModel.BadSide,
				Source = EncounterFileModel.SourceUnit,
				UnitId = "OrcArcher",
				CinematicId = "boss",
				CinematicIds = "boss|leader"
			});
			model.Decorations.Add(new EncounterDecorationModel
			{
				Id = "humanmalevillagera_1",
				UnitId = "HumanMaleVillagerA",
				Col = 14,
				Row = 17,
				CinematicId = "villager01"
			});
			model.Props.Add(new EncounterPropModel
			{
				Id = "forest_deco_generic_barrel_1x1_03_1",
				PrefabName = "forest_deco_generic_barrel_1x1_03",
				CinematicIds = "explosive_barrel"
			});

			Assert.True(EncounterFileModel.TryParse(model.ToJson(), out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal("boss", parsed.Combatants[0].CinematicId);
			Assert.Equal("boss|leader", parsed.Combatants[0].CinematicIds);
			Assert.Equal("villager01", parsed.Decorations[0].CinematicId);
			Assert.Equal(string.Empty, parsed.Decorations[0].CinematicIds);
			Assert.Equal(string.Empty, parsed.Props[0].CinematicId);
			Assert.Equal("explosive_barrel", parsed.Props[0].CinematicIds);
		}

		[Fact]
		public void CinematicTagsRoundTrip_DefaultToEmptyWhenUnset()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "goblin_1",
				Side = EncounterFileModel.BadSide,
				Source = EncounterFileModel.SourceUnit,
				UnitId = "Goblin"
			});

			string json = model.ToJson();
			Assert.DoesNotContain("cinematicId", json);
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(string.Empty, parsed.Combatants[0].CinematicId);
			Assert.Equal(string.Empty, parsed.Combatants[0].CinematicIds);
		}

		[Fact]
		public void PropRotationRoundTrip_SurvivesToJsonAndBack()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Props.Add(new EncounterPropModel
			{
				Id = "forest_deco_generic_barrel_1x1_03_1_child",
				PrefabName = "forest_deco_generic_barrel_1x1_02",
				X = 3.5f,
				Y = -1.25f,
				RotX = 12.5f,
				RotY = -45f,
				RotZ = 90f,
			});

			Assert.True(EncounterFileModel.TryParse(model.ToJson(), out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(12.5f, parsed.Props[0].RotX);
			Assert.Equal(-45f, parsed.Props[0].RotY);
			Assert.Equal(90f, parsed.Props[0].RotZ);
		}

		[Fact]
		public void PropRotationRoundTrip_DefaultsToZeroWhenUnset()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Props.Add(new EncounterPropModel
			{
				Id = "forest_deco_generic_barrel_1x1_03_1",
				PrefabName = "forest_deco_generic_barrel_1x1_03",
			});

			string json = model.ToJson();
			Assert.DoesNotContain("rotX", json);
			Assert.DoesNotContain("rotY", json);
			Assert.DoesNotContain("rotZ", json);
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(0f, parsed.Props[0].RotX);
			Assert.Equal(0f, parsed.Props[0].RotY);
			Assert.Equal(0f, parsed.Props[0].RotZ);
		}

		[Fact]
		public void SpawnConfigRoundTrip_SurvivesOnCombatantAndDecoration()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "orcarcher_1",
				Side = EncounterFileModel.BadSide,
				Source = EncounterFileModel.SourceUnit,
				UnitId = "OrcArcher",
				ForcedStates = "IS_INVISIBLE|IGNORE_TARGETING",
				InitiativeModifierCircumstance = 12.5f,
				IsLegendSpawn = true
			});
			model.Decorations.Add(new EncounterDecorationModel
			{
				Id = "humanmalevillagera_1",
				UnitId = "HumanMaleVillagerA",
				Col = 14,
				Row = 17,
				ForcedStates = "NON_TARGETABLE",
				InitiativeModifierCircumstance = -3f
			});

			Assert.True(EncounterFileModel.TryParse(model.ToJson(), out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal("IS_INVISIBLE|IGNORE_TARGETING", parsed.Combatants[0].ForcedStates);
			Assert.Equal(12.5f, parsed.Combatants[0].InitiativeModifierCircumstance);
			Assert.True(parsed.Combatants[0].IsLegendSpawn);
			Assert.Equal("NON_TARGETABLE", parsed.Decorations[0].ForcedStates);
			Assert.Equal(-3f, parsed.Decorations[0].InitiativeModifierCircumstance);
		}

		[Fact]
		public void SpawnConfigRoundTrip_DefaultsWhenUnset()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "goblin_1",
				Side = EncounterFileModel.BadSide,
				Source = EncounterFileModel.SourceUnit,
				UnitId = "Goblin"
			});

			string json = model.ToJson();
			Assert.DoesNotContain("forcedStates", json);
			Assert.DoesNotContain("initiativeModifierCircumstance", json);
			Assert.DoesNotContain("isLegendSpawn", json);
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(string.Empty, parsed.Combatants[0].ForcedStates);
			Assert.Null(parsed.Combatants[0].InitiativeModifierCircumstance);
			Assert.False(parsed.Combatants[0].IsLegendSpawn);
		}

		[Fact]
		public void VariantRoundTrip_SurvivesToJsonAndBack()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Variants.Add(new EncounterVariantModel
			{
				Id = "variant_1",
				Name = "path=woods",
				Chance = 0.5f,
				QuestContext = "path=woods",
				DarknessMin = 1,
				DarknessMax = 3,
				NotInQuest = true
			});
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "orcarcher_1",
				Side = EncounterFileModel.BadSide,
				Source = EncounterFileModel.SourceUnit,
				UnitId = "OrcArcher",
				VariantId = "variant_1"
			});
			model.Decorations.Add(new EncounterDecorationModel
			{
				Id = "humanmalevillagera_1",
				UnitId = "HumanMaleVillagerA",
				Col = 14,
				Row = 17,
				VariantId = "variant_1"
			});

			string json = model.ToJson();
			Assert.DoesNotContain("variantGroups", json);
			Assert.DoesNotContain("variantGroupId", json);
			Assert.Contains("\"rules\"", json);
			Assert.Contains("\"type\": \"chance\"", json);
			Assert.Contains("\"type\": \"questContext\"", json);
			Assert.Contains("\"type\": \"darkness\"", json);
			Assert.Contains("\"type\": \"notInQuest\"", json);
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Single(parsed.Variants);
			Assert.Equal("variant_1", parsed.Variants[0].Id);
			Assert.Equal("path=woods", parsed.Variants[0].Name);
			Assert.Null(parsed.Variants[0].Chance);
			Assert.Null(parsed.Variants[0].Weight);
			Assert.Equal(string.Empty, parsed.Variants[0].QuestContext);
			List<EncounterSpawnRule> rules = parsed.Variants[0].Rules;
			Assert.Equal(4, rules.Count);
			Assert.Equal(EncounterSpawnRule.TypeNotInQuest, rules[0].Type);
			Assert.True(rules[0].NotInQuest);
			Assert.Equal(EncounterSpawnRule.TypeQuestContext, rules[1].Type);
			Assert.Equal("path=woods", rules[1].QuestContext);
			Assert.Equal(EncounterSpawnRule.TypeDarkness, rules[2].Type);
			Assert.Equal(1, rules[2].DarknessMin);
			Assert.Equal(3, rules[2].DarknessMax);
			Assert.Equal(EncounterSpawnRule.TypeChance, rules[3].Type);
			Assert.Equal(0.5f, rules[3].Chance);
			Assert.Equal("variant_1", parsed.Combatants[0].VariantId);
			Assert.Equal("variant_1", parsed.Decorations[0].VariantId);
			Assert.Empty(parsed.VariantGroups);
		}

		[Fact]
		public void VariantRoundTrip_KeepsWeight()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Variants.Add(new EncounterVariantModel { Id = "variant_a", Weight = 7 });
			model.Variants.Add(new EncounterVariantModel { Id = "variant_b", Weight = 10 });
			string json = model.ToJson();
			Assert.Contains("\"weight\": 7", json);
			Assert.Contains("\"weight\": 10", json);
			Assert.Contains("\"schemaVersion\": 26", json);
			Assert.Contains("\"type\": \"weight\"", json);
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(7, EncounterSpawnRule.Find(parsed.Variants[0].Rules, EncounterSpawnRule.TypeWeight).Weight);
			Assert.Equal(10, EncounterSpawnRule.Find(parsed.Variants[1].Rules, EncounterSpawnRule.TypeWeight).Weight);
			Assert.Null(parsed.Variants[0].Weight);
			Assert.Equal(26, parsed.SchemaVersion);
		}

		[Fact]
		public void VariantLoad_MigratesV21FlatFieldsIntoRules()
		{
			string json = "{\n  \"schemaVersion\": 21,\n  \"template\": \"fighttesterempty\",\n"
				+ "  \"combatants\": [],\n  \"variants\": [\n"
				+ "    { \"id\": \"variant_a\", \"chance\": 0.5, \"questContext\": \"path=woods\" },\n"
				+ "    { \"id\": \"variant_b\", \"weight\": 7, \"chance\": 0.9 }\n"
				+ "  ]\n}\n";
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(2, parsed.Variants.Count);
			List<EncounterSpawnRule> first = parsed.Variants[0].Rules;
			Assert.Equal(EncounterSpawnRule.TypeQuestContext, first[0].Type);
			Assert.Equal("path=woods", first[0].QuestContext);
			Assert.Equal(EncounterSpawnRule.TypeChance, first[1].Type);
			Assert.Equal(0.5f, first[1].Chance);
			Assert.Null(parsed.Variants[0].Chance);
			List<EncounterSpawnRule> second = parsed.Variants[1].Rules;
			Assert.Single(second);
			Assert.Equal(EncounterSpawnRule.TypeWeight, second[0].Type);
			Assert.Equal(7, second[0].Weight);
		}

		[Fact]
		public void CombatantRulesRoundTrip_KeepsUnitRules()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "raider_1",
				Side = EncounterFileModel.BadSide,
				Source = EncounterFileModel.SourceUnit,
				UnitId = "BanditRaider",
				Rules =
				{
					new EncounterSpawnRule
					{
						Id = "rule_chance_1",
						Type = EncounterSpawnRule.TypeChance,
						Chance = 0.25f
					},
					new EncounterSpawnRule
					{
						Id = "rule_questcontext_1",
						Type = EncounterSpawnRule.TypeQuestContext,
						QuestContext = "variant=1"
					}
				}
			});
			string json = model.ToJson();
			Assert.Contains("\"type\": \"chance\"", json);
			Assert.Contains("\"questContext\": \"variant=1\"", json);
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(2, parsed.Combatants[0].Rules.Count);
			Assert.Equal(EncounterSpawnRule.TypeChance, parsed.Combatants[0].Rules[0].Type);
			Assert.Equal(0.25f, parsed.Combatants[0].Rules[0].Chance);
			Assert.Equal("variant=1", parsed.Combatants[0].Rules[1].QuestContext);
		}

		[Fact]
		public void VariantRoundTrip_DefaultsToEmptyWhenUnset()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "goblin_1",
				Side = EncounterFileModel.BadSide,
				Source = EncounterFileModel.SourceUnit,
				UnitId = "Goblin"
			});

			string json = model.ToJson();
			Assert.DoesNotContain("variantId", json);
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(string.Empty, parsed.Combatants[0].VariantId);
			Assert.Empty(parsed.Variants);
			Assert.Empty(parsed.VariantGroups);
		}

		[Fact]
		public void V19VariantGroups_MigrateOntoNamedVariants()
		{
			const string json = @"{
  ""schemaVersion"": 19,
  ""template"": ""fighttesterempty"",
  ""combatants"": [
    { ""id"": ""orcarcher_1"", ""side"": ""BadSide"", ""source"": ""unit"", ""unitId"": ""OrcArcher"", ""variantGroupId"": ""variant_1"" }
  ],
  ""variantGroups"": [
    { ""id"": ""variant_1"", ""memberIds"": ""orcarcher_1|orcwarrior_2"", ""activeId"": ""orcarcher_1"" }
  ]
}";
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Empty(parsed.VariantGroups);
			Assert.Single(parsed.Variants);
			Assert.Equal("variant_1", parsed.Variants[0].Id);
			Assert.Equal("variant_1", parsed.Combatants[0].VariantId);
		}

		[Fact]
		public void LockedRoundTrip_SurvivesToJsonAndBack()
		{
			EncounterFileModel file = EncounterFileModel.CreateEmpty();
			file.Template = "combat_banditambush";
			file.Locked = true;
			string json = file.ToJson();
			Assert.Contains("\"locked\": true", json);
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.True(parsed.Locked);
		}

		[Fact]
		public void EmptyRoundTrip_DefaultsExplorationOff()
		{
			EncounterFileModel empty = EncounterFileModel.CreateEmpty();
			string json = empty.ToJson();
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(26, EncounterFileModel.CurrentSchemaVersion);
			Assert.False(parsed.Exploration);
			Assert.False(parsed.Locked);
			Assert.Contains("\"locked\": false", json);
			Assert.Equal(EncounterFileModel.DefaultAggroRadiusValue, parsed.DefaultAggroRadius);
			Assert.Contains("\"exploration\": false", json);
			Assert.Contains("\"defaultAggroRadius\": " + EncounterFileModel.DefaultAggroRadiusValue, json);
			Assert.Empty(parsed.Pockets);
			Assert.Empty(parsed.Triggers);
			Assert.Empty(parsed.TriggerCells);
			Assert.Contains("\"pockets\": []", json);
			Assert.Contains("\"triggers\": []", json);
			Assert.Contains("\"triggerCells\": []", json);
			Assert.Contains("\"music\": \"\"", json);
			Assert.Equal(string.Empty, parsed.Music);
		}

		[Fact]
		public void TriggersRoundTrip_KeepsCatalogPaintedCellsAndCombatantReference()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Exploration = true;
			model.Triggers.Add(new EncounterTriggerModel { Id = "gate_trigger", PocketKey = "guards", Music = "music/gate.wav" });
			model.TriggerCells.Add(new EncounterHexTrigger { Col = 3, Row = 4, TriggerId = "gate_trigger" });
			model.TriggerCells.Add(new EncounterHexTrigger { Col = 3, Row = 5, TriggerId = "gate_trigger" });
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "orc_1",
				Side = EncounterFileModel.BadSide,
				Source = EncounterFileModel.SourceUnit,
				UnitId = "BanditRaider",
				TriggerId = "gate_trigger"
			});

			Assert.True(EncounterFileModel.TryParse(model.ToJson(), out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Single(parsed.Triggers);
			Assert.Equal("gate_trigger", parsed.Triggers[0].Id);
			Assert.Equal("guards", parsed.Triggers[0].PocketKey);
			Assert.Equal(string.Empty, parsed.Triggers[0].Music);
			Assert.Equal(2, parsed.TriggerCells.Count);
			Assert.Equal("gate_trigger", parsed.TriggerCells[0].TriggerId);
			Assert.Equal(3, parsed.TriggerCells[0].Col);
			Assert.Equal(4, parsed.TriggerCells[0].Row);
			Assert.Equal("gate_trigger", parsed.Combatants[0].TriggerId);
			Assert.Single(parsed.Pockets);
			Assert.Equal("guards", parsed.Pockets[0].Id);
			Assert.Equal("music/gate.wav", parsed.Pockets[0].Music);
		}

		[Fact]
		public void MusicRoundTrip_KeepsEncounterCue()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Music = "music/open.wav";
			Assert.True(EncounterFileModel.TryParse(model.ToJson(), out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal("music/open.wav", parsed.Music);
			Assert.Contains("\"music\": \"music/open.wav\"", model.ToJson());
		}

		[Fact]
		public void TryParse_V10WithoutTriggers_DefaultsEmpty()
		{
			string json = "{\n  \"schemaVersion\": 10,\n  \"template\": \"fighttesterempty\",\n  \"combatants\": []\n}\n";
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Empty(parsed.Triggers);
		}

		[Fact]
		public void TryParse_V23WithoutCinematics_DefaultsEmpty()
		{
			string json = "{\n  \"schemaVersion\": 23,\n  \"template\": \"fighttesterempty\",\n"
				+ "  \"music\": \"\",\n  \"combatants\": []\n}\n";
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Empty(parsed.Cinematics);
			Assert.Equal(string.Empty, parsed.OnStartCinematic);
		}

		[Fact]
		public void TryParse_V24WithoutPockets_SynthesizesFromTriggerPocketKey()
		{
			string json = "{\n  \"schemaVersion\": 24,\n  \"template\": \"fighttesterempty\",\n"
				+ "  \"triggers\": [ { \"id\": \"gate\", \"pocketKey\": \"island\", \"music\": \"music/gate.wav\", \"cinematic\": \"intro\" } ],\n"
				+ "  \"combatants\": []\n}\n";
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Single(parsed.Pockets);
			Assert.Equal("island", parsed.Pockets[0].Id);
			Assert.Equal("music/gate.wav", parsed.Pockets[0].Music);
			Assert.Equal("intro", parsed.Pockets[0].Cinematic);
			Assert.Equal(string.Empty, parsed.Triggers[0].Music);
			Assert.Equal(string.Empty, parsed.Triggers[0].Cinematic);
		}

		[Fact]
		public void PocketsRoundTrip_KeepsIdMusicAndCinematic()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Pockets.Add(new EncounterPocketModel
			{
				Id = "island",
				Music = "music/island.wav",
				Cinematic = "reveal"
			});
			Assert.True(EncounterFileModel.TryParse(model.ToJson(), out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Single(parsed.Pockets);
			Assert.Equal("island", parsed.Pockets[0].Id);
			Assert.Equal("music/island.wav", parsed.Pockets[0].Music);
			Assert.Equal("reveal", parsed.Pockets[0].Cinematic);
			Assert.Contains("\"pockets\": [", model.ToJson());
		}

		[Fact]
		public void CinematicsRoundTrip_KeepsStepTreeOnStartAndTriggerReference()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.OnStartCinematic = "intro";
			model.Triggers.Add(new EncounterTriggerModel { Id = "gate", Cinematic = "boss_reveal" });
			model.Cinematics.Add(new EncounterCinematicModel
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
								DCol = -2,
								DRow = 1,
								Running = true
							},
							new EncounterCinematicStep
							{
								Kind = EncounterCinematicStep.KindComment,
								Actor = "cinematic:villager",
								Text = "Help!",
								Seconds = 2.5f,
								CommentId = "abc123"
							}
						}
					},
					new EncounterCinematicStep { Kind = EncounterCinematicStep.KindCurtain, Visible = true },
					new EncounterCinematicStep { Kind = EncounterCinematicStep.KindStartFight }
				}
			});
			model.Cinematics.Add(new EncounterCinematicModel { Id = "boss_reveal" });

			string json = model.ToJson();
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal("intro", parsed.OnStartCinematic);
			Assert.Equal(string.Empty, parsed.Triggers[0].Cinematic);
			Assert.Equal(2, parsed.Cinematics.Count);

			EncounterCinematicModel intro = parsed.Cinematics[0];
			Assert.Equal("intro", intro.Id);
			Assert.Equal(3, intro.Steps.Count);

			EncounterCinematicStep sequence = intro.Steps[0];
			Assert.Equal(EncounterCinematicStep.KindSequence, sequence.Kind);
			Assert.Equal(2, sequence.Children.Count);

			EncounterCinematicStep move = sequence.Children[0];
			Assert.Equal(EncounterCinematicStep.KindMove, move.Kind);
			Assert.Equal("hero:1", move.Actor);
			Assert.Equal(-2, move.DCol);
			Assert.Equal(1, move.DRow);
			Assert.False(move.Absolute);
			Assert.True(move.Running);

			EncounterCinematicStep comment = sequence.Children[1];
			Assert.Equal(EncounterCinematicStep.KindComment, comment.Kind);
			Assert.Equal("cinematic:villager", comment.Actor);
			Assert.Equal("Help!", comment.Text);
			Assert.Equal(2.5f, comment.Seconds);
			Assert.Equal("abc123", comment.CommentId);

			EncounterCinematicStep curtain = intro.Steps[1];
			Assert.Equal(EncounterCinematicStep.KindCurtain, curtain.Kind);
			Assert.True(curtain.Visible);

			Assert.Equal(EncounterCinematicStep.KindStartFight, intro.Steps[2].Kind);
			Assert.Empty(parsed.Cinematics[1].Steps);
		}

		[Fact]
		public void CinematicsRoundTrip_KeepsAbsoluteMoveTarget()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Cinematics.Add(new EncounterCinematicModel
			{
				Id = "intro",
				Steps = new List<EncounterCinematicStep>
				{
					new EncounterCinematicStep
					{
						Kind = EncounterCinematicStep.KindMove,
						Actor = EncounterCinematicMoveRules.TriggerId,
						Absolute = true,
						Col = 12,
						Row = 8,
						Running = true
					}
				}
			});

			string json = model.ToJson();
			Assert.Contains("\"absolute\": true", json);
			Assert.Contains("\"col\": 12", json);
			Assert.DoesNotContain("\"dCol\"", json);
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			EncounterCinematicStep move = parsed.Cinematics[0].Steps[0];
			Assert.True(move.Absolute);
			Assert.Equal(12, move.Col);
			Assert.Equal(8, move.Row);
			Assert.Equal("trigger", move.Actor);
			Assert.True(move.Running);
		}

		[Fact]
		public void CommentStep_CommentIdDefaultsToEmptyWhenUnset()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Cinematics.Add(new EncounterCinematicModel
			{
				Id = "intro",
				Steps = new List<EncounterCinematicStep>
				{
					new EncounterCinematicStep { Kind = EncounterCinematicStep.KindComment, Text = "Hi" }
				}
			});

			string json = model.ToJson();
			Assert.DoesNotContain("commentId", json);
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(string.Empty, parsed.Cinematics[0].Steps[0].CommentId);
		}

		[Fact]
		public void ExplorationRoundTrip_KeepsPocketAndPerUnitRadius()
		{
			EncounterFileModel model = EncounterFileModel.CreateEmpty();
			model.Exploration = true;
			model.DefaultAggroRadius = 6;
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "hero_1",
				Side = EncounterFileModel.GoodSide,
				Source = EncounterFileModel.SourceUnit,
				UnitId = "Musketeer"
			});
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "orc_1",
				Side = EncounterFileModel.BadSide,
				Source = EncounterFileModel.SourceUnit,
				UnitId = "BanditRaider",
				Pocket = "gate_guards",
				AggroRadius = 2
			});
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "orc_2",
				Side = EncounterFileModel.BadSide,
				Source = EncounterFileModel.SourceUnit,
				UnitId = "BanditRaider",
				Pocket = "gate_guards"
			});
			model.Combatants.Add(new EncounterCombatantModel
			{
				Id = "sniper_1",
				Side = EncounterFileModel.BadSide,
				Source = EncounterFileModel.SourceUnit,
				UnitId = "BanditRaider"
			});

			Assert.True(EncounterFileModel.TryParse(model.ToJson(), out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.True(parsed.Exploration);
			Assert.Equal(6, parsed.DefaultAggroRadius);
			Assert.Equal("gate_guards", parsed.Combatants[1].Pocket);
			Assert.Equal(2, parsed.Combatants[1].AggroRadius);
			Assert.Equal("gate_guards", parsed.Combatants[2].Pocket);
			Assert.Null(parsed.Combatants[2].AggroRadius);
			Assert.Equal(string.Empty, parsed.Combatants[3].Pocket);
			Assert.Null(parsed.Combatants[3].AggroRadius);
			Assert.Equal(string.Empty, parsed.Combatants[0].Pocket);
		}

		[Fact]
		public void TryParse_V9WithoutExploration_DefaultsOff()
		{
			string json = "{\n  \"schemaVersion\": 9,\n  \"template\": \"fighttesterempty\",\n  \"combatants\": []\n}\n";
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.False(parsed.Exploration);
			Assert.Equal(EncounterFileModel.DefaultAggroRadiusValue, parsed.DefaultAggroRadius);
		}

		[Fact]
		public void TryParse_SkipsInvalidCombatantRows()
		{
			string json = "{\n  \"schemaVersion\": 1,\n  \"template\": \"fighttesterempty\",\n  \"combatants\": [\n    { \"id\": \"ok_1\", \"side\": \"GoodSide\", \"source\": \"unit\", \"unitId\": \"BanditRaider\" },\n    { \"id\": \"bad_1\", \"side\": \"OwnSide\", \"source\": \"unit\", \"unitId\": \"BanditRaider\" }\n  ]\n}\n";
			Assert.True(EncounterFileModel.TryParse(json, out EncounterFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Single(parsed.Combatants);
			Assert.Equal("ok_1", parsed.Combatants[0].Id);
		}
	}
}
