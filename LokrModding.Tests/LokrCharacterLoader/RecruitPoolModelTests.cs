using LokrCharacterLoader;
using Xunit;

namespace LokrModding.Tests.CharacterLoader
{
	public sealed class RecruitPoolModelTests
	{
		[Fact]
		public void Parse_Empty_ReturnsAllModeWithDefaultProperties()
		{
			RecruitConfig config = RecruitConfig.Parse(string.Empty);

			Assert.Equal(RecruitMode.All, config.Mode);
			Assert.Equal(string.Empty, config.Properties.DialogText);
			Assert.Equal(0, config.Properties.GoldCost);
			Assert.Equal(0, config.Properties.GemCost);
			Assert.Equal(1f, config.Properties.Weight);
			Assert.Empty(config.Taverns);
			Assert.Empty(config.ExcludedTavernIds);
		}

		[Fact]
		public void AllMode_RoundTrips_SharedProperties()
		{
			RecruitConfig config = new RecruitConfig
			{
				Mode = RecruitMode.All,
				Properties = new RecruitPropertySet
				{
					DialogText = "Care to join me?",
					GoldCost = 50,
					GemCost = 2,
					UnlockAchievement = "after_tutorial",
					RequiresHeroTag = "Knight",
					Weight = 1.5f
				}
			};

			string json = config.ToJson();
			RecruitConfig parsed = RecruitConfig.Parse(ExtractInner(json));

			Assert.Equal(RecruitMode.All, parsed.Mode);
			Assert.Equal("Care to join me?", parsed.Properties.DialogText);
			Assert.Equal(50, parsed.Properties.GoldCost);
			Assert.Equal(2, parsed.Properties.GemCost);
			Assert.Equal("after_tutorial", parsed.Properties.UnlockAchievement);
			Assert.Equal("Knight", parsed.Properties.RequiresHeroTag);
			Assert.Equal(1.5f, parsed.Properties.Weight);
		}

		[Fact]
		public void TalkAndRecruitLabels_RoundTrip_WhenSet()
		{
			RecruitConfig config = new RecruitConfig
			{
				Mode = RecruitMode.All,
				Properties = new RecruitPropertySet
				{
					TalkLabel = "Talk to the orc cleaver.",
					RecruitLabel = "Recruit him."
				}
			};

			RecruitConfig parsed = RecruitConfig.Parse(ExtractInner(config.ToJson()));

			Assert.Equal("Talk to the orc cleaver.", parsed.Properties.TalkLabel);
			Assert.Equal("Recruit him.", parsed.Properties.RecruitLabel);
		}

		[Fact]
		public void RecruitCheckTag_RoundTrips_WhenSet()
		{
			RecruitConfig config = new RecruitConfig
			{
				Mode = RecruitMode.All,
				RecruitCheckTag = "OrcCleaver",
				Properties = new RecruitPropertySet()
			};

			RecruitConfig parsed = RecruitConfig.Parse(ExtractInner(config.ToJson()));

			Assert.Equal("OrcCleaver", parsed.RecruitCheckTag);
		}

		[Fact]
		public void RecruitCheckTag_Unset_RoundTripsAsEmpty()
		{
			RecruitConfig parsed = RecruitConfig.Parse(ExtractInner(new RecruitConfig { Mode = RecruitMode.All, Properties = new RecruitPropertySet() }.ToJson()));

			Assert.Equal(string.Empty, parsed.RecruitCheckTag);
		}

		[Fact]
		public void ArchetypeId_RoundTrips_WhenSet()
		{
			RecruitConfig config = new RecruitConfig
			{
				Mode = RecruitMode.All,
				ArchetypeId = "MinionOrcCleaver",
				Properties = new RecruitPropertySet()
			};

			RecruitConfig parsed = RecruitConfig.Parse(ExtractInner(config.ToJson()));

			Assert.Equal("MinionOrcCleaver", parsed.ArchetypeId);
		}

		[Fact]
		public void ArchetypeId_Unset_RoundTripsAsEmpty()
		{
			RecruitConfig parsed = RecruitConfig.Parse(ExtractInner(new RecruitConfig { Mode = RecruitMode.All, Properties = new RecruitPropertySet() }.ToJson()));

			Assert.Equal(string.Empty, parsed.ArchetypeId);
		}

		[Fact]
		public void WhitelistMode_RoundTrips_PerTavernProperties()
		{
			RecruitConfig config = new RecruitConfig { Mode = RecruitMode.Whitelist };
			config.Taverns.Add(new RecruitTavernEntry
			{
				TavernId = "TavernNew",
				Properties = new RecruitPropertySet { DialogText = "Forest greeting", GoldCost = 50 }
			});
			config.Taverns.Add(new RecruitTavernEntry
			{
				TavernId = "SilveroakTavern",
				Properties = new RecruitPropertySet { DialogText = "Silveroak greeting", GoldCost = 100 }
			});

			RecruitConfig parsed = RecruitConfig.Parse(ExtractInner(config.ToJson()));

			Assert.Equal(RecruitMode.Whitelist, parsed.Mode);
			Assert.Equal(2, parsed.Taverns.Count);
			Assert.Equal("TavernNew", parsed.Taverns[0].TavernId);
			Assert.Equal("Forest greeting", parsed.Taverns[0].Properties.DialogText);
			Assert.Equal(50, parsed.Taverns[0].Properties.GoldCost);
			Assert.Equal("SilveroakTavern", parsed.Taverns[1].TavernId);
			Assert.Equal(100, parsed.Taverns[1].Properties.GoldCost);
		}

		[Fact]
		public void BlacklistMode_RoundTrips_ExcludedTavernIds()
		{
			RecruitConfig config = new RecruitConfig
			{
				Mode = RecruitMode.Blacklist,
				Properties = new RecruitPropertySet { GoldCost = 25 }
			};
			config.ExcludedTavernIds.Add("WastelandTavern");
			config.ExcludedTavernIds.Add("SecondWind");

			RecruitConfig parsed = RecruitConfig.Parse(ExtractInner(config.ToJson()));

			Assert.Equal(RecruitMode.Blacklist, parsed.Mode);
			Assert.Equal(25, parsed.Properties.GoldCost);
			Assert.Equal(new[] { "WastelandTavern", "SecondWind" }, parsed.ExcludedTavernIds);
		}

		[Fact]
		public void Parse_UnknownMode_FallsBackToAll()
		{
			RecruitConfig config = RecruitConfig.Parse("\"mode\": \"something-else\"");

			Assert.Equal(RecruitMode.All, config.Mode);
		}

		/// <summary>Strips the outer <c>"recruit": { ... }</c> wrapper ToJson() writes, leaving the inner body Parse() expects.</summary>
		private static string ExtractInner(string json)
		{
			int start = json.IndexOf('{');
			int end = json.LastIndexOf('}');
			return json.Substring(start + 1, end - start - 1);
		}
	}
}
