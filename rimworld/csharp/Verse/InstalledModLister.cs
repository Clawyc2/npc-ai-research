using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Verse;

public static class InstalledModLister
{
	private static List<InstalledMod> mods;

	public static IEnumerable<InstalledMod> AllInstalledMods => mods;

	public static IEnumerable<DirectoryInfo> AllActiveModDirs => from mod in mods
		where mod.Active
		select mod.dir;

	static InstalledModLister()
	{
		mods = new List<InstalledMod>();
		RebuildModList();
	}

	private static void RebuildModList()
	{
		mods.Clear();
		DirectoryInfo directoryInfo = new DirectoryInfo(GenFilePaths.ModsFolderPath);
		DirectoryInfo[] directories = directoryInfo.GetDirectories();
		foreach (DirectoryInfo dir in directories)
		{
			InstalledMod item = new InstalledMod(dir);
			mods.Add(item);
		}
		if (mods.Count((InstalledMod m) => m.Active) == 0)
		{
			mods.First((InstalledMod m) => m.FolderName == Mod.CoreModFolderName).Active = true;
		}
	}
}
