using LokrLab.Adventure;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class AtlasVanillaRootRulesTests
	{
		[Fact]
		public void IsInfrastructure_IsFalseForBareArt()
		{
			Assert.False(AtlasVanillaRootRules.IsInfrastructure(
				isSyntheticRoot: false,
				hasCamera: false,
				hasEventSystem: false,
				hasMetagame: false,
				hasHudWindow: false,
				hasOverlayCanvas: false));
		}

		[Fact]
		public void IsInfrastructure_IsTrueForHudWindow()
		{
			Assert.True(AtlasVanillaRootRules.IsInfrastructure(
				isSyntheticRoot: false,
				hasCamera: false,
				hasEventSystem: false,
				hasMetagame: false,
				hasHudWindow: true,
				hasOverlayCanvas: false));
		}

		[Fact]
		public void IsInfrastructure_IsTrueForCamera()
		{
			Assert.True(AtlasVanillaRootRules.IsInfrastructure(
				isSyntheticRoot: false,
				hasCamera: true,
				hasEventSystem: false,
				hasMetagame: false,
				hasHudWindow: false,
				hasOverlayCanvas: false));
		}

		[Fact]
		public void KeepEntireSubtree_KeepsHudWindow()
		{
			Assert.True(AtlasVanillaRootRules.KeepEntireSubtree(hasHudWindow: true, hasOverlayCanvas: false));
		}

		[Fact]
		public void KeepEntireSubtree_DoesNotKeepCamera()
		{
			Assert.False(AtlasVanillaRootRules.KeepEntireSubtree(hasHudWindow: false, hasOverlayCanvas: false));
		}

		[Fact]
		public void IsCanvasTable_MatchesVanillaFindName()
		{
			Assert.True(AtlasVanillaRootRules.IsCanvasTable("CanvasTable"));
			Assert.False(AtlasVanillaRootRules.IsCanvasTable("Canvas"));
			Assert.False(AtlasVanillaRootRules.IsCanvasTable("CanvasWorldBlock"));
		}

		[Fact]
		public void IsVanillaScreenSpaceTableChrome_MatchesCameraLockedFills()
		{
			Assert.True(AtlasVanillaRootRules.IsVanillaScreenSpaceTableChrome("Background (2)"));
			Assert.True(AtlasVanillaRootRules.IsVanillaScreenSpaceTableChrome("CanvasWorldBlock"));
			Assert.False(AtlasVanillaRootRules.IsVanillaScreenSpaceTableChrome("Background (1)"));
			Assert.False(AtlasVanillaRootRules.IsVanillaScreenSpaceTableChrome("WastelandAdventure"));
			Assert.False(AtlasVanillaRootRules.IsVanillaScreenSpaceTableChrome("AchievementNotificationCanvas"));
			Assert.False(AtlasVanillaRootRules.IsVanillaScreenSpaceTableChrome("CurtainOverAtlas"));
		}

		[Fact]
		public void KeepEntireSubtree_KeepsModalDialog()
		{
			Assert.True(AtlasVanillaRootRules.KeepEntireSubtree(
				hasHudWindow: false, hasOverlayCanvas: false, hasModalDialog: true));
		}

		[Fact]
		public void ShouldSkipNamedArtSweep_SkipsHudOrModalAncestor()
		{
			Assert.True(AtlasVanillaRootRules.ShouldSkipNamedArtSweep(hasHudOrModalAncestor: true));
			Assert.False(AtlasVanillaRootRules.ShouldSkipNamedArtSweep(hasHudOrModalAncestor: false));
		}

		[Fact]
		public void IsVanillaTableArt_StillMatchesTableBackgroundName()
		{
			Assert.True(AtlasVanillaRootRules.IsVanillaTableArt("Background (1)"));
			Assert.True(AtlasVanillaRootRules.IsVanillaTableArt("AtlasWindMillLookRight"));
			Assert.True(AtlasVanillaRootRules.IsVanillaTableArt("ForestAdventure"));
			Assert.False(AtlasVanillaRootRules.IsVanillaTableArt("Background (2)"));
			Assert.False(AtlasVanillaRootRules.IsVanillaTableArt("CanvasTable"));
		}

		[Fact]
		public void IsForestPhotoNode_MatchesLandscapeOnly()
		{
			Assert.False(AtlasVanillaRootRules.IsForestPhotoNode("Content"));
			Assert.True(AtlasVanillaRootRules.IsForestPhotoNode("ForestAdventure"));
			Assert.True(AtlasVanillaRootRules.IsForestPhotoNode("AdventureUnlocked"));
			Assert.False(AtlasVanillaRootRules.IsForestPhotoNode("AdventureLocked"));
			Assert.False(AtlasVanillaRootRules.IsForestPhotoNode("AdventureUnlocking"));
			Assert.False(AtlasVanillaRootRules.IsForestPhotoNode("Enabled"));
			Assert.False(AtlasVanillaRootRules.IsForestPhotoNode("CanvasTable"));
		}

		[Fact]
		public void IsPolaroidUnlockFxName_MatchesLockCanvases()
		{
			Assert.True(AtlasVanillaRootRules.IsPolaroidUnlockFxName("AdventureLocked"));
			Assert.True(AtlasVanillaRootRules.IsPolaroidUnlockFxName("AdventureUnlocking"));
			Assert.False(AtlasVanillaRootRules.IsPolaroidUnlockFxName("AdventureUnlocked"));
			Assert.False(AtlasVanillaRootRules.IsPolaroidUnlockFxName("Content"));
		}

		[Fact]
		public void IsPolaroidOverlayName_MatchesGoldArrow()
		{
			Assert.True(AtlasVanillaRootRules.IsPolaroidOverlayName("Enabled"));
			Assert.True(AtlasVanillaRootRules.IsPolaroidOverlayName("EnabledSelected"));
			Assert.False(AtlasVanillaRootRules.IsPolaroidOverlayName("Content"));
			Assert.False(AtlasVanillaRootRules.IsPolaroidOverlayName("ForestAdventure"));
		}

		[Fact]
		public void IsPolaroidOverlaySpriteName_MatchesSelectAdventure()
		{
			Assert.True(AtlasVanillaRootRules.IsPolaroidOverlaySpriteName("Asst_SelectAdventure01"));
			Assert.False(AtlasVanillaRootRules.IsPolaroidOverlaySpriteName("Asst_SlotAdventure_Forest"));
			Assert.False(AtlasVanillaRootRules.IsPolaroidOverlaySpriteName(null));
		}

		[Fact]
		public void ShouldMoveWhole_KeepsPolaroidUnderCanvasTable()
		{
			Assert.False(AtlasVanillaRootRules.ShouldMoveWhole(
				isPolaroid: true, isInfrastructure: true, hasArt: true));
		}

		[Fact]
		public void ShouldMoveWhole_KeepsHud()
		{
			Assert.False(AtlasVanillaRootRules.ShouldMoveWhole(
				isPolaroid: false, isInfrastructure: true, hasArt: true));
		}

		[Fact]
		public void ShouldMoveWhole_MovesTableArt()
		{
			Assert.True(AtlasVanillaRootRules.ShouldMoveWhole(
				isPolaroid: false, isInfrastructure: false, hasArt: true));
		}

		[Fact]
		public void ShouldMoveWhole_SkipsEmptyLogicNode()
		{
			Assert.False(AtlasVanillaRootRules.ShouldMoveWhole(
				isPolaroid: false, isInfrastructure: false, hasArt: false));
		}
	}
}
