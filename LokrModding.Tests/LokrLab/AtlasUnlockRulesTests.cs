using System.Collections.Generic;
using LokrLab.Adventure;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class AtlasUnlockRulesTests
	{
		[Fact]
		public void MissingAdventure_ReturnsFalse()
		{
			List<AtlasAdventureNodeModel> nodes = new List<AtlasAdventureNodeModel>
			{
				new AtlasAdventureNodeModel { NodeId = "n1", AdventureId = "a" }
			};

			Assert.False(AtlasUnlockRules.TryGetRequiredNodeId(nodes, "missing", out string required));
			Assert.Null(required);
		}

		[Fact]
		public void EmptyRequirement_ReturnsTrueWithEmptyId()
		{
			List<AtlasAdventureNodeModel> nodes = new List<AtlasAdventureNodeModel>
			{
				new AtlasAdventureNodeModel { NodeId = "n1", AdventureId = "a" }
			};

			Assert.True(AtlasUnlockRules.TryGetRequiredNodeId(nodes, "a", out string required));
			Assert.Equal(string.Empty, required);
		}

		[Fact]
		public void DropsSelfNodeIdAndBlanks()
		{
			List<AtlasAdventureNodeModel> nodes = new List<AtlasAdventureNodeModel>
			{
				new AtlasAdventureNodeModel
				{
					NodeId = "gated",
					AdventureId = "adv_b",
					RequiredNodeId = "gated"
				}
			};

			Assert.True(AtlasUnlockRules.TryGetRequiredNodeId(nodes, "adv_b", out string required));
			Assert.Equal(string.Empty, required);
		}

		[Fact]
		public void HotSwapDoesNotChangeRequiredNode()
		{
			AtlasAdventureNodeModel node = new AtlasAdventureNodeModel
			{
				NodeId = "gated",
				AdventureId = "old_adv",
				RequiredNodeId = "need_this"
			};
			List<AtlasAdventureNodeModel> nodes = new List<AtlasAdventureNodeModel> { node };

			Assert.True(AtlasUnlockRules.TryGetRequiredNodeId(nodes, "old_adv", out string before));
			node.AdventureId = "new_adv";
			Assert.True(AtlasUnlockRules.TryGetRequiredNodeId(nodes, "new_adv", out string after));
			Assert.Equal(before, after);
			Assert.Equal("need_this", after);
		}

		[Fact]
		public void NullNodesOrId_ReturnsFalse()
		{
			Assert.False(AtlasUnlockRules.TryGetRequiredNodeId(null, "a", out _));
			Assert.False(AtlasUnlockRules.TryGetRequiredNodeId(new List<AtlasAdventureNodeModel>(), null, out _));
		}

		[Fact]
		public void IsUnseenUnlock_RequiresGatedCompletedAndUnseen()
		{
			Assert.False(AtlasUnlockRules.IsUnseenUnlock(string.Empty, true, false));
			Assert.False(AtlasUnlockRules.IsUnseenUnlock("gate", false, false));
			Assert.False(AtlasUnlockRules.IsUnseenUnlock("gate", true, true));
			Assert.True(AtlasUnlockRules.IsUnseenUnlock("gate", true, false));
		}

		[Fact]
		public void AppendUnseenUnlockAdventureIds_SkipsAlwaysUnlockedAndSeen()
		{
			List<AtlasAdventureNodeModel> nodes = new List<AtlasAdventureNodeModel>
			{
				new AtlasAdventureNodeModel { NodeId = "start", AdventureId = "free" },
				new AtlasAdventureNodeModel { NodeId = "gated", AdventureId = "locked_adv", RequiredNodeId = "start" },
				new AtlasAdventureNodeModel { NodeId = "already", AdventureId = "seen_adv", RequiredNodeId = "start" }
			};
			List<string> into = new List<string> { "existing" };

			AtlasUnlockRules.AppendUnseenUnlockAdventureIds(
				nodes,
				nodeId => nodeId == "start",
				nodeId => nodeId == "already",
				into);

			Assert.Equal(new[] { "existing", "locked_adv" }, into);
		}

		[Fact]
		public void ResolveArtState_LockedUnlessUnseenUnlock()
		{
			Assert.Equal(AtlasPolaroidArtState.Locked, AtlasUnlockRules.ResolveArtState(true, false, false));
			Assert.Equal(AtlasPolaroidArtState.Unlocked, AtlasUnlockRules.ResolveArtState(true, true, false));
			Assert.Equal(AtlasPolaroidArtState.Beaten, AtlasUnlockRules.ResolveArtState(false, false, true));
			Assert.Equal(AtlasPolaroidArtState.Unlocked, AtlasUnlockRules.ResolveArtState(false, false, false));
		}

		[Fact]
		public void ResolveMapSpriteFile_FallsBackToUnlocked()
		{
			AtlasAdventureNodeModel node = new AtlasAdventureNodeModel
			{
				MapSprite = "map.png",
				MapSpriteLocked = "locked.png",
				MapSpriteBeaten = "beaten.png"
			};

			Assert.Equal("locked.png", AtlasUnlockRules.ResolveMapSpriteFile(node, AtlasPolaroidArtState.Locked));
			Assert.Equal("map.png", AtlasUnlockRules.ResolveMapSpriteFile(node, AtlasPolaroidArtState.Unlocked));
			Assert.Equal("beaten.png", AtlasUnlockRules.ResolveMapSpriteFile(node, AtlasPolaroidArtState.Beaten));

			node.MapSpriteLocked = string.Empty;
			node.MapSpriteBeaten = string.Empty;
			Assert.Equal("map.png", AtlasUnlockRules.ResolveMapSpriteFile(node, AtlasPolaroidArtState.Locked));
			Assert.Equal("map.png", AtlasUnlockRules.ResolveMapSpriteFile(node, AtlasPolaroidArtState.Beaten));
		}

		[Fact]
		public void ResolveSlotSpriteFile_PrefersSlotThenMapThenBrief()
		{
			AtlasAdventureNodeModel node = new AtlasAdventureNodeModel
			{
				Sprite = "brief.png",
				MapSprite = "map.png",
				SlotSprite = "slot.png",
				AdventureId = "adv"
			};

			Assert.Equal("slot.png", AtlasUnlockRules.ResolveSlotSpriteFile(node));
			node.SlotSprite = string.Empty;
			Assert.Equal("map.png", AtlasUnlockRules.ResolveSlotSpriteFile(node));
			node.MapSprite = string.Empty;
			Assert.Equal("brief.png", AtlasUnlockRules.ResolveSlotSpriteFile(node));

			Assert.True(AtlasUnlockRules.TryResolveSlotSpriteFile(new[] { node }, "adv", out string file));
			Assert.Equal("brief.png", file);
			Assert.False(AtlasUnlockRules.TryResolveSlotSpriteFile(new[] { node }, "missing", out _));
		}

		[Fact]
		public void SidecarMatchesSave_RequiresBothGuidsAndEquality()
		{
			Assert.False(AtlasUnlockRules.SidecarMatchesSave(null, "live"));
			Assert.False(AtlasUnlockRules.SidecarMatchesSave("", "live"));
			Assert.False(AtlasUnlockRules.SidecarMatchesSave("stored", ""));
			Assert.False(AtlasUnlockRules.SidecarMatchesSave("stored", "other"));
			Assert.True(AtlasUnlockRules.SidecarMatchesSave("abc", "abc"));
		}

		[Fact]
		public void ResolveReturnAtlasId_KeepsPreferredWhenInCycle()
		{
			List<string> order = new List<string> { "vanilla", "owner_a", "owner_b" };
			Assert.Equal("owner_a", AtlasUnlockRules.ResolveReturnAtlasId("owner_a", order, "vanilla"));
		}

		[Fact]
		public void ResolveReturnAtlasId_FallsBackWhenMissingOrEmpty()
		{
			List<string> order = new List<string> { "vanilla", "owner_a" };
			Assert.Equal("vanilla", AtlasUnlockRules.ResolveReturnAtlasId("deleted", order, "vanilla"));
			Assert.Equal("vanilla", AtlasUnlockRules.ResolveReturnAtlasId("", order, "vanilla"));
			Assert.Equal("vanilla", AtlasUnlockRules.ResolveReturnAtlasId("owner_a", null, "vanilla"));
		}

		[Fact]
		public void ShouldBlockAtlasSwitch_WhenRewardWindowOpen()
		{
			Assert.False(AtlasUnlockRules.ShouldBlockAtlasSwitch(false));
			Assert.True(AtlasUnlockRules.ShouldBlockAtlasSwitch(true));
		}

		[Fact]
		public void ResolveSessionStartAtlasId_SaveLoadAlwaysVanilla()
		{
			List<string> order = new List<string> { "vanilla", "owner_a" };
			Assert.Equal("vanilla", AtlasUnlockRules.ResolveSessionStartAtlasId(true, "owner_a", order, "vanilla"));
			Assert.Equal("owner_a", AtlasUnlockRules.ResolveSessionStartAtlasId(false, "owner_a", order, "vanilla"));
		}

		[Fact]
		public void ShouldForceCompleteUnlockOnSwitch_OnlyWhenSwitching()
		{
			Assert.False(AtlasUnlockRules.ShouldForceCompleteUnlockOnSwitch(false));
			Assert.True(AtlasUnlockRules.ShouldForceCompleteUnlockOnSwitch(true));
		}

		[Fact]
		public void IsUnlockOnCurrentAtlas_BakedPolaroidIsVanilla()
		{
			Assert.True(AtlasUnlockRules.IsUnlockOnCurrentAtlas(null, "vanilla"));
			Assert.False(AtlasUnlockRules.IsUnlockOnCurrentAtlas(null, "owner_a"));
			Assert.False(AtlasUnlockRules.IsUnlockOnCurrentAtlas("owner_a", "vanilla"));
			Assert.True(AtlasUnlockRules.IsUnlockOnCurrentAtlas("owner_a", "owner_a"));
		}

		[Fact]
		public void IsCloneOnAtlas_IgnoresOtherParks()
		{
			Assert.True(AtlasUnlockRules.IsCloneOnAtlas("owner_a", "owner_a"));
			Assert.False(AtlasUnlockRules.IsCloneOnAtlas("owner_a", "vanilla"));
			Assert.False(AtlasUnlockRules.IsCloneOnAtlas(null, "owner_a"));
		}

	}
}
