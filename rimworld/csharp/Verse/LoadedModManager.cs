using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Verse;

public static class LoadedModManager
{
	private static List<Mod> loadedMods = new List<Mod>();

	public static IEnumerable<Mod> LoadedMods => loadedMods;

	public static void LoadAllActiveMods()
	{
		foreach (string item in ModsConfig.ActiveModNames.ToList())
		{
			DeepProfiler.Start("Loading " + item);
			string path = Path.Combine(GenFilePaths.ModsFolderPath, item);
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			if (!directoryInfo.Exists)
			{
				ModsConfig.SetActive(item, active: false);
				Log.Warning("Failed to find active mod " + item + " at " + directoryInfo);
				DeepProfiler.End();
			}
			else
			{
				Mod mod = new Mod(item);
				loadedMods.Add(mod);
				mod.ReloadAllContent();
				DeepProfiler.End();
			}
		}
	}

	public static void ClearDestroy()
	{
		foreach (Mod loadedMod in loadedMods)
		{
			loadedMod.ClearDestroy();
		}
		loadedMods.Clear();
	}
}
