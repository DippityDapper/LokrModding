using LokrLab.Adventure;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class AdventureNodeKindRulesTests
	{
		[Fact]
		public void Normalize_BlankOrWhitespace_ReturnsNone()
		{
			Assert.Equal(AdventureNodeKindRules.None, AdventureNodeKindRules.Normalize(null));
			Assert.Equal(AdventureNodeKindRules.None, AdventureNodeKindRules.Normalize(string.Empty));
			Assert.Equal(AdventureNodeKindRules.None, AdventureNodeKindRules.Normalize("   "));
		}

		[Fact]
		public void Normalize_TrimsKnownValue()
		{
			Assert.Equal(AdventureNodeKindRules.Recruit, AdventureNodeKindRules.Normalize("  Recruit  "));
		}

		[Fact]
		public void Options_StartsWithNone_AndContainsEveryKnownValue()
		{
			string[] options = AdventureNodeKindRules.Options(AdventureNodeKindRules.None);

			Assert.Equal(AdventureNodeKindRules.None, options[0]);
			Assert.Contains(AdventureNodeKindRules.Combat, options);
			Assert.Contains(AdventureNodeKindRules.Recruit, options);
			Assert.Contains(AdventureNodeKindRules.Challenge, options);
			Assert.Contains(AdventureNodeKindRules.Store, options);
			Assert.Contains(AdventureNodeKindRules.Enigma, options);
		}

		[Fact]
		public void Options_UnknownCurrentValue_IsAppendedOnce()
		{
			string[] options = AdventureNodeKindRules.Options("SomeFutureKind");

			Assert.Equal(AdventureNodeKindRules.Known.Length + 1, options.Length);
			Assert.Equal("SomeFutureKind", options[options.Length - 1]);
		}

		[Fact]
		public void IndexOf_KnownValue_FindsRealIndex()
		{
			string[] options = AdventureNodeKindRules.Options(AdventureNodeKindRules.None);

			int index = AdventureNodeKindRules.IndexOf(options, AdventureNodeKindRules.Store);

			Assert.Equal(AdventureNodeKindRules.Store, options[index]);
		}

		[Fact]
		public void IndexOf_UnknownValue_FallsBackToZero()
		{
			string[] options = AdventureNodeKindRules.Options(AdventureNodeKindRules.None);

			Assert.Equal(0, AdventureNodeKindRules.IndexOf(options, "NotARealKind"));
		}

		[Fact]
		public void FlagSpriteName_None_ReturnsEmpty()
		{
			Assert.Equal(string.Empty, AdventureNodeKindRules.FlagSpriteName(AdventureNodeKindRules.None));
		}

		[Fact]
		public void FlagSpriteName_KnownValue_MatchesVanillaConvention()
		{
			Assert.Equal("Asst_FlagRecruit", AdventureNodeKindRules.FlagSpriteName(AdventureNodeKindRules.Recruit));
			Assert.Equal("Asst_FlagCombat", AdventureNodeKindRules.FlagSpriteName(AdventureNodeKindRules.Combat));
		}

		[Fact]
		public void Label_None_ReturnsHumanReadableText()
		{
			Assert.Equal("None", AdventureNodeKindRules.Label(AdventureNodeKindRules.None));
			Assert.Equal("Store", AdventureNodeKindRules.Label(AdventureNodeKindRules.Store));
		}
	}
}
