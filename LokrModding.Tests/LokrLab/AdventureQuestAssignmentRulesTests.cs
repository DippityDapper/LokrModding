using System.Collections.Generic;
using LokrLab.Adventure;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class AdventureQuestAssignmentRulesTests
	{
		[Fact]
		public void QuestGroupIds_StartsWithEmptyThenNamedPools()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			file.QuestGroups.Add(new AdventureQuestGroupModel { Name = "Combat" });
			file.QuestGroups.Add(new AdventureQuestGroupModel { Name = "Recruit" });
			string[] ids = AdventureQuestAssignmentRules.QuestGroupIds(file, string.Empty);
			Assert.Equal(string.Empty, ids[0]);
			Assert.Contains("Combat", ids);
			Assert.Contains("Recruit", ids);
			Assert.Equal(AdventureQuestAssignmentRules.DefaultGroupLabel, AdventureQuestAssignmentRules.QuestGroupLabels(ids)[0]);
		}

		[Fact]
		public void QuestGroupIds_KeepsUnknownCurrent()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			string[] ids = AdventureQuestAssignmentRules.QuestGroupIds(file, "ghost");
			Assert.Contains("ghost", ids);
		}

		[Fact]
		public void ForcedQuestIds_CombatIncludesWolfRoadAndTravel()
		{
			string[] ids = AdventureQuestAssignmentRules.ForcedQuestIds(
				AdventureNodeKindRules.Combat, string.Empty, null);
			Assert.Equal(string.Empty, ids[0]);
			Assert.Contains(AdventureQuestCatalog.RlDefault, ids);
			Assert.Contains(AdventureQuestCatalog.WolfRoad, ids);
			Assert.DoesNotContain("TavernNew", ids);
		}

		[Fact]
		public void ForcedQuestIds_UnionsExtraAndCurrent()
		{
			string[] ids = AdventureQuestAssignmentRules.ForcedQuestIds(
				AdventureNodeKindRules.Combat, "CustomBoss", new[] { "WolfRoadExtra" });
			Assert.Contains("WolfRoadExtra", ids);
			Assert.Contains("CustomBoss", ids);
		}

		[Fact]
		public void TryApplyKindGroup_FillsBlankGroupWhenPoolExists()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			file.QuestGroups.Add(new AdventureQuestGroupModel { Name = "Combat" });
			AdventureNodeModel node = file.Nodes[0];
			Assert.True(AdventureQuestAssignmentRules.TryApplyKindGroup(file, node, AdventureNodeKindRules.Combat));
			Assert.Equal("Combat", node.QuestGroup);
			Assert.False(AdventureQuestAssignmentRules.TryApplyKindGroup(file, node, AdventureNodeKindRules.Recruit));
		}

		[Fact]
		public void Describe_ForcedQuestWins()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			file.Nodes[0].ForcedQuest = "WolfRoad";
			Assert.Equal("Plays WolfRoad (forced, skips the pool).",
				AdventureQuestAssignmentRules.Describe(file, file.Nodes[0]));
		}

		[Fact]
		public void Describe_EmptyPoolFallsBackToDefaultQuest()
		{
			AdventureFileModel file = AdventureFileModel.CreateEmpty();
			file.QuestGroups.Add(new AdventureQuestGroupModel { Name = "Combat" });
			file.Nodes[0].QuestGroup = "Combat";
			Assert.Equal("Pool 'Combat' is empty. Play uses default quest rlDefault.",
				AdventureQuestAssignmentRules.Describe(file, file.Nodes[0]));
		}

		[Fact]
		public void Catalog_ContainsDocumentedIds()
		{
			Assert.True(AdventureQuestCatalog.Contains("TavernNew"));
			Assert.True(AdventureQuestCatalog.Contains(AdventureQuestCatalog.KrumThrone));
			Assert.False(AdventureQuestCatalog.Contains("not-a-quest"));
		}
	}
}
