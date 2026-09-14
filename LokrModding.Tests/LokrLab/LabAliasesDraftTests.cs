using System.Collections.Generic;
using System.IO;
using LokrCharacterLoader;
using LokrLab;
using Xunit;

namespace LokrModding.Tests.Lab
{
	public sealed class LabAliasesDraftTests
	{
		[Fact]
		[Trait("Issue", "lab-aliases-inspector-writes-through-immediately")]
		public void Remember_DoesNotWriteDiskUntilFlush()
		{
			string folder = Path.Combine(Path.GetTempPath(), "lokr-alias-draft-" + Path.GetRandomFileName());
			try
			{
				Directory.CreateDirectory(folder);
				Dictionary<string, string> onDisk = new Dictionary<string, string>
				{
					{ "hero", "hero_abc123" }
				};
				LabAliases.Save(folder, onDisk);

				Dictionary<string, string> working = LabAliasesDraft.GetWorkingMap(folder);
				working["hero"] = "hero_edited";
				working["newalias"] = "new_id";
				LabAliasesDraft.Remember(folder, working);

				Assert.True(LabAliasesDraft.HasPending(folder));
				Dictionary<string, string> stillDisk = LabAliases.Load(folder);
				Assert.Equal("hero_abc123", stillDisk["hero"]);
				Assert.False(stillDisk.ContainsKey("newalias"));

				Dictionary<string, string> pending = LabAliasesDraft.GetWorkingMap(folder);
				Assert.Equal("hero_edited", pending["hero"]);
				Assert.Equal("new_id", pending["newalias"]);

				LabAliasesDraft.FlushAll();
				Assert.False(LabAliasesDraft.HasPending(folder));
				Dictionary<string, string> saved = LabAliases.Load(folder);
				Assert.Equal("hero_edited", saved["hero"]);
				Assert.Equal("new_id", saved["newalias"]);
			}
			finally
			{
				LabAliasesDraft.DiscardAll();
				if (Directory.Exists(folder))
				{
					Directory.Delete(folder, true);
				}
			}
		}

		[Fact]
		[Trait("Issue", "lab-aliases-inspector-writes-through-immediately")]
		public void DiscardAll_RestoresDiskMap()
		{
			string folder = Path.Combine(Path.GetTempPath(), "lokr-alias-draft-" + Path.GetRandomFileName());
			try
			{
				Directory.CreateDirectory(folder);
				Dictionary<string, string> onDisk = new Dictionary<string, string>
				{
					{ "hero", "hero_abc123" }
				};
				LabAliases.Save(folder, onDisk);

				Dictionary<string, string> working = LabAliasesDraft.GetWorkingMap(folder);
				working["hero"] = "hero_edited";
				LabAliasesDraft.Remember(folder, working);
				LabAliasesDraft.DiscardAll();

				Assert.False(LabAliasesDraft.HasPending(folder));
				Dictionary<string, string> after = LabAliasesDraft.GetWorkingMap(folder);
				Assert.Equal("hero_abc123", after["hero"]);
				Assert.Equal("hero_abc123", LabAliases.Load(folder)["hero"]);
			}
			finally
			{
				LabAliasesDraft.DiscardAll();
				if (Directory.Exists(folder))
				{
					Directory.Delete(folder, true);
				}
			}
		}

		[Fact]
		public void GetWorkingMap_EmptyFolder_ReturnsEmpty()
		{
			Dictionary<string, string> map = LabAliasesDraft.GetWorkingMap(null);
			Assert.Empty(map);
			Assert.False(LabAliasesDraft.HasPending(null));
		}
	}
}
