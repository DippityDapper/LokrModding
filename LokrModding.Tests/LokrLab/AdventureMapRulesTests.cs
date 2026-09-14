using System.Collections.Generic;
using LokrLab.Adventure;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class AdventureMapRulesTests
	{
		[Fact]
		public void PlayBlockReason_AuthoredNeedsStartAndHostArt()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			file.Nodes.Clear();
			Assert.Equal("Play: an authored map needs a start node.", AdventureMapRules.PlayBlockReason(file));

			file.MapPrefab = AdventureMapPrefabRules.Forest;
			file.Nodes.Add(new AdventureNodeModel { NodeId = "start" });
			Assert.Equal("Play: an authored map needs a boss node.", AdventureMapRules.PlayBlockReason(file));

			file.MapPrefab = string.Empty;
			AdventureMapRules.EnsureAuthoredDefaults(file);
			Assert.Equal("Play: set host map art before playing.", AdventureMapRules.PlayBlockReason(file));
		}

		[Fact]
		public void PlayBlockReason_ReusedPrefabOnlyNeedsMapPrefab()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			file.AuthoredMap = false;
			file.Nodes.Clear();
			Assert.Null(AdventureMapRules.PlayBlockReason(file));

			file.MapPrefab = string.Empty;
			Assert.Equal("Play: set a map prefab before playing.", AdventureMapRules.PlayBlockReason(file));
		}

		[Fact]
		public void ToggleRoad_AddsThenRemovesUndirectedPair()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			AdventureMapRules.AddNode(file, 4f, 0f);
			Assert.True(AdventureMapRules.ToggleRoad(file, "start", "node_2"));
			Assert.True(AdventureMapRules.HasRoad(file, "node_2", "start"));
			Assert.True(AdventureMapRules.ToggleRoad(file, "node_2", "start"));
			Assert.False(AdventureMapRules.HasRoad(file, "start", "node_2"));
		}

		[Fact]
		public void ToggleRoad_RejectsSelfAndMissingIds()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			Assert.False(AdventureMapRules.ToggleRoad(file, "start", "start"));
			Assert.False(AdventureMapRules.ToggleRoad(file, "start", "missing"));
		}

		[Fact]
		public void RemoveNode_RefusesStartAndDropsTouchingRoads()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			AdventureNodeModel extra = AdventureMapRules.AddNode(file, 2f, 3f);
			AdventureMapRules.ToggleRoad(file, "start", extra.NodeId);
			Assert.False(AdventureMapRules.RemoveNode(file, "start"));
			Assert.False(AdventureMapRules.RemoveNode(file, "boss"));
			Assert.True(AdventureMapRules.RemoveNode(file, extra.NodeId));
			Assert.False(AdventureMapRules.HasRoad(file, "start", extra.NodeId));
			Assert.Equal(2, file.Nodes.Count);
		}

		[Fact]
		public void RoadError_ReportsSelfLinkAndMissingEndpoint()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			file.Roads.Add(new AdventureRoadModel { From = "start", To = "start" });
			Assert.Equal("Play: a road cannot connect a node to itself.", AdventureMapRules.RoadError(file));

			file.Roads[0].To = "ghost";
			Assert.Equal("Play: a road points at a missing node.", AdventureMapRules.RoadError(file));
		}

		[Fact]
		public void HitNode_PicksNearestWithinRadius()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			AdventureMapRules.AddNode(file, 5f, 0f);
			Assert.Equal("start", AdventureMapRules.HitNode(file, 0.2f, 0.1f).NodeId);
			Assert.Null(AdventureMapRules.HitNode(file, 8f, 8f));
			Assert.Null(AdventureMapRules.HitNode(file, 1f, 0f));
		}

		[Fact]
		public void NodeHitRadiusFor_MatchesHalfTheLargerSide()
		{
			Assert.Equal(0.3f, AdventureMapRules.NodeHitRadiusFor(0.6f, 0.6f), 3);
			Assert.Equal(1f, AdventureMapRules.NodeHitRadiusFor(2f, 1f), 3);
			Assert.Equal(AdventureMapRules.NodeHitRadius, AdventureMapRules.NodeHitRadiusFor(0f, 0f), 3);
		}

		[Fact]
		public void WorldNormalized_RoundTripsInsideBounds()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			AdventureMapRules.WorldToNormalized(file, 0f, 0f, out float nx, out float ny);
			AdventureMapRules.NormalizedToWorld(file, nx, ny, out float x, out float y);
			Assert.Equal(0f, x, 3);
			Assert.Equal(0f, y, 3);
		}

		[Fact]
		public void ConvertToAuthored_DropsHyphenatedIdsAndGridsTerminals()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			file.AuthoredMap = false;
			file.Nodes = new List<AdventureNodeModel>
			{
				new AdventureNodeModel { NodeId = "start", QuestGroup = "keep" },
				new AdventureNodeModel { NodeId = "woods1" },
				new AdventureNodeModel { NodeId = "start-woods1" }
			};

			int removed = AdventureMapRules.ConvertToAuthored(file);

			Assert.Equal(1, removed);
			Assert.True(file.AuthoredMap);
			Assert.Equal(3, file.Nodes.Count);
			Assert.Equal("keep", file.Nodes[0].QuestGroup);
			Assert.True(AdventureMapRules.HasBossNode(file));
			Assert.Empty(file.Roads);
			Assert.False(string.Equals(file.Nodes[0].X.ToString(), file.Nodes[1].X.ToString())
				&& string.Equals(file.Nodes[0].Y.ToString(), file.Nodes[1].Y.ToString()));
		}

		[Fact]
		public void NextNodeId_SkipsStartAndExisting()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			Assert.Equal("node_2", AdventureMapRules.NextNodeId(file));
			file.Nodes.Add(new AdventureNodeModel { NodeId = "node_2" });
			Assert.Equal("node_3", AdventureMapRules.NextNodeId(file));
		}

		[Fact]
		public void HasCustomBackground_FalseWhenEmpty()
		{
			Assert.False(AdventureMapRules.HasCustomBackground(null));
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			Assert.False(AdventureMapRules.HasCustomBackground(file));
			file.Background = "  ";
			Assert.False(AdventureMapRules.HasCustomBackground(file));
			file.Background = AdventureMapRules.BackgroundFileName;
			Assert.True(AdventureMapRules.HasCustomBackground(file));
		}

		[Fact]
		public void ResolveBackgroundPath_RejectsTraversalAndJoinsSafeName()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			file.Background = AdventureMapRules.BackgroundFileName;
			Assert.Equal(
				System.IO.Path.Combine("/tmp/adv", AdventureMapRules.BackgroundFileName),
				AdventureMapRules.ResolveBackgroundPath("/tmp/adv", file));

			file.Background = "../escape.png";
			Assert.Null(AdventureMapRules.ResolveBackgroundPath("/tmp/adv", file));
			file.Background = "sub/bg.png";
			Assert.Null(AdventureMapRules.ResolveBackgroundPath("/tmp/adv", file));
			file.Background = "C:abs.png";
			Assert.Null(AdventureMapRules.ResolveBackgroundPath("/tmp/adv", file));
		}

		[Fact]
		public void UniformFitScale_PicksTheLimitingAxis()
		{
			Assert.Equal(0.5f, AdventureMapRules.UniformFitScale(10f, 10f, 20f, 10f), 3);
			Assert.Equal(0.5f, AdventureMapRules.UniformFitScale(10f, 10f, 10f, 20f), 3);
			AdventureMapRules.FitContentSize(32f, 20f, 16f, 8f, out float width, out float height);
			Assert.Equal(32f, width, 3);
			Assert.Equal(16f, height, 3);
		}

		[Fact]
		public void ViewToWorld_RoundTripsTheHoleCenter()
		{
			float scale = AdventureMapRules.ViewScale(800f, 400f, 32f, 20f, 2f);
			AdventureMapRules.ViewToWorld(400f, 200f, 800f, 400f, 1f, -2f, scale, out float x, out float y);
			Assert.Equal(1f, x, 3);
			Assert.Equal(-2f, y, 3);
			AdventureMapRules.WorldToView(x, y, 800f, 400f, 1f, -2f, scale, out float lx, out float ly);
			Assert.Equal(400f, lx, 3);
			Assert.Equal(200f, ly, 3);
		}

		[Fact]
		public void PathNodeFallbackSize_IsUsableWorldScale()
		{
			Assert.True(AdventureMapRules.PathNodeFallbackSize > 0.1f);
			Assert.True(AdventureMapRules.PathNodeFallbackSize < 2f);
		}

		[Fact]
		public void StraightPath_FivePointsKeepBothDefaultHops()
		{
			int length = AdventureMapRules.StraightPathPointCount;
			int mid = AdventureMapRules.IntermediateSplitIndex(length, 0.5f);
			int first = AdventureMapRules.SplitHopPointCount(0, mid);
			int second = AdventureMapRules.SplitHopPointCount(mid, length - 1);
			Assert.True(AdventureMapRules.HopSurvivesTravelDrops(first));
			Assert.True(AdventureMapRules.HopSurvivesTravelDrops(second));
			Assert.Equal(0f, AdventureMapRules.StraightPathT(0));
			Assert.Equal(1f, AdventureMapRules.StraightPathT(length - 1));
		}

		[Fact]
		public void StraightPath_ThreePointsLeaveTheSecondHopEmpty()
		{
			int mid = AdventureMapRules.IntermediateSplitIndex(3, 0.5f);
			Assert.False(AdventureMapRules.HopSurvivesTravelDrops(
				AdventureMapRules.SplitHopPointCount(mid, 2)));
		}

		[Fact]
		public void ClampZoom_StaysInRange()
		{
			Assert.Equal(AdventureMapRules.MinZoom, AdventureMapRules.ClampZoom(0.01f));
			Assert.Equal(AdventureMapRules.MaxZoom, AdventureMapRules.ClampZoom(99f));
			Assert.Equal(2f, AdventureMapRules.ClampZoom(2f));
		}

		[Fact]
		public void HitNode_HonorsCustomRadius()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			Assert.Null(AdventureMapRules.HitNode(file, 3f, 0f, 1f));
			Assert.Equal("start", AdventureMapRules.HitNode(file, 3f, 0f, 4f).NodeId);
		}

		[Fact]
		public void TryResolveAuthoredLayout_PlaySessionWinsOverDisk()
		{
			AdventureFileModel session = AdventureFileModel.CreateEmpty();
			session.AuthoredMap = true;
			AdventureFileModel disk = AdventureFileModel.CreateEmpty();
			disk.AuthoredMap = true;
			Assert.True(AdventureMapRules.TryResolveAuthoredLayout(
				true, session, "/session", disk, "/disk", out AdventureFileModel file, out string folder));
			Assert.Same(session, file);
			Assert.Equal("/session", folder);
		}

		[Fact]
		public void TryResolveAuthoredLayout_PolaroidStartUsesDiskWhenPlayIsNotActive()
		{
			AdventureFileModel session = AdventureFileModel.CreateEmpty();
			session.AuthoredMap = true;
			AdventureFileModel disk = AdventureFileModel.CreateEmpty();
			disk.AuthoredMap = true;
			Assert.True(AdventureMapRules.TryResolveAuthoredLayout(
				false, session, "/session", disk, "/disk", out AdventureFileModel file, out string folder));
			Assert.Same(disk, file);
			Assert.Equal("/disk", folder);
		}

		[Fact]
		public void TryResolveAuthoredLayout_ReusedPrefabSessionFallsThroughToDisk()
		{
			AdventureFileModel session = AdventureFileModel.CreateEmpty();
			session.AuthoredMap = false;
			AdventureFileModel disk = AdventureFileModel.CreateEmpty();
			disk.AuthoredMap = true;
			Assert.True(AdventureMapRules.TryResolveAuthoredLayout(
				true, session, "/session", disk, "/disk", out AdventureFileModel file, out string folder));
			Assert.Same(disk, file);
			Assert.Equal("/disk", folder);
		}

		[Fact]
		public void TryResolveAuthoredLayout_FalseWhenNeitherIsAuthored()
		{
			AdventureFileModel session = AdventureFileModel.CreateEmpty();
			session.AuthoredMap = false;
			AdventureFileModel disk = AdventureFileModel.CreateEmpty();
			disk.AuthoredMap = false;
			Assert.False(AdventureMapRules.TryResolveAuthoredLayout(
				true, session, "/session", disk, "/disk", out AdventureFileModel file, out string folder));
			Assert.Null(file);
			Assert.Null(folder);
		}
	}
}
