using System;
using System.Collections.Generic;
using System.IO;
using LokrLab.Encounter;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class EncounterMusicRulesTests
	{
		private static EncounterExplorationRules.HexPos Hex(int q, int r)
		{
			return new EncounterExplorationRules.HexPos(q, r, -q - r);
		}

		[Fact]
		public void Label_DefaultStopAndFileName()
		{
			Assert.Equal(EncounterMusicRules.DefaultLabel, EncounterMusicRules.Label(""));
			Assert.Equal(EncounterMusicRules.StopLabel, EncounterMusicRules.Label("stop"));
			Assert.Equal("WAV — forest", EncounterMusicRules.Label("music/forest.wav"));
			Assert.Equal("Vanilla — Mountain Fight Outside",
				EncounterMusicRules.Label("DynamicSoundGroupHUDMusicMountainFightOutside"));
			Assert.True(EncounterMusicRules.IsWav("music/forest.wav"));
			Assert.True(EncounterMusicRules.IsVanilla("DynamicSoundGroupHUDMusicMountainFightOutside"));
			Assert.True(EncounterMusicRules.IsHudGroup("dynamicsoundgrouphudmusicmaintheme"));
			Assert.False(EncounterMusicRules.IsHudGroup("Music"));
			Assert.True(EncounterMusicRules.CueMatchesTrack(
				"dynamicsoundgrouphudmusicmaintheme", "Kingdom Rush - MainTheme"));
			Assert.True(EncounterMusicRules.CueMatchesTrack(
				"DynamicSoundGroupHUDMusicForestFightOutside", "Forest Fight Outside"));
			Assert.True(EncounterMusicRules.CueMatchesTrack(
				"dynamicsoundgrouphudmusicmaintheme", "krl_music_main_theme"));
			Assert.True(EncounterMusicRules.CueMatchesTrack(
				"dynamicsoundgrouphudmusiccomicpostcredit", "krl_music_comic_post_credits"));
			Assert.True(EncounterMusicRules.CueMatchesTrack(
				"dynamicsoundgrouphudmusiccomicforestmap", "krl_music_comic_forest"));
			Assert.True(EncounterMusicRules.CueMatchesTrack(
				"dynamicsoundgrouphudmusicmountainfightboss", "krl_music_combat_mountain_boss"));
			Assert.True(EncounterMusicRules.CueMatchesTrack(
				"dynamicsoundgrouphudmusictutorialmap", "krl_music_tutorial"));
			Assert.True(EncounterMusicRules.CueMatchesTrack(
				"dynamicsoundgrouphudmusicsilveroakfightboss", "krl_music_combat_silveroak_boss"));
			Assert.False(EncounterMusicRules.CueMatchesTrack(
				"dynamicsoundgrouphudmusicmountainmap", "krl_music_combat_mountain_boss"));
			Assert.False(EncounterMusicRules.CueMatchesTrack(
				"dynamicsoundgrouphudmusicmountainfightboss", "krl_music_combat_forest_outside"));
			Assert.False(EncounterMusicRules.CueMatchesTrack("dynamicsoundgrouphudmusicmaintheme", "Music"));
			Assert.False(EncounterMusicRules.IsWav("stop"));
			Assert.False(EncounterMusicRules.IsVanilla("music/forest.wav"));
		}

		[Fact]
		public void TryResolve_RejectsStopEscapeAndMissing()
		{
			string folder = Path.Combine(Path.GetTempPath(), "lokr-music-" + Guid.NewGuid().ToString("N"));
			Directory.CreateDirectory(Path.Combine(folder, EncounterMusicRules.FolderName));
			try
			{
				string full;
				Assert.False(EncounterMusicRules.TryResolve(folder, "stop", out full));
				Assert.False(EncounterMusicRules.TryResolve(folder, "DynamicSoundGroupHUDMusicMountainFightOutside", out full));
				Assert.False(EncounterMusicRules.TryResolve(folder, "music/../secret.wav", out full));
				Assert.False(EncounterMusicRules.TryResolve(folder, "music/missing.wav", out full));
			}
			finally
			{
				Directory.Delete(folder, true);
			}
		}

		[Fact]
		public void TryImportAndList_RoundTripsWav()
		{
			string folder = Path.Combine(Path.GetTempPath(), "lokr-music-" + Guid.NewGuid().ToString("N"));
			string source = Path.Combine(Path.GetTempPath(), "lokr-src-" + Guid.NewGuid().ToString("N") + ".wav");
			File.WriteAllBytes(source, new byte[] { 1, 2, 3, 4 });
			try
			{
				string relative = EncounterMusicRules.TryImport(folder, source);
				Assert.Equal("music/" + Path.GetFileName(source), relative);
				List<string> listed = EncounterMusicRules.ListRelativeWavs(folder);
				Assert.Contains(relative, listed);
				string full;
				Assert.True(EncounterMusicRules.TryResolve(folder, relative, out full));
				Assert.True(File.Exists(full));
			}
			finally
			{
				File.Delete(source);
				if (Directory.Exists(folder))
				{
					Directory.Delete(folder, true);
				}
			}
		}

		[Fact]
		public void Consume_FirstCatalogCueWinsAndConsumesOverlap()
		{
			EncounterExplorationRules.HexPos here = Hex(0, 0);
			List<EncounterTriggerModel> catalog = new List<EncounterTriggerModel>
			{
				new EncounterTriggerModel { Id = "a", Music = "music/a.wav" },
				new EncounterTriggerModel { Id = "b", Music = "music/b.wav" }
			};
			Dictionary<string, HashSet<EncounterExplorationRules.HexPos>> regions =
				new Dictionary<string, HashSet<EncounterExplorationRules.HexPos>>
				{
					["a"] = new HashSet<EncounterExplorationRules.HexPos> { here },
					["b"] = new HashSet<EncounterExplorationRules.HexPos> { here }
				};
			HashSet<string> fired = new HashSet<string>(StringComparer.Ordinal);

			string first = EncounterMusicRules.Consume(catalog, regions, new[] { here }, fired);
			Assert.Equal("music/a.wav", first);
			Assert.Contains("a", fired);
			Assert.Contains("b", fired);

			string second = EncounterMusicRules.Consume(catalog, regions, new[] { here }, fired);
			Assert.Null(second);
		}

		[Fact]
		public void Consume_SkipsEmptyMusicButStillFires()
		{
			EncounterExplorationRules.HexPos here = Hex(1, 0);
			List<EncounterTriggerModel> catalog = new List<EncounterTriggerModel>
			{
				new EncounterTriggerModel { Id = "silent", Music = "" },
				new EncounterTriggerModel { Id = "loud", Music = "music/loud.wav" }
			};
			Dictionary<string, HashSet<EncounterExplorationRules.HexPos>> regions =
				new Dictionary<string, HashSet<EncounterExplorationRules.HexPos>>
				{
					["silent"] = new HashSet<EncounterExplorationRules.HexPos> { here },
					["loud"] = new HashSet<EncounterExplorationRules.HexPos> { here }
				};
			HashSet<string> fired = new HashSet<string>(StringComparer.Ordinal);

			string cue = EncounterMusicRules.Consume(catalog, regions, new[] { here }, fired);
			Assert.Equal("music/loud.wav", cue);
		}

		[Fact]
		public void Consume_SkipsTriggerOwnedByAPocket()
		{
			EncounterExplorationRules.HexPos here = Hex(0, 0);
			List<EncounterTriggerModel> catalog = new List<EncounterTriggerModel>
			{
				new EncounterTriggerModel { Id = "gate", PocketKey = "island", Music = "music/gate.wav" }
			};
			Dictionary<string, HashSet<EncounterExplorationRules.HexPos>> regions =
				new Dictionary<string, HashSet<EncounterExplorationRules.HexPos>>
				{
					["gate"] = new HashSet<EncounterExplorationRules.HexPos> { here }
				};
			HashSet<string> fired = new HashSet<string>(StringComparer.Ordinal);

			Assert.Null(EncounterMusicRules.Consume(catalog, regions, new[] { here }, fired));
			Assert.Empty(fired);
		}
	}
}
