using System.IO;
using LokrAbilityLab.Editor;
using LokrLab;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class AbilityLocalizationTests
	{
		private static string NewTempFolder()
		{
			string folder = Path.Combine(Path.GetTempPath(), "lokr-ability-loc-" + Path.GetRandomFileName());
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
		public void LocStem_UsesLocalizationIdWhenSet()
		{
			AbilityFileModel model = new AbilityFileModel { Id = "fireball_ab12cd", LocalizationId = "fireball_shared" };
			Assert.Equal("fireball_shared", AbilityLocalization.LocStem(model));
		}

		[Fact]
		public void LocStem_FallsBackToId()
		{
			AbilityFileModel model = new AbilityFileModel { Id = "fireball_ab12cd", LocalizationId = string.Empty };
			Assert.Equal("fireball_ab12cd", AbilityLocalization.LocStem(model));
		}

		[Fact]
		public void SetKey_ThenGetKey_RoundTrips()
		{
			AbilityFileModel model = new AbilityFileModel();
			AbilityLocalization.SetKey(model, "en_US", "SKILL_x_NAME", "Fireball");
			Assert.Equal("Fireball", AbilityLocalization.GetKey(model, "en_US", "SKILL_x_NAME"));
		}

		[Fact]
		public void SetKey_EmptyValue_PrunesEmptyLocale()
		{
			AbilityFileModel model = new AbilityFileModel();
			AbilityLocalization.SetKey(model, "es", "SKILL_x_NAME", "Bola de fuego");
			Assert.True(model.Localizations.ContainsKey("es"));

			AbilityLocalization.SetKey(model, "es", "SKILL_x_NAME", string.Empty);
			Assert.False(model.Localizations.ContainsKey("es"));
		}

		[Fact]
		public void SetKey_EmptyValue_KeepsLocaleWhenOtherKeysRemain()
		{
			AbilityFileModel model = new AbilityFileModel();
			AbilityLocalization.SetKey(model, "es", "SKILL_x_NAME", "Bola de fuego");
			AbilityLocalization.SetKey(model, "es", "SKILL_x_DESCRIPTION", "Quema cosas.");

			AbilityLocalization.SetKey(model, "es", "SKILL_x_NAME", string.Empty);
			Assert.True(model.Localizations.ContainsKey("es"));
			Assert.Equal("Quema cosas.", AbilityLocalization.GetKey(model, "es", "SKILL_x_DESCRIPTION"));
		}

		[Fact]
		public void Save_ThenLoad_RoundTripsAcrossLocales()
		{
			string folder = NewTempFolder();
			try
			{
				AbilityFileModel model = new AbilityFileModel();
				AbilityLocalization.SetKey(model, "en_US", "SKILL_x_NAME", "Fireball");
				AbilityLocalization.SetKey(model, "es", "SKILL_x_NAME", "Bola de fuego");

				AbilityLocalization.Save(folder, model.Localizations);
				var loaded = AbilityLocalization.Load(folder);

				Assert.Equal("Fireball", loaded["en_US"]["SKILL_x_NAME"]);
				Assert.Equal("Bola de fuego", loaded["es"]["SKILL_x_NAME"]);
			}
			finally
			{
				Cleanup(folder);
			}
		}

		[Fact]
		public void Save_PreservesUnknownImportedKeys()
		{
			string folder = NewTempFolder();
			try
			{
				LabLocFiles.Upsert(folder, "en_US", "COMBAT_MODIFIER_burn_TITLE", "Burning");
				AbilityFileModel model = new AbilityFileModel();
				model.Localizations = AbilityLocalization.Load(folder);
				AbilityLocalization.SetKey(model, "en_US", "SKILL_x_NAME", "Fireball");

				AbilityLocalization.Save(folder, model.Localizations);

				Assert.Equal("Burning", LabLocFiles.Read(folder, "en_US", "COMBAT_MODIFIER_burn_TITLE"));
				Assert.Equal("Fireball", LabLocFiles.Read(folder, "en_US", "SKILL_x_NAME"));
			}
			finally
			{
				Cleanup(folder);
			}
		}
	}
}
