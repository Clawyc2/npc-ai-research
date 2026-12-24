using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Verse;

public static class LanguageDatabase
{
	private static List<LoadedLanguage> languages = new List<LoadedLanguage>();

	public static LoadedLanguage activeLanguage;

	public static LoadedLanguage defaultLanguage;

	public static readonly string DefaultLangFolderName = "English";

	public static IEnumerable<LoadedLanguage> AllLoadedLanguages => languages;

	public static void SelectLanguage(LoadedLanguage lang)
	{
		PlayDataLoader.ClearAllPlayData();
		Prefs.LangFolderName = lang.folderName;
		PlayDataLoader.LoadAllPlayData();
	}

	public static void Clear()
	{
		languages.Clear();
		activeLanguage = null;
	}

	public static void LoadMetadataFromActiveMods()
	{
		foreach (Mod loadedMod in LoadedModManager.LoadedMods)
		{
			string path = Path.Combine(loadedMod.RootFolder, "Languages");
			DirectoryInfo directoryInfo = new DirectoryInfo(path);
			if (directoryInfo.Exists)
			{
				DirectoryInfo[] directories = directoryInfo.GetDirectories("*", SearchOption.TopDirectoryOnly);
				foreach (DirectoryInfo langDir in directories)
				{
					LoadLanguageMetadataFrom(langDir);
				}
			}
		}
		defaultLanguage = languages.FirstOrDefault((LoadedLanguage la) => la.folderName == DefaultLangFolderName);
		activeLanguage = languages.FirstOrDefault((LoadedLanguage la) => la.folderName == Prefs.LangFolderName);
		if (activeLanguage == null)
		{
			Prefs.LangFolderName = DefaultLangFolderName;
			activeLanguage = languages.FirstOrDefault((LoadedLanguage la) => la.folderName == Prefs.LangFolderName);
		}
		if (activeLanguage == null || activeLanguage == null)
		{
			Log.Error("No default language found!");
			defaultLanguage = languages[0];
			activeLanguage = languages[0];
		}
	}

	private static LoadedLanguage LoadLanguageMetadataFrom(DirectoryInfo langDir)
	{
		LoadedLanguage loadedLanguage = languages.FirstOrDefault((LoadedLanguage lib) => lib.folderName == langDir.Name);
		if (loadedLanguage == null)
		{
			loadedLanguage = new LoadedLanguage(langDir.ToString());
			languages.Add(loadedLanguage);
		}
		loadedLanguage?.TryLoadMetadataFrom(langDir.ToString());
		return loadedLanguage;
	}

	public static string LangNameFromSystemLanguage(SystemLanguage sysLang)
	{
		return sysLang switch
		{
			SystemLanguage.German => "German", 
			SystemLanguage.English => "English", 
			SystemLanguage.Spanish => "Spanish", 
			SystemLanguage.French => "French", 
			SystemLanguage.Dutch => "Dutch", 
			SystemLanguage.Polish => "Polish", 
			SystemLanguage.Portuguese => "Portuguese", 
			SystemLanguage.Russian => "Russain", 
			SystemLanguage.Slovak => "Slovak", 
			SystemLanguage.Chinese => "Chinese", 
			SystemLanguage.Japanese => "Japanese", 
			SystemLanguage.Italian => "Italian", 
			SystemLanguage.Arabic => "Arabic", 
			_ => DefaultLangFolderName, 
		};
	}
}
