using System.Collections.Generic;
using LokrLab;
using LokrLab.Adventure;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class AtlasBriefRulesTests
	{
		[Fact]
		public void TitleLocKey_PrefersAdventureId()
		{
			Assert.Equal(
				"ADVENTURE_BRIEF_test_cwykzd_TITLE",
				AtlasBriefRules.TitleLocKey("test_cwykzd", "node_1"));
		}

		[Fact]
		public void TitleLocKey_FallsBackToNodeId()
		{
			Assert.Equal(
				"ADVENTURE_BRIEF_node_1_TITLE",
				AtlasBriefRules.TitleLocKey(string.Empty, "node_1"));
		}

		[Fact]
		public void DescriptionLocKey_PrefersAdventureId()
		{
			Assert.Equal(
				"ADVENTURE_BRIEF_test_cwykzd_DESCRIPTION",
				AtlasBriefRules.DescriptionLocKey("test_cwykzd", "node_1"));
		}

		[Fact]
		public void DescriptionLocKey_FallsBackToNodeId()
		{
			Assert.Equal(
				"ADVENTURE_BRIEF_node_1_DESCRIPTION",
				AtlasBriefRules.DescriptionLocKey(string.Empty, "node_1"));
		}

		[Fact]
		public void DescriptionLocKey_EmptyWhenBothMissing()
		{
			Assert.Equal(string.Empty, AtlasBriefRules.DescriptionLocKey(null, null));
		}

		[Fact]
		public void RekeyBriefs_MovesNonEnglishTitleAndDescription()
		{
			Dictionary<string, Dictionary<string, string>> locs = new Dictionary<string, Dictionary<string, string>>();
			LabLocFiles.SetLocalizedValue(locs, "es", "ADVENTURE_BRIEF_node_1_TITLE", "titulo");
			LabLocFiles.SetLocalizedValue(locs, "es", "ADVENTURE_BRIEF_node_1_DESCRIPTION", "hola");

			AtlasBriefRules.RekeyBriefs(locs, string.Empty, "node_1", "adv_a", "node_1");

			Assert.Equal("titulo", LabLocFiles.GetLocalizedValue(locs, "es", "ADVENTURE_BRIEF_adv_a_TITLE"));
			Assert.Equal("hola", LabLocFiles.GetLocalizedValue(locs, "es", "ADVENTURE_BRIEF_adv_a_DESCRIPTION"));
			Assert.Equal(string.Empty, LabLocFiles.GetLocalizedValue(locs, "es", "ADVENTURE_BRIEF_node_1_TITLE"));
			Assert.Equal(string.Empty, LabLocFiles.GetLocalizedValue(locs, "es", "ADVENTURE_BRIEF_node_1_DESCRIPTION"));
		}

		[Fact]
		public void RekeyDescription_MovesNonEnglishValue()
		{
			Dictionary<string, Dictionary<string, string>> locs = new Dictionary<string, Dictionary<string, string>>();
			LabLocFiles.SetLocalizedValue(locs, "es", "ADVENTURE_BRIEF_node_1_DESCRIPTION", "hola");

			AtlasBriefRules.RekeyDescription(locs, string.Empty, "node_1", "adv_a", "node_1");

			Assert.Equal("hola", LabLocFiles.GetLocalizedValue(locs, "es", "ADVENTURE_BRIEF_adv_a_DESCRIPTION"));
			Assert.Equal(string.Empty, LabLocFiles.GetLocalizedValue(locs, "es", "ADVENTURE_BRIEF_node_1_DESCRIPTION"));
		}

		[Fact]
		public void SyncEnglishBriefs_WritesNonEmptyAndSkipsEmpty()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			file.Nodes.Add(new AtlasAdventureNodeModel
			{
				NodeId = "node_1",
				AdventureId = "adv_a",
				BriefTitle = "Wolf Road",
				BriefDescription = "Hello woods."
			});
			file.Nodes.Add(new AtlasAdventureNodeModel
			{
				NodeId = "node_2",
				AdventureId = "adv_b"
			});

			AtlasBriefRules.SyncEnglishBriefs(file);

			Assert.Equal("Wolf Road", LabLocFiles.GetLocalizedValue(
				file.Localizations, LabLocFiles.English, "ADVENTURE_BRIEF_adv_a_TITLE"));
			Assert.Equal("Hello woods.", LabLocFiles.GetLocalizedValue(
				file.Localizations, LabLocFiles.English, "ADVENTURE_BRIEF_adv_a_DESCRIPTION"));
			Assert.Equal(string.Empty, LabLocFiles.GetLocalizedValue(
				file.Localizations, LabLocFiles.English, "ADVENTURE_BRIEF_adv_b_TITLE"));
			Assert.Equal(string.Empty, LabLocFiles.GetLocalizedValue(
				file.Localizations, LabLocFiles.English, "ADVENTURE_BRIEF_adv_b_DESCRIPTION"));
		}

		[Fact]
		public void SyncEnglishDescriptions_WritesNonEmptyAndSkipsEmpty()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			file.Nodes.Add(new AtlasAdventureNodeModel
			{
				NodeId = "node_1",
				AdventureId = "adv_a",
				BriefDescription = "Hello woods."
			});
			file.Nodes.Add(new AtlasAdventureNodeModel
			{
				NodeId = "node_2",
				AdventureId = "adv_b"
			});

			AtlasBriefRules.SyncEnglishDescriptions(file);

			Assert.Equal("Hello woods.", LabLocFiles.GetLocalizedValue(
				file.Localizations, LabLocFiles.English, "ADVENTURE_BRIEF_adv_a_DESCRIPTION"));
			Assert.Equal(string.Empty, LabLocFiles.GetLocalizedValue(
				file.Localizations, LabLocFiles.English, "ADVENTURE_BRIEF_adv_b_DESCRIPTION"));
		}

		[Fact]
		public void SyncEnglishDescriptions_LastNonEmptyWinsSharedKey()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			file.Nodes.Add(new AtlasAdventureNodeModel
			{
				NodeId = "node_1",
				AdventureId = "adv_a",
				BriefDescription = "first"
			});
			file.Nodes.Add(new AtlasAdventureNodeModel
			{
				NodeId = "node_2",
				AdventureId = "adv_a",
				BriefDescription = "second"
			});

			AtlasBriefRules.SyncEnglishDescriptions(file);

			Assert.Equal("second", LabLocFiles.GetLocalizedValue(
				file.Localizations, LabLocFiles.English, "ADVENTURE_BRIEF_adv_a_DESCRIPTION"));
		}

		[Fact]
		public void ClearBriefsIfUnused_RemovesWhenLastUser()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			AtlasAdventureNodeModel only = new AtlasAdventureNodeModel
			{
				NodeId = "node_1",
				AdventureId = "adv_a"
			};
			file.Nodes.Add(only);
			LabLocFiles.SetLocalizedValue(file.Localizations, "es", "ADVENTURE_BRIEF_adv_a_TITLE", "titulo");
			LabLocFiles.SetLocalizedValue(file.Localizations, "es", "ADVENTURE_BRIEF_adv_a_DESCRIPTION", "hola");

			AtlasBriefRules.ClearBriefsIfUnused(file, only);

			Assert.Equal(string.Empty, LabLocFiles.GetLocalizedValue(file.Localizations, "es", "ADVENTURE_BRIEF_adv_a_TITLE"));
			Assert.Equal(string.Empty, LabLocFiles.GetLocalizedValue(file.Localizations, "es", "ADVENTURE_BRIEF_adv_a_DESCRIPTION"));
		}

		[Fact]
		public void ClearDescriptionIfUnused_KeepsSharedKey()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			AtlasAdventureNodeModel first = new AtlasAdventureNodeModel
			{
				NodeId = "node_1",
				AdventureId = "adv_a"
			};
			AtlasAdventureNodeModel second = new AtlasAdventureNodeModel
			{
				NodeId = "node_2",
				AdventureId = "adv_a"
			};
			file.Nodes.Add(first);
			file.Nodes.Add(second);
			LabLocFiles.SetLocalizedValue(file.Localizations, "es", "ADVENTURE_BRIEF_adv_a_DESCRIPTION", "hola");

			AtlasBriefRules.ClearDescriptionIfUnused(file, first);

			Assert.Equal("hola", LabLocFiles.GetLocalizedValue(file.Localizations, "es", "ADVENTURE_BRIEF_adv_a_DESCRIPTION"));
		}

		[Fact]
		public void ClearDescriptionIfUnused_RemovesWhenLastUser()
		{
			AtlasFileModel file = AtlasFileModel.CreateEmpty();
			AtlasAdventureNodeModel only = new AtlasAdventureNodeModel
			{
				NodeId = "node_1",
				AdventureId = "adv_a"
			};
			file.Nodes.Add(only);
			LabLocFiles.SetLocalizedValue(file.Localizations, "es", "ADVENTURE_BRIEF_adv_a_DESCRIPTION", "hola");

			AtlasBriefRules.ClearDescriptionIfUnused(file, only);

			Assert.Equal(string.Empty, LabLocFiles.GetLocalizedValue(file.Localizations, "es", "ADVENTURE_BRIEF_adv_a_DESCRIPTION"));
		}
	}
}
