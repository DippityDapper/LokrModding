using System.Collections.Generic;
using LokrLab.Adventure;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class AtlasMapRulesTests
	{
		[Fact]
		public void NormalizeBounds_ResetsDegenerateBox()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			file.MinX = 5f;
			file.MaxX = 5f;
			file.MinY = 3f;
			file.MaxY = 1f;

			AtlasMapRules.NormalizeBounds(file);

			Assert.Equal(AtlasMapRules.DefaultMinX, file.MinX);
			Assert.Equal(AtlasMapRules.DefaultMaxX, file.MaxX);
			Assert.Equal(AtlasMapRules.DefaultMinY, file.MinY);
			Assert.Equal(AtlasMapRules.DefaultMaxY, file.MaxY);
		}

		[Fact]
		public void NormalizeBounds_KeepsValidBox()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			file.MinX = -20f;
			file.MaxX = 20f;
			file.MinY = -12f;
			file.MaxY = 12f;

			AtlasMapRules.NormalizeBounds(file);

			Assert.Equal(-20f, file.MinX);
			Assert.Equal(20f, file.MaxX);
		}

		[Fact]
		public void FitBoundsToContent_CentersOnCurrentMidpoint()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			file.MinX = 0f;
			file.MaxX = 10f;
			file.MinY = -2f;
			file.MaxY = 2f;

			AtlasMapRules.FitBoundsToContent(file, 20f, 8f);

			Assert.Equal(-5f, file.MinX);
			Assert.Equal(15f, file.MaxX);
			Assert.Equal(-4f, file.MinY);
			Assert.Equal(4f, file.MaxY);
		}

		[Fact]
		public void FitBoundsToContent_IgnoresNonPositiveSize()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			float minX = file.MinX;
			AtlasMapRules.FitBoundsToContent(file, 0f, 4f);
			Assert.Equal(minX, file.MinX);
		}

		[Fact]
		public void ResetBoundsToDefault_WritesTheDefaultBox()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			file.MinX = -1f;
			file.MaxX = 1f;
			AtlasMapRules.ResetBoundsToDefault(file);
			Assert.Equal(AtlasMapRules.DefaultMinX, file.MinX);
			Assert.Equal(AtlasMapRules.DefaultMaxX, file.MaxX);
			Assert.Equal(AtlasMapRules.DefaultMinY, file.MinY);
			Assert.Equal(AtlasMapRules.DefaultMaxY, file.MaxY);
		}

		[Fact]
		public void ResolveRestingZoom_MatchesVanillaUnlockTweenFromMax()
		{
			Assert.Equal(7f, AtlasMapRules.ResolveRestingZoom(10f, 4f));
		}

		[Fact]
		public void ResolveWorldOffsetX_VanillaStaysAtOrigin()
		{
			List<string> order = new List<string> { "vanilla", "atlas_a", "atlas_b" };
			Assert.Equal(0f, AtlasMapRules.ResolveWorldOffsetX("vanilla", order));
			Assert.Equal(0f, AtlasMapRules.ResolveWorldOffsetX(null, order));
		}

		[Fact]
		public void ResolveWorldOffsetX_OwnersParkByCycleIndex()
		{
			List<string> order = new List<string> { "vanilla", "atlas_a", "atlas_b" };
			Assert.Equal(AtlasMapRules.AtlasParkSpacing, AtlasMapRules.ResolveWorldOffsetX("atlas_a", order));
			Assert.Equal(AtlasMapRules.AtlasParkSpacing * 2f, AtlasMapRules.ResolveWorldOffsetX("atlas_b", order));
			Assert.Equal(AtlasMapRules.AtlasParkSpacing, AtlasMapRules.ResolveWorldOffsetX("unknown", order));
		}

		[Fact]
		public void AddNode_MintsSequentialIds()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			AtlasAdventureNodeModel first = AtlasMapRules.AddNode(file, 1f, 2f);
			AtlasAdventureNodeModel second = AtlasMapRules.AddNode(file, 3f, 4f);

			Assert.Equal("node_1", first.NodeId);
			Assert.Equal("node_2", second.NodeId);
			Assert.Equal(2, file.Nodes.Count);
		}

		[Fact]
		public void AddNode_SkipsIdsAlreadyUsed()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			file.Nodes.Add(new AtlasAdventureNodeModel { NodeId = "node_1" });

			AtlasAdventureNodeModel added = AtlasMapRules.AddNode(file, 0f, 0f);

			Assert.Equal("node_2", added.NodeId);
		}

		[Fact]
		public void HitNode_FindsNearestWithinRadius()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			file.Nodes.Add(new AtlasAdventureNodeModel { NodeId = "far", X = 10f, Y = 10f });
			file.Nodes.Add(new AtlasAdventureNodeModel { NodeId = "near", X = 0.1f, Y = 0.1f });

			AtlasAdventureNodeModel hit = AtlasMapRules.HitNode(file, 0f, 0f, radius: 1f);

			Assert.NotNull(hit);
			Assert.Equal("near", hit.NodeId);
		}

		[Fact]
		public void TryRenameNode_RetargetsRequiredIdsAndRejectsDuplicates()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			AtlasAdventureNodeModel gate = AtlasMapRules.AddNode(file, 0f, 0f);
			AtlasAdventureNodeModel gated = AtlasMapRules.AddNode(file, 1f, 1f);
			gated.RequiredNodeId = gate.NodeId;

			Assert.True(AtlasMapRules.TryRenameNode(file, gate, "forest_gate"));
			Assert.Equal("forest_gate", gate.NodeId);
			Assert.Equal("forest_gate", gated.RequiredNodeId);

			Assert.False(AtlasMapRules.TryRenameNode(file, gated, "forest_gate"));
			Assert.Equal("node_2", gated.NodeId);
			Assert.False(AtlasMapRules.TryRenameNode(file, gate, "bad:id"));
			Assert.False(AtlasMapRules.TryRenameNode(file, gate, "bad/id"));
			Assert.False(AtlasMapRules.TryRenameNode(file, gate, "bad\\id"));
			Assert.False(AtlasMapRules.TryRenameNode(file, gate, ".."));
		}

		[Fact]
		public void SpriteFile_UsesPerNodeFolder()
		{
			Assert.Equal("nodes/node_1/brief.png", AtlasMapRules.SpriteFile("node_1", AtlasNodeSpriteRole.Brief));
			Assert.Equal("nodes/node_1/map.png", AtlasMapRules.SpriteFile("node_1", AtlasNodeSpriteRole.Map));
			Assert.Equal("nodes/node_1/map_locked.png", AtlasMapRules.SpriteFile("node_1", AtlasNodeSpriteRole.MapLocked));
			Assert.Equal("nodes/node_1/map_beaten.png", AtlasMapRules.SpriteFile("node_1", AtlasNodeSpriteRole.MapBeaten));
			Assert.Equal("nodes/node_1/slot.png", AtlasMapRules.SpriteFile("node_1", AtlasNodeSpriteRole.Slot));
		}

		[Fact]
		public void TryMapLegacySpriteFile_RewritesRootNames()
		{
			Assert.True(AtlasMapRules.TryMapLegacySpriteFile("node_node_1_map.png", out string map));
			Assert.Equal("nodes/node_1/map.png", map);
			Assert.True(AtlasMapRules.TryMapLegacySpriteFile("node_node_1_map_locked.png", out string locked));
			Assert.Equal("nodes/node_1/map_locked.png", locked);
			Assert.True(AtlasMapRules.TryMapLegacySpriteFile("node_node_1_map_beaten.png", out string beaten));
			Assert.Equal("nodes/node_1/map_beaten.png", beaten);
			Assert.True(AtlasMapRules.TryMapLegacySpriteFile("node_node_1_slot.png", out string slot));
			Assert.Equal("nodes/node_1/slot.png", slot);
			Assert.True(AtlasMapRules.TryMapLegacySpriteFile("node_node_1.png", out string brief));
			Assert.Equal("nodes/node_1/brief.png", brief);
			Assert.False(AtlasMapRules.TryMapLegacySpriteFile("nodes/node_1/map.png", out _));
		}

		[Fact]
		public void TryMapCanonicalToLegacy_RoundTripsFolderPaths()
		{
			Assert.True(AtlasMapRules.TryMapCanonicalToLegacy("nodes/node_1/map.png", out string legacy));
			Assert.Equal("node_node_1_map.png", legacy);
			Assert.True(AtlasMapRules.TryMapCanonicalToLegacy("nodes\\node_1\\brief.png", out string brief));
			Assert.Equal("node_node_1.png", brief);
		}

		[Fact]
		public void AddSpriteLookupRelatives_IncludesLegacyAndCanonical()
		{
			List<string> into = new List<string>();
			AtlasMapRules.AddSpriteLookupRelatives("node_node_1_map.png", into);
			Assert.Contains("node_node_1_map.png", into);
			Assert.Contains("nodes/node_1/map.png", into);
		}

		[Fact]
		public void TryRenameNode_RewritesSpriteFieldsIntoNewFolder()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			AtlasAdventureNodeModel node = AtlasMapRules.AddNode(file, 0f, 0f);
			node.Sprite = AtlasMapRules.LegacySpriteFile(node.NodeId, AtlasNodeSpriteRole.Brief);
			node.MapSprite = AtlasMapRules.SpriteFile(node.NodeId, AtlasNodeSpriteRole.Map);
			node.MapSpriteLocked = "custom.png";

			Assert.True(AtlasMapRules.TryRenameNode(file, node, "forest_gate"));
			Assert.Equal("nodes/forest_gate/brief.png", node.Sprite);
			Assert.Equal("nodes/forest_gate/map.png", node.MapSprite);
			Assert.Equal("custom.png", node.MapSpriteLocked);
		}

		[Fact]
		public void HitNode_ReturnsNullOutsideRadius()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			file.Nodes.Add(new AtlasAdventureNodeModel { NodeId = "far", X = 10f, Y = 10f });

			AtlasAdventureNodeModel hit = AtlasMapRules.HitNode(file, 0f, 0f, radius: 1f);

			Assert.Null(hit);
		}
	}
}
