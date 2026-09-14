using System.Collections.Generic;
using LokrLab.Adventure;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class AtlasFileModelTests
	{
		[Fact]
		public void EmptyRoundTrip_KeepsDefaults()
		{
			AtlasFileModel empty = AtlasFileModel.CreateEmpty();
			string json = empty.ToJson();

			Assert.True(AtlasFileModel.TryParse(json, out AtlasFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(AtlasFileModel.CurrentSchemaVersion, parsed.SchemaVersion);
			Assert.Equal(AtlasMode.Owner, parsed.Mode);
			Assert.Equal(AtlasFileModel.VanillaAtlasId, parsed.TargetAtlasId);
			Assert.Equal(string.Empty, parsed.Background);
			Assert.Equal(string.Empty, parsed.Music);
			Assert.Empty(parsed.Nodes);
		}

		[Fact]
		public void RoundTrip_PreservesExtensionModeAndNodes()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			file.Mode = AtlasMode.Extension;
			file.TargetAtlasId = AtlasFileModel.VanillaAtlasId;
			file.Nodes.Add(new AtlasAdventureNodeModel
			{
				NodeId = "node_1",
				X = 3.5f,
				Y = -2f,
				Sprite = "node_1.png",
				MapSprite = "node_1_map.png",
				MapSpriteLocked = "node_1_map_locked.png",
				MapSpriteBeaten = "node_1_map_beaten.png",
				SlotSprite = "node_1_slot.png",
				AdventureId = "my_mod_adventure",
				BriefTitle = "Wolf Road",
				BriefDescription = "The orcs have taken root.",
				RequiredNodeId = "gate_node"
			});
			file.Nodes.Add(new AtlasAdventureNodeModel
			{
				NodeId = "node_2",
				X = 1f,
				Y = 1f
			});

			string json = file.ToJson();
			Assert.True(AtlasFileModel.TryParse(json, out AtlasFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(AtlasMode.Extension, parsed.Mode);
			Assert.Equal(AtlasFileModel.VanillaAtlasId, parsed.TargetAtlasId);
			Assert.Equal(2, parsed.Nodes.Count);

			AtlasAdventureNodeModel first = parsed.Nodes[0];
			Assert.Equal("node_1", first.NodeId);
			Assert.Equal(3.5f, first.X);
			Assert.Equal(-2f, first.Y);
			Assert.Equal("node_1.png", first.Sprite);
			Assert.Equal("node_1_map.png", first.MapSprite);
			Assert.Equal("node_1_map_locked.png", first.MapSpriteLocked);
			Assert.Equal("node_1_map_beaten.png", first.MapSpriteBeaten);
			Assert.Equal("node_1_slot.png", first.SlotSprite);
			Assert.Equal("my_mod_adventure", first.AdventureId);
			Assert.Equal("Wolf Road", first.BriefTitle);
			Assert.Equal("The orcs have taken root.", first.BriefDescription);
			Assert.Equal("gate_node", first.RequiredNodeId);

			AtlasAdventureNodeModel second = parsed.Nodes[1];
			Assert.Equal("node_2", second.NodeId);
			Assert.Equal(string.Empty, second.Sprite);
			Assert.Equal(string.Empty, second.MapSprite);
			Assert.Equal(string.Empty, second.MapSpriteLocked);
			Assert.Equal(string.Empty, second.MapSpriteBeaten);
			Assert.Equal(string.Empty, second.SlotSprite);
			Assert.Equal(string.Empty, second.AdventureId);
			Assert.Equal(string.Empty, second.BriefTitle);
			Assert.Equal(string.Empty, second.BriefDescription);
		}

		[Fact]
		public void RoundTrip_PreservesOwnerBoundsAndDisplayOrder()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			file.Mode = AtlasMode.Owner;
			file.Background = "my_background.png";
			file.Music = "music/theme.wav";
			file.MinX = -20f;
			file.MinY = -12f;
			file.MaxX = 20f;
			file.MaxY = 12f;
			file.DisplayOrder = 3;

			string json = file.ToJson();
			Assert.True(AtlasFileModel.TryParse(json, out AtlasFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Equal(AtlasMode.Owner, parsed.Mode);
			Assert.Equal("my_background.png", parsed.Background);
			Assert.Equal("music/theme.wav", parsed.Music);
			Assert.Equal(-20f, parsed.MinX);
			Assert.Equal(-12f, parsed.MinY);
			Assert.Equal(20f, parsed.MaxX);
			Assert.Equal(12f, parsed.MaxY);
			Assert.Equal(3, parsed.DisplayOrder);
		}

		[Fact]
		public void LoadOrEmpty_MissingFolder_ReturnsEmpty()
		{
			AtlasFileModel model = AtlasFileModel.LoadOrEmpty(null);
			Assert.Equal(AtlasMode.Owner, model.Mode);
			Assert.Empty(model.Nodes);
		}

		[Fact]
		public void NodeCount_ReflectsNodesList()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			Assert.Equal(0, file.NodeCount);
			file.Nodes.Add(new AtlasAdventureNodeModel { NodeId = "a" });
			Assert.Equal(1, file.NodeCount);
		}

		[Fact]
		public void Parse_ReadsLegacyRequiredNodeIdsArrayAsFirstId()
		{
			const string json = "{\"schemaVersion\":1,\"mode\":\"Owner\",\"nodes\":["
				+ "{\"nodeId\":\"gated\",\"adventureId\":\"adv\",\"requiredNodeIds\":[\"gate_node\",\"ignored\"]}"
				+ "]}";

			Assert.True(AtlasFileModel.TryParse(json, out AtlasFileModel parsed, out string error));
			Assert.Null(error);
			Assert.Single(parsed.Nodes);
			Assert.Equal("gate_node", parsed.Nodes[0].RequiredNodeId);
		}
	}
}
