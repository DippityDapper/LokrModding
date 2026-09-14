using System.Collections.Generic;
using LokrLab.Adventure;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class AtlasCollisionRulesTests
	{
		private static AtlasAdventureNodeModel Node(string adventureId, float x, float y)
		{
			return new AtlasAdventureNodeModel { NodeId = "node_" + adventureId, X = x, Y = y, AdventureId = adventureId };
		}

		[Fact]
		public void NoOverlap_KeepsEveryNode()
		{
			List<AtlasAdventureNodeModel> nodes = new List<AtlasAdventureNodeModel>
			{
				Node("alpha", 0f, 0f),
				Node("beta", 10f, 10f),
				Node("gamma", -10f, -10f)
			};

			List<AtlasAdventureNodeModel> result = AtlasCollisionRules.ResolveCollisions(nodes, out List<string> warnings);

			Assert.Equal(3, result.Count);
			Assert.Empty(warnings);
		}

		[Fact]
		public void Overlap_KeepsAlphabeticallyFirstAdventureId()
		{
			List<AtlasAdventureNodeModel> nodes = new List<AtlasAdventureNodeModel>
			{
				Node("zebra_mod", 0f, 0f),
				Node("alpha_mod", 0.1f, 0.1f)
			};

			List<AtlasAdventureNodeModel> result = AtlasCollisionRules.ResolveCollisions(nodes, out List<string> warnings);

			Assert.Single(result);
			Assert.Equal("alpha_mod", result[0].AdventureId);
			Assert.Single(warnings);
			Assert.Contains("zebra_mod", warnings[0]);
			Assert.Contains("alpha_mod", warnings[0]);
		}

		[Fact]
		public void Overlap_IsOrderIndependent()
		{
			List<AtlasAdventureNodeModel> firstOrder = new List<AtlasAdventureNodeModel>
			{
				Node("zebra_mod", 0f, 0f),
				Node("alpha_mod", 0.1f, 0.1f)
			};
			List<AtlasAdventureNodeModel> secondOrder = new List<AtlasAdventureNodeModel>
			{
				Node("alpha_mod", 0.1f, 0.1f),
				Node("zebra_mod", 0f, 0f)
			};

			List<AtlasAdventureNodeModel> resultA = AtlasCollisionRules.ResolveCollisions(firstOrder, out _);
			List<AtlasAdventureNodeModel> resultB = AtlasCollisionRules.ResolveCollisions(secondOrder, out _);

			Assert.Equal("alpha_mod", resultA[0].AdventureId);
			Assert.Equal("alpha_mod", resultB[0].AdventureId);
		}

		[Fact]
		public void BlankAdventureIdNodes_PassThroughUnaffectedByCollisions()
		{
			List<AtlasAdventureNodeModel> nodes = new List<AtlasAdventureNodeModel>
			{
				new AtlasAdventureNodeModel { NodeId = "placeholder_1", X = 0f, Y = 0f, AdventureId = string.Empty },
				new AtlasAdventureNodeModel { NodeId = "placeholder_2", X = 0f, Y = 0f, AdventureId = string.Empty },
				Node("real_mod", 5f, 5f)
			};

			List<AtlasAdventureNodeModel> result = AtlasCollisionRules.ResolveCollisions(nodes, out List<string> warnings);

			Assert.Equal(3, result.Count);
			Assert.Empty(warnings);
		}

		[Fact]
		public void ThreeWayCluster_KeepsOnlyOneWinner()
		{
			List<AtlasAdventureNodeModel> nodes = new List<AtlasAdventureNodeModel>
			{
				Node("charlie_mod", 0f, 0f),
				Node("alpha_mod", 0.1f, 0f),
				Node("bravo_mod", -0.1f, 0f)
			};

			List<AtlasAdventureNodeModel> result = AtlasCollisionRules.ResolveCollisions(nodes, out List<string> warnings);

			Assert.Single(result);
			Assert.Equal("alpha_mod", result[0].AdventureId);
			Assert.Equal(2, warnings.Count);
		}

		[Fact]
		public void CustomCollisionRadius_IsRespected()
		{
			List<AtlasAdventureNodeModel> nodes = new List<AtlasAdventureNodeModel>
			{
				Node("alpha_mod", 0f, 0f),
				Node("beta_mod", 2f, 0f)
			};

			List<AtlasAdventureNodeModel> keptWide = AtlasCollisionRules.ResolveCollisions(nodes, out List<string> warningsWide, collisionRadius: 5f);
			List<AtlasAdventureNodeModel> keptNarrow = AtlasCollisionRules.ResolveCollisions(nodes, out List<string> warningsNarrow, collisionRadius: 0.5f);

			Assert.Single(keptWide);
			Assert.Single(warningsWide);
			Assert.Equal(2, keptNarrow.Count);
			Assert.Empty(warningsNarrow);
		}
	}
}
