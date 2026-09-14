using System.Collections.Generic;
using System.IO;
using LokrLab;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class LabLocFilesTests
	{
		private static string NewTempFolder()
		{
			string folder = Path.Combine(Path.GetTempPath(), "lokr-loc-" + Path.GetRandomFileName());
			Directory.CreateDirectory(folder);
			return folder;
		}

		private static void Cleanup(string folder)
		{
			if (Directory.Exists(folder))
			{
				Directory.Delete(folder, true);
			}
		}

		[Fact]
		public void AllSuffixes_StartsWithEnglish()
		{
			Assert.Equal(LabLocFiles.English, LabLocFiles.AllSuffixes[0]);
			Assert.Equal(16, LabLocFiles.VanillaSuffixes.Count);
		}

		[Fact]
		public void RegisterExtraSuffix_AppendsAfterVanilla()
		{
			// No public unregister, so this asserts the size delta and new tail entry rather than
			// an exact total -- other tests in this class register their own extras too, and
			// LabLocFiles' registered-suffix list is process-lifetime static state.
			int before = LabLocFiles.AllSuffixes.Count;
			LabLocFiles.RegisterExtraSuffix("uk-test-append");
			Assert.Equal(before + 1, LabLocFiles.AllSuffixes.Count);
			Assert.Equal("uk-test-append", LabLocFiles.AllSuffixes[LabLocFiles.AllSuffixes.Count - 1]);
			Assert.Equal(LabLocFiles.English, LabLocFiles.AllSuffixes[0]);
		}

		[Fact]
		public void RegisterExtraSuffix_DuplicateIsNoOp()
		{
			LabLocFiles.RegisterExtraSuffix("uk-test-dup");
			int afterFirst = LabLocFiles.AllSuffixes.Count;
			LabLocFiles.RegisterExtraSuffix("uk-test-dup");
			Assert.Equal(afterFirst, LabLocFiles.AllSuffixes.Count);
		}

		[Fact]
		public void RegisterExtraSuffix_VanillaSuffixIsNoOp()
		{
			int before = LabLocFiles.AllSuffixes.Count;
			LabLocFiles.RegisterExtraSuffix("es");
			Assert.Equal(before, LabLocFiles.AllSuffixes.Count);
		}

		[Fact]
		public void RegisterExtraSuffix_NullOrEmptyIsNoOp()
		{
			int before = LabLocFiles.AllSuffixes.Count;
			LabLocFiles.RegisterExtraSuffix(null);
			LabLocFiles.RegisterExtraSuffix(string.Empty);
			Assert.Equal(before, LabLocFiles.AllSuffixes.Count);
		}

		[Fact]
		public void NonEnglishSuffixes_ExcludesEnglishOnly()
		{
			Assert.Equal(15, LabLocFiles.NonEnglishSuffixes.Count);
			Assert.DoesNotContain(LabLocFiles.English, LabLocFiles.NonEnglishSuffixes);
		}

		[Fact]
		public void Upsert_ThenRead_RoundTrips()
		{
			string folder = NewTempFolder();
			try
			{
				LabLocFiles.Upsert(folder, "en_US", "UNIT_foo_NAME_0001", "Foo");
				Assert.Equal("Foo", LabLocFiles.Read(folder, "en_US", "UNIT_foo_NAME_0001"));
				Assert.True(File.Exists(LabLocFiles.FilePath(folder, "en_US")));
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void Upsert_ExistingKey_ReplacesInPlace()
		{
			string folder = NewTempFolder();
			try
			{
				LabLocFiles.Upsert(folder, "en_US", "UNIT_foo_NAME_0001", "Foo");
				LabLocFiles.Upsert(folder, "en_US", "UNIT_foo_NAME_0001", "Bar");
				Assert.Equal("Bar", LabLocFiles.Read(folder, "en_US", "UNIT_foo_NAME_0001"));
				Assert.Single(File.ReadAllLines(LabLocFiles.FilePath(folder, "en_US")));
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void Upsert_EscapesQuotesInValue()
		{
			string folder = NewTempFolder();
			try
			{
				LabLocFiles.Upsert(folder, "en_US", "KEY", "Say \"hi\"");
				Assert.Equal("Say \"hi\"", LabLocFiles.Read(folder, "en_US", "KEY"));
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void Upsert_EscapesNewlineInValue_RoundTrips()
		{
			// Regression: a multiline field (e.g. Description) can legitimately contain a real
			// newline. Vanilla's own LocalizationManager.Load unescapes a literal two-character
			// "\n" sequence back into a real newline; before this was fixed, an un-escaped raw
			// newline split one KV entry across two physical lines in the file. The head half kept
			// matching the key pattern and got replaced clean on the next edit, but the orphaned
			// tail half never matched any key pattern and accumulated as permanent garbage lines.
			string folder = NewTempFolder();
			try
			{
				LabLocFiles.Upsert(folder, "en_US", "KEY", "Line one\nLine two");
				Assert.Equal("Line one\nLine two", LabLocFiles.Read(folder, "en_US", "KEY"));
				Assert.Single(File.ReadAllLines(LabLocFiles.FilePath(folder, "en_US")));
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void Upsert_NewlineValue_ThenReplaced_LeavesNoOrphanLines()
		{
			string folder = NewTempFolder();
			try
			{
				LabLocFiles.Upsert(folder, "en_US", "UNIT_x_NAME_0001", "Name");
				LabLocFiles.Upsert(folder, "en_US", "UNIT_x_LORE", "\nAssassin");
				LabLocFiles.Upsert(folder, "en_US", "UNIT_x_LORE", "English Assassin");

				string[] lines = File.ReadAllLines(LabLocFiles.FilePath(folder, "en_US"));
				Assert.Equal(2, lines.Length);
				Assert.Equal("English Assassin", LabLocFiles.Read(folder, "en_US", "UNIT_x_LORE"));
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void Upsert_NormalizesCarriageReturns()
		{
			string folder = NewTempFolder();
			try
			{
				LabLocFiles.Upsert(folder, "en_US", "KEY", "Line one\r\nLine two");
				Assert.Equal("Line one\nLine two", LabLocFiles.Read(folder, "en_US", "KEY"));
				Assert.Single(File.ReadAllLines(LabLocFiles.FilePath(folder, "en_US")));
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void RemoveKey_DeletesJustThatLine()
		{
			string folder = NewTempFolder();
			try
			{
				LabLocFiles.Upsert(folder, "en_US", "KEY_A", "A");
				LabLocFiles.Upsert(folder, "en_US", "KEY_B", "B");
				LabLocFiles.RemoveKey(folder, "en_US", "KEY_A");
				Assert.Null(LabLocFiles.Read(folder, "en_US", "KEY_A"));
				Assert.Equal("B", LabLocFiles.Read(folder, "en_US", "KEY_B"));
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void Read_MissingFile_ReturnsNull()
		{
			string folder = NewTempFolder();
			try
			{
				Assert.Null(LabLocFiles.Read(folder, "es", "KEY"));
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void ResolveReadPath_FallsBackToLegacyRootFile()
		{
			string folder = NewTempFolder();
			try
			{
				File.WriteAllText(LabLocFiles.LegacyFilePath(folder, "en_US"), "\"KEY\" = \"Legacy\"");
				Assert.Equal("Legacy", LabLocFiles.Read(folder, "en_US", "KEY"));
				Assert.Equal(LabLocFiles.LegacyFilePath(folder, "en_US"), LabLocFiles.ResolveReadPath(folder, "en_US"));
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void ResolveReadPath_PrefersNewFolderOverLegacy()
		{
			string folder = NewTempFolder();
			try
			{
				File.WriteAllText(LabLocFiles.LegacyFilePath(folder, "en_US"), "\"KEY\" = \"Legacy\"");
				LabLocFiles.Upsert(folder, "en_US", "KEY", "New");
				Assert.Equal("New", LabLocFiles.Read(folder, "en_US", "KEY"));
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void DeleteLegacyFile_RemovesRootFileOnly()
		{
			string folder = NewTempFolder();
			try
			{
				File.WriteAllText(LabLocFiles.LegacyFilePath(folder, "en_US"), "\"KEY\" = \"Legacy\"");
				LabLocFiles.Upsert(folder, "en_US", "KEY", "New");
				LabLocFiles.DeleteLegacyFile(folder, "en_US");
				Assert.False(File.Exists(LabLocFiles.LegacyFilePath(folder, "en_US")));
				Assert.True(File.Exists(LabLocFiles.FilePath(folder, "en_US")));
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void WriteAll_ThenReadAll_RoundTrips()
		{
			string folder = NewTempFolder();
			try
			{
				Dictionary<string, string> keys = new Dictionary<string, string>
				{
					{ "SKILL_fireball_NAME", "Fireball" },
					{ "SKILL_fireball_DESCRIPTION", "Burns things." },
				};
				LabLocFiles.WriteAll(folder, "en_US", keys);
				Dictionary<string, string> read = LabLocFiles.ReadAll(folder, "en_US");
				Assert.Equal(2, read.Count);
				Assert.Equal("Fireball", read["SKILL_fireball_NAME"]);
				Assert.Equal("Burns things.", read["SKILL_fireball_DESCRIPTION"]);
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void WriteAll_EmptyDictionary_DeletesExistingFile()
		{
			string folder = NewTempFolder();
			try
			{
				LabLocFiles.Upsert(folder, "es", "KEY", "Valor");
				Assert.True(File.Exists(LabLocFiles.FilePath(folder, "es")));

				LabLocFiles.WriteAll(folder, "es", new Dictionary<string, string>());
				Assert.False(File.Exists(LabLocFiles.FilePath(folder, "es")));
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void GetLocalizedValue_MissingLocaleOrKey_ReturnsEmpty()
		{
			Dictionary<string, Dictionary<string, string>> localizations = new Dictionary<string, Dictionary<string, string>>();
			Assert.Equal(string.Empty, LabLocFiles.GetLocalizedValue(localizations, "es", "KEY"));
			Assert.Equal(string.Empty, LabLocFiles.GetLocalizedValue(null, "es", "KEY"));
		}

		[Fact]
		public void SetLocalizedValue_ThenGet_RoundTrips()
		{
			Dictionary<string, Dictionary<string, string>> localizations = new Dictionary<string, Dictionary<string, string>>();
			LabLocFiles.SetLocalizedValue(localizations, "es", "KEY", "Valor");
			Assert.Equal("Valor", LabLocFiles.GetLocalizedValue(localizations, "es", "KEY"));
		}

		[Fact]
		public void SetLocalizedValue_EmptyValue_PrunesEmptyLocale()
		{
			Dictionary<string, Dictionary<string, string>> localizations = new Dictionary<string, Dictionary<string, string>>();
			LabLocFiles.SetLocalizedValue(localizations, "es", "KEY", "Valor");
			Assert.True(localizations.ContainsKey("es"));

			LabLocFiles.SetLocalizedValue(localizations, "es", "KEY", string.Empty);
			Assert.False(localizations.ContainsKey("es"));
		}

		[Fact]
		public void SetLocalizedValue_EmptyValue_KeepsLocaleWhenOtherKeysRemain()
		{
			Dictionary<string, Dictionary<string, string>> localizations = new Dictionary<string, Dictionary<string, string>>();
			LabLocFiles.SetLocalizedValue(localizations, "es", "KEY_A", "A");
			LabLocFiles.SetLocalizedValue(localizations, "es", "KEY_B", "B");

			LabLocFiles.SetLocalizedValue(localizations, "es", "KEY_A", string.Empty);
			Assert.True(localizations.ContainsKey("es"));
			Assert.Equal("B", LabLocFiles.GetLocalizedValue(localizations, "es", "KEY_B"));
		}

		[Fact]
		public void LoadAll_ThenSaveAll_RoundTripsAcrossLocales()
		{
			string folder = NewTempFolder();
			try
			{
				Dictionary<string, Dictionary<string, string>> localizations = new Dictionary<string, Dictionary<string, string>>();
				LabLocFiles.SetLocalizedValue(localizations, "en_US", "ENCOUNTER_COMMENT_abc123_TEXT", "Help!");
				LabLocFiles.SetLocalizedValue(localizations, "es", "ENCOUNTER_COMMENT_abc123_TEXT", "Ayuda!");

				LabLocFiles.SaveAll(folder, localizations);
				Dictionary<string, Dictionary<string, string>> loaded = LabLocFiles.LoadAll(folder);

				Assert.Equal("Help!", loaded["en_US"]["ENCOUNTER_COMMENT_abc123_TEXT"]);
				Assert.Equal("Ayuda!", loaded["es"]["ENCOUNTER_COMMENT_abc123_TEXT"]);
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void EncounterCommentLocKey_UsesCommentIdStem()
		{
			Assert.Equal("ENCOUNTER_COMMENT_abc123_TEXT", LokrLab.LabCatalogRules.EncounterCommentLocKey("abc123"));
		}

		[Fact]
		public void AdventureBriefLocKeys_UseAdventureIdStem()
		{
			Assert.Equal("ADVENTURE_BRIEF_forest_ab12cd_TITLE", LokrLab.LabCatalogRules.AdventureBriefTitleLocKey("forest_ab12cd"));
			Assert.Equal("ADVENTURE_BRIEF_forest_ab12cd_DESCRIPTION", LokrLab.LabCatalogRules.AdventureBriefDescriptionLocKey("forest_ab12cd"));
		}
	}
}
