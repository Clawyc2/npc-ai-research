using System.Collections.Generic;
using System.IO;
using RimWorld;

namespace Verse;

public static class ModsConfig
{
	private class ModsConfigData
	{
		public int buildNumber = -1;

		public List<string> activeMods = new List<string>();
	}

	private static ModsConfigData data;

	public static IEnumerable<string> ActiveModNames
	{
		get
		{
			foreach (string activeMod in data.activeMods)
			{
				yield return activeMod;
			}
		}
	}

	static ModsConfig()
	{
		bool flag = File.Exists(GenFilePaths.ConfigFilePath);
		bool flag2 = false;
		data = XmlLoader.ItemFromXmlFile<ModsConfigData>(GenFilePaths.ConfigFilePath);
		if (data.buildNumber < VersionControl.Build)
		{
			Log.Message("Mods config data is from build " + data.buildNumber + " while we are at build " + VersionControl.Build + ". Resetting.");
			data = new ModsConfigData();
			flag2 = true;
		}
		data.buildNumber = VersionControl.Build;
		if (!flag || flag2)
		{
			data.activeMods.Add(Mod.CoreModFolderName);
			Save();
		}
	}

	public static bool IsActive(string modFolderName)
	{
		return data.activeMods.Contains(modFolderName);
	}

	public static void SetActive(string modFolderName, bool active)
	{
		if (active)
		{
			if (!data.activeMods.Contains(modFolderName))
			{
				data.activeMods.Add(modFolderName);
			}
		}
		else if (data.activeMods.Contains(modFolderName))
		{
			data.activeMods.Remove(modFolderName);
		}
	}

	public static void Save()
	{
		XmlSaver.SaveDataObject(data, GenFilePaths.ConfigFilePath);
	}
}
