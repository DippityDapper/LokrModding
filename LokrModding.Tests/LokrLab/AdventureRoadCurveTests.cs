using System.Collections.Generic;
using LokrLab.Adventure;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class AdventureRoadCurveTests
	{
		[Fact]
		public void Sample_StraightRoad_KeepsFiveLerpPoints()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			List<AdventureRoadKnot> samples = new List<AdventureRoadKnot>();
			Assert.True(AdventureRoadCurve.TrySample(file, file.Roads[0], samples));
			Assert.Equal(AdventureMapRules.StraightPathPointCount, samples.Count);
			Assert.Equal(0f, samples[0].X, 3);
			Assert.Equal(0f, samples[0].Y, 3);
			Assert.Equal(AdventureMapRules.DefaultBossX, samples[samples.Count - 1].X, 3);
			Assert.Equal(0f, samples[samples.Count - 1].Y, 3);
			Assert.Equal(AdventureMapRules.DefaultBossX * 0.5f, samples[2].X, 3);
		}

		[Fact]
		public void Sample_InteriorPoint_LeavesTheChord()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			file.Roads[0].Points.Add(new AdventureRoadPoint { X = 4f, Y = 6f });
			List<AdventureRoadKnot> samples = new List<AdventureRoadKnot>();
			Assert.True(AdventureRoadCurve.TrySample(file, file.Roads[0], samples));
			Assert.True(samples.Count > AdventureMapRules.StraightPathPointCount);
			bool offChord = false;
			for (int i = 0; i < samples.Count; i++)
			{
				if (samples[i].Y > 0.5f)
				{
					offChord = true;
					break;
				}
			}

			Assert.True(offChord);
			Assert.Equal(0f, samples[0].Y, 3);
			Assert.Equal(0f, samples[samples.Count - 1].Y, 3);
		}

		[Fact]
		public void InsertPoint_SnapsOntoTheStraightRoad()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			int index = AdventureRoadCurve.InsertPoint(file, file.Roads[0], 4f, 0.2f);
			Assert.Equal(0, index);
			AdventureRoadPoint point = Assert.Single(file.Roads[0].Points);
			Assert.Equal(4f, point.X, 1);
			Assert.InRange(point.Y, -0.3f, 0.3f);
		}

		[Fact]
		public void InsertPoint_OrdersKnotsAlongTheRoad()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			Assert.Equal(0, AdventureRoadCurve.InsertPoint(file, file.Roads[0], 6f, 0f));
			Assert.Equal(0, AdventureRoadCurve.InsertPoint(file, file.Roads[0], 2f, 0f));
			Assert.Equal(2, file.Roads[0].Points.Count);
			Assert.True(file.Roads[0].Points[0].X < file.Roads[0].Points[1].X);
		}

		[Fact]
		public void RemoveAndMovePoint_UpdateTheHandle()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			file.Roads[0].Points.Add(new AdventureRoadPoint { X = 3f, Y = 1f });
			Assert.True(AdventureRoadCurve.MovePoint(file.Roads[0], 0, 5f, 2f));
			Assert.Equal(5f, file.Roads[0].Points[0].X, 3);
			Assert.Equal(2f, file.Roads[0].Points[0].Y, 3);
			Assert.True(AdventureRoadCurve.RemovePoint(file.Roads[0], 0));
			Assert.Empty(file.Roads[0].Points);
			Assert.False(AdventureRoadCurve.RemovePoint(file.Roads[0], 0));
		}

		[Fact]
		public void HitHandle_PicksTheCloserKnot()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			AdventureMapRules.AddNode(file, 0f, 8f);
			AdventureMapRules.ToggleRoad(file, "start", "node_2");
			file.Roads[0].Points.Add(new AdventureRoadPoint { X = 4f, Y = 1f });
			file.Roads[1].Points.Add(new AdventureRoadPoint { X = 0f, Y = 4f });
			Assert.True(AdventureRoadCurve.TryHitHandle(file, 4.1f, 1.1f, out AdventureRoadModel road, out int index));
			Assert.Equal("boss", road.To);
			Assert.Equal(0, index);
		}

		[Fact]
		public void HitRoad_FindsTheBentRoadNotTheStraightOne()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			AdventureMapRules.AddNode(file, 0f, 8f);
			AdventureMapRules.ToggleRoad(file, "start", "node_2");
			file.Roads[0].Points.Add(new AdventureRoadPoint { X = 4f, Y = 4f });
			Assert.True(AdventureRoadCurve.TryHitRoad(file, 4f, 4f, out AdventureRoadModel road));
			Assert.Equal("boss", road.To);
		}

		[Fact]
		public void RoadsRoundTrip_KeepsCurvePoints()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			model.Roads[0].Points.Add(new AdventureRoadPoint { X = 1.25f, Y = -2f });
			model.Roads[0].Points.Add(new AdventureRoadPoint { X = 5f, Y = 3.5f });
			Assert.True(AdventureFileModel.TryParse(model.ToJson(), out AdventureFileModel parsed, out string error));
			Assert.Null(error);
			AdventureRoadModel road = Assert.Single(parsed.Roads);
			Assert.Equal(2, road.Points.Count);
			Assert.Equal(1.25f, road.Points[0].X, 3);
			Assert.Equal(-2f, road.Points[0].Y, 3);
			Assert.Equal(5f, road.Points[1].X, 3);
			Assert.Equal(3.5f, road.Points[1].Y, 3);
			Assert.Contains("\"points\":", model.ToJson());
		}

		[Fact]
		public void EmptyRoad_OmitsPointsArray()
		{
			AdventureFileModel model = AdventureFileModel.CreateEmpty();
			Assert.DoesNotContain("\"points\"", model.ToJson());
		}

		[Fact]
		public void HasInteriorPoints_FalseWhenEmpty()
		{
			Assert.False(AdventureRoadCurve.HasInteriorPoints(null));
			Assert.False(AdventureRoadCurve.HasInteriorPoints(new AdventureRoadModel()));
			AdventureRoadModel road = new AdventureRoadModel();
			road.Points.Add(new AdventureRoadPoint { X = 1f, Y = 1f });
			Assert.True(AdventureRoadCurve.HasInteriorPoints(road));
		}

		[Fact]
		public void RoadPixelThickness_IsTheFixedStroke()
		{
			Assert.Equal(8f, AdventureRoadCurve.RoadMinPixelThickness, 3);
			Assert.Equal(AdventureRoadCurve.RoadMinPixelThickness, AdventureRoadCurve.RoadPixelThickness(1f), 3);
			Assert.Equal(AdventureRoadCurve.RoadMinPixelThickness, AdventureRoadCurve.RoadPixelThickness(100f), 3);
		}

		[Fact]
		public void HandlePixelSize_IsHalfTheOriginalDiamond()
		{
			Assert.Equal(8f, AdventureRoadCurve.HandleMinPixelSize, 3);
			Assert.Equal(0.225f, AdventureRoadCurve.HandleWorldSize, 3);
			Assert.Equal(AdventureRoadCurve.HandleMinPixelSize, AdventureRoadCurve.HandlePixelSize(1f), 3);
		}

		[Fact]
		public void RoadHitRadiusAt_GrowsWhenZoomedOut()
		{
			float zoomedOut = AdventureRoadCurve.RoadHitRadiusAt(5f);
			float zoomedIn = AdventureRoadCurve.RoadHitRadiusAt(40f);
			Assert.True(zoomedOut > zoomedIn);
			Assert.True(zoomedOut > AdventureRoadCurve.RoadHitRadius);
			Assert.Equal(AdventureRoadCurve.RoadHitRadius, zoomedIn, 3);
		}

		[Fact]
		public void TryHitRoad_CustomRadiusPicksANearMiss()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			Assert.False(AdventureRoadCurve.TryHitRoad(file, 4f, 2f, out _));
			Assert.True(AdventureRoadCurve.TryHitRoad(file, 4f, 2f, 2.5f, out AdventureRoadModel road));
			Assert.Equal("boss", road.To);
		}
	}
}
