using System.Collections.Generic;
using LokrLab.Adventure;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class AdventureFileModelTests
	{
		[Fact]
		public void MergeDiscoveredNodes_AddsMissingRowsOnly()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			model.AuthoredMap = false;
			model.Nodes.Clear();
			model.Nodes.Add(new AdventureNodeModel { NodeId = "start", QuestGroup = "keepMe" });

			int added = model.MergeDiscoveredNodes(new[] { "start", "woods1", "woods1-woods2" });

			Assert.Equal(2, added);
			Assert.Equal(3, model.Nodes.Count);
			Assert.Equal("keepMe", model.Nodes[0].QuestGroup);
			Assert.Equal("woods1", model.Nodes[1].NodeId);
			Assert.Equal("woods1-woods2", model.Nodes[2].NodeId);
		}

		[Fact]
		public void MergeDiscoveredNodes_RunTwice_IsIdempotent()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			model.Nodes.Clear();
			model.MergeDiscoveredNodes(new[] { "start", "woods1" });
			int addedSecondTime = model.MergeDiscoveredNodes(new[] { "start", "woods1" });

			Assert.Equal(0, addedSecondTime);
			Assert.Equal(2, model.Nodes.Count);
		}

		[Fact]
		public void MergeDiscoveredNodes_IgnoresNullAndEmptyIds()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			model.Nodes.Clear();
			int added = model.MergeDiscoveredNodes(new[] { "start", string.Empty, null, "  " });

			Assert.Equal(1, added);
			Assert.Single(model.Nodes);
		}

		[Fact]
		public void EmptyRoundTrip_KeepsDefaults()
		{
			AdventureFileModel empty = AdventureFileModel.CreateEmpty();
			string json = empty.ToJson();
			Assert.True(AdventureFileModel.TryParse(json, out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(AdventureFileModel.CurrentSchemaVersion, parsed.SchemaVersion);
			Assert.Equal(AdventureMapPrefabRules.Forest, parsed.MapPrefab);
			Assert.True(parsed.AuthoredMap);
			Assert.Equal(string.Empty, parsed.Background);
			Assert.Contains("\"background\": \"\"", json);
			Assert.Equal(AdventureMapRules.DefaultMinX, parsed.MinX);
			Assert.Equal(AdventureMapRules.DefaultMaxX, parsed.MaxX);
			Assert.Equal(AdventureFileModel.RlDefaultQuest, parsed.DefaultQuest);
			Assert.Equal(string.Empty, parsed.DefaultQuestGroup);
			Assert.Equal(string.Empty, parsed.DefaultEmergentQuestGroup);
			Assert.Equal(0f, parsed.EmergentInterruptChance);
			Assert.Equal(0, parsed.GuildFood);
			Assert.Equal(0, parsed.GuildLoot);
			Assert.Empty(parsed.Inventory);
			Assert.Empty(parsed.QuestGroups);
			Assert.Equal(2, parsed.Nodes.Count);
			Assert.Equal(AdventureMapRules.StartNodeId, parsed.Nodes[0].NodeId);
			Assert.Equal(AdventureMapRules.BossNodeId, parsed.Nodes[1].NodeId);
			AdventureRoadModel defaultRoad = Assert.Single(parsed.Roads);
			Assert.Equal(AdventureMapRules.StartNodeId, defaultRoad.From);
			Assert.Equal(AdventureMapRules.BossNodeId, defaultRoad.To);
			Assert.Contains("\"authoredMap\": true", json);
			Assert.Contains("\"from\": \"start\"", json);
			Assert.Contains("\"questGroups\": []", json);
			Assert.Contains("\"inventory\": []", json);
			Assert.Contains("\"emergentInterruptChance\": 0", json);
			Assert.DoesNotContain("newMapGenerationConfig", json);
		}

		[Fact]
		public void BriefFieldsRoundTrip_KeepsTitleAndDescription()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			model.BriefTitle = "Krum'Thak's Dominion";
			model.BriefDescription = "The orcs have taken root.";

			Assert.True(AdventureFileModel.TryParse(model.ToJson(), out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal("Krum'Thak's Dominion", parsed.BriefTitle);
			Assert.Equal("The orcs have taken root.", parsed.BriefDescription);
		}

		[Fact]
		public void BriefFields_DefaultToEmpty()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			string json = model.ToJson();
			Assert.Contains("\"briefTitle\": \"\"", json);
			Assert.Contains("\"briefDescription\": \"\"", json);

			Assert.True(AdventureFileModel.TryParse(json, out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(string.Empty, parsed.BriefTitle);
			Assert.Equal(string.Empty, parsed.BriefDescription);
		}

		[Fact]
		public void BackgroundRoundTrip_KeepsFileName()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			model.Background = AdventureMapRules.BackgroundFileName;

			Assert.True(AdventureFileModel.TryParse(model.ToJson(), out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(AdventureMapRules.BackgroundFileName, parsed.Background);
		}

		[Fact]
		public void NodesRoundTrip_KeepsQuestGroupForcedQuestAndExtraQuests()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			model.MapPrefab = AdventureMapPrefabRules.Wasteland;
			model.Nodes.Clear();
			model.Roads.Clear();
			model.Nodes.Add(new AdventureNodeModel
			{
				NodeId = "start",
				X = -2f,
				Y = 1.5f,
				Quests = new List<string> { "IntroForest" }
			});
			model.Nodes.Add(new AdventureNodeModel
			{
				NodeId = "woods1",
				X = 4f,
				Y = 0f,
				QuestGroup = "myWoodsPool"
			});
			model.Nodes.Add(new AdventureNodeModel
			{
				NodeId = "boss",
				ForcedQuest = "KrumThrone",
				Kind = AdventureNodeKindRules.Combat
			});
			model.Roads.Add(new AdventureRoadModel { From = "start", To = "woods1" });

			Assert.True(AdventureFileModel.TryParse(model.ToJson(), out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(AdventureMapPrefabRules.Wasteland, parsed.MapPrefab);
			Assert.True(parsed.AuthoredMap);
			Assert.Equal(3, parsed.Nodes.Count);
			Assert.Equal("start", parsed.Nodes[0].NodeId);
			Assert.Equal(-2f, parsed.Nodes[0].X);
			Assert.Equal(1.5f, parsed.Nodes[0].Y);
			Assert.Equal("IntroForest", Assert.Single(parsed.Nodes[0].Quests));
			Assert.Equal("myWoodsPool", parsed.Nodes[1].QuestGroup);
			Assert.Equal("KrumThrone", parsed.Nodes[2].ForcedQuest);
			Assert.Equal(AdventureNodeKindRules.None, parsed.Nodes[0].Kind);
			Assert.Equal(AdventureNodeKindRules.Combat, parsed.Nodes[2].Kind);
			AdventureRoadModel road = Assert.Single(parsed.Roads);
			Assert.Equal("start", road.From);
			Assert.Equal("woods1", road.To);
		}

		[Fact]
		public void QuestGroupsRoundTrip_KeepsNameAndQuests()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			model.QuestGroups.Add(new AdventureQuestGroupModel
			{
				Name = "myWoodsPool",
				Quests = new List<string> { "WolfRoad", "BoulderBlock" }
			});

			Assert.True(AdventureFileModel.TryParse(model.ToJson(), out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			AdventureQuestGroupModel group = Assert.Single(parsed.QuestGroups);
			Assert.Equal("myWoodsPool", group.Name);
			Assert.Equal(new[] { "WolfRoad", "BoulderBlock" }, group.Quests);
		}

		[Fact]
		public void GuildAndInventoryRoundTrip()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			model.GuildFood = 20;
			model.GuildLoot = 10;
			model.Inventory.Add("herbs");

			Assert.True(AdventureFileModel.TryParse(model.ToJson(), out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(20, parsed.GuildFood);
			Assert.Equal(10, parsed.GuildLoot);
			Assert.Equal("herbs", Assert.Single(parsed.Inventory));
		}

		[Fact]
		public void EmergentInterruptChance_AlwaysWritesZero()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			model.EmergentInterruptChance = 0.75f;

			string json = model.ToJson();
			Assert.Contains("\"emergentInterruptChance\": 0", json);
			Assert.True(AdventureFileModel.TryParse(json, out AdventureFileModel parsed, out string _));
			Assert.Equal(0f, parsed.EmergentInterruptChance);
		}

		[Fact]
		public void TryParse_SkipsRowsWithoutAnId()
		{
			string json = "{\"schemaVersion\":1,\"mapPrefab\":\"MapContentZogMapWIP\",\"defaultQuest\":\"rlDefault\","
				+ "\"defaultQuestGroup\":\"\",\"defaultEmergentQuestGroup\":\"\",\"emergentInterruptChance\":0,"
				+ "\"guild\":{\"food\":0,\"loot\":0},\"inventory\":[],"
				+ "\"questGroups\":[{\"name\":\"\",\"quests\":[]},{\"name\":\"real\",\"quests\":[\"WolfRoad\"]}],"
				+ "\"nodes\":[{\"nodeId\":\"\"},{\"nodeId\":\"start\"}]}";

			Assert.True(AdventureFileModel.TryParse(json, out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Single(parsed.QuestGroups);
			Assert.Equal("real", parsed.QuestGroups[0].Name);
			Assert.Single(parsed.Nodes);
			Assert.Equal("start", parsed.Nodes[0].NodeId);
		}

		[Fact]
		public void TryParse_EmptyStringYieldsCreateEmptyDefaults()
		{
			Assert.True(AdventureFileModel.TryParse(string.Empty, out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(AdventureMapPrefabRules.Forest, parsed.MapPrefab);
			Assert.True(parsed.AuthoredMap);
			Assert.Equal(2, parsed.Nodes.Count);
			Assert.Equal(AdventureMapRules.StartNodeId, parsed.Nodes[0].NodeId);
			Assert.Equal(AdventureMapRules.BossNodeId, parsed.Nodes[1].NodeId);
		}

		[Fact]
		public void TryParse_UnrecognizedText_FallsBackToDefaults()
		{
			Assert.True(AdventureFileModel.TryParse("{not json", out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(AdventureMapPrefabRules.Forest, parsed.MapPrefab);
			Assert.False(parsed.AuthoredMap);
			Assert.Empty(parsed.Nodes);
		}

		[Fact]
		public void TryParse_SchemaV1WithoutAuthoredMap_StaysReusedPrefab()
		{
			string json = "{\"schemaVersion\":1,\"mapPrefab\":\"MapContentWasteland\",\"defaultQuest\":\"rlDefault\","
				+ "\"defaultQuestGroup\":\"\",\"defaultEmergentQuestGroup\":\"\",\"emergentInterruptChance\":0,"
				+ "\"guild\":{\"food\":0,\"loot\":0},\"inventory\":[],\"questGroups\":[],"
				+ "\"nodes\":[{\"nodeId\":\"start\"},{\"nodeId\":\"woods1\"}]}";

			Assert.True(AdventureFileModel.TryParse(json, out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			Assert.False(parsed.AuthoredMap);
			Assert.Equal(AdventureMapPrefabRules.Wasteland, parsed.MapPrefab);
			Assert.Equal(2, parsed.Nodes.Count);
			Assert.Empty(parsed.Roads);
			Assert.Null(AdventureMapRules.PlayBlockReason(parsed));
		}

		[Fact]
		public void TryParse_UnterminatedNodesArray_ReturnsFalseWithError()
		{
			string json = "{\"schemaVersion\":1,\"nodes\":[{\"nodeId\":\"start\"}";

			Assert.False(AdventureFileModel.TryParse(json, out AdventureFileModel _, out string error));
			Assert.NotNull(error);
		}

		[Fact]
		public void Quests_RoundTrip_AllFields()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			model.Quests.Add(new AdventureQuestModel
			{
				Id = "LabWolfPack",
				Kind = "Combat",
				Tags = new List<string> { "COMBAT", "EASY" },
				Encounter = "combat_wolfRoad",
				RevealDistance = 2f,
				SimpleLootTier = "low",
				SimpleXpTier = "low",
				SimpleItemLootTableId = "lowHealing",
				ComplexLootTier = "mid",
				ComplexXpTier = "mid",
				ComplexItemLootTableId = "midHealing",
				ItemChanceKey = "rewards.itemChance.mid",
				LeaveDarknessKey = "rewards.darkness.leave"
			});

			string json = model.ToJson();
			Assert.True(AdventureFileModel.TryParse(json, out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			AdventureQuestModel quest = Assert.Single(parsed.Quests);
			Assert.Equal("LabWolfPack", quest.Id);
			Assert.Equal("Combat", quest.Kind);
			Assert.Equal(new List<string> { "COMBAT", "EASY" }, quest.Tags);
			Assert.Equal("combat_wolfRoad", quest.Encounter);
			Assert.Equal(2f, quest.RevealDistance);
			Assert.Equal("low", quest.SimpleLootTier);
			Assert.Equal("lowHealing", quest.SimpleItemLootTableId);
			Assert.Equal("mid", quest.ComplexLootTier);
			Assert.Equal("midHealing", quest.ComplexItemLootTableId);
			Assert.Equal("rewards.itemChance.mid", quest.ItemChanceKey);
			Assert.Equal("rewards.darkness.leave", quest.LeaveDarknessKey);
		}

		[Fact]
		public void Quests_Empty_RoundTripsAsEmptyList()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();

			Assert.True(AdventureFileModel.TryParse(model.ToJson(), out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Empty(parsed.Quests);
		}

		[Fact]
		public void Quests_MissingId_IsSkipped()
		{
			string json = "{\"schemaVersion\":2,\"labQuests\":[{\"kind\":\"Combat\",\"encounter\":\"combat_wolfRoad\"}]}";

			Assert.True(AdventureFileModel.TryParse(json, out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Empty(parsed.Quests);
		}

		[Fact]
		public void Quests_LabEncounterId_RoundTrips()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			model.Quests.Add(new AdventureQuestModel
			{
				Id = "LabWolfPack",
				LabEncounterId = "test_ageb8x"
			});

			Assert.True(AdventureFileModel.TryParse(model.ToJson(), out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			AdventureQuestModel quest = Assert.Single(parsed.Quests);
			Assert.Equal("test_ageb8x", quest.LabEncounterId);
		}

		[Fact]
		public void Quests_LabEncounterId_Unset_RoundTripsAsEmpty()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			model.Quests.Add(new AdventureQuestModel { Id = "LabWolfPack", Encounter = "combat_wolfRoad" });

			Assert.True(AdventureFileModel.TryParse(model.ToJson(), out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			AdventureQuestModel quest = Assert.Single(parsed.Quests);
			Assert.Equal(string.Empty, quest.LabEncounterId);
		}

		[Fact]
		public void Quests_DefaultTagsAreCombatWhenUnset()
		{
			string json = "{\"schemaVersion\":2,\"labQuests\":[{\"id\":\"LabWolfPack\",\"encounter\":\"combat_wolfRoad\"}]}";

			Assert.True(AdventureFileModel.TryParse(json, out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			AdventureQuestModel quest = Assert.Single(parsed.Quests);
			Assert.Equal(new List<string> { "COMBAT" }, quest.Tags);
		}
	}
}
