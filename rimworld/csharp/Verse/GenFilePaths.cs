using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Verse;

public static class GenFilePaths
{
	public const string SoundsFolder = "Sounds/";

	public const string TexturesFolder = "Textures/";

	public const string StringsFolder = "Strings/";

	public const string BackstoriesPath = "Backstories";

	public const string SavedMapExtension = ".rwm";

	public const string WorldExtension = ".rww";

	public const string ExternalHistoryFileExtension = ".rwh";

	private static string saveDataPath = null;

	private static string modsFolderPath = null;

	private static Dictionary<Type, string> DefsPaths = new Dictionary<Type, string>();

	private static readonly string[] FilePathRaw = new string[73]
	{
		"Ž", "ž", "Ÿ", "¡", "¢", "£", "¤", "¥", "¦", "§",
		"\u00a8", "©", "ª", "À", "Á", "Â", "Ã", "Ä", "Å", "Æ",
		"Ç", "È", "É", "Ê", "Ë", "Ì", "Í", "Î", "Ï", "Ð",
		"Ñ", "Ò", "Ó", "Ô", "Õ", "Ö", "Ù", "Ú", "Û", "Ü",
		"Ý", "Þ", "ß", "à", "á", "â", "ã", "ä", "å", "æ",
		"ç", "è", "é", "ê", "ë", "ì", "í", "î", "ï", "ð",
		"ñ", "ò", "ó", "ô", "õ", "ö", "ù", "ú", "û", "ü",
		"ý", "þ", "ÿ"
	};

	private static readonly string[] FilePathSafe = new string[73]
	{
		"%8E", "%9E", "%9F", "%A1", "%A2", "%A3", "%A4", "%A5", "%A6", "%A7",
		"%A8", "%A9", "%AA", "%C0", "%C1", "%C2", "%C3", "%C4", "%C5", "%C6",
		"%C7", "%C8", "%C9", "%CA", "%CB", "%CC", "%CD", "%CE", "%CF", "%D0",
		"%D1", "%D2", "%D3", "%D4", "%D5", "%D6", "%D9", "%DA", "%DB", "%DC",
		"%DD", "%DE", "%DF", "%E0", "%E1", "%E2", "%E3", "%E4", "%E5", "%E6",
		"%E7", "%E8", "%E9", "%EA", "%EB", "%EC", "%ED", "%EE", "%EF", "%F0",
		"%F1", "%F2", "%F3", "%F4", "%F5", "%F6", "%F9", "%FA", "%FB", "%FC",
		"%FD", "%FE", "%FF"
	};

	public static string ModsFolderPath
	{
		get
		{
			if (modsFolderPath == null)
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(Application.dataPath);
				DirectoryInfo parent = directoryInfo.Parent;
				parent = ((!Application.isEditor) ? directoryInfo.Parent : directoryInfo);
				modsFolderPath = Path.Combine(parent.ToString(), "Mods");
				if (Debug.isDebugBuild)
				{
					DirectoryInfo directoryInfo2 = new DirectoryInfo(modsFolderPath);
					if (!directoryInfo2.Exists)
					{
						modsFolderPath = Path.Combine(directoryInfo.Parent.Parent.ToString(), "RimWorld/Assets/Mods");
					}
				}
				DirectoryInfo directoryInfo3 = new DirectoryInfo(modsFolderPath);
				if (!directoryInfo3.Exists)
				{
					directoryInfo3.Create();
				}
			}
			return modsFolderPath;
		}
	}

	public static string SaveDataFolderPath
	{
		get
		{
			if (saveDataPath == null)
			{
				DirectoryInfo directoryInfo = new DirectoryInfo(Application.dataPath);
				if (Application.isEditor)
				{
					saveDataPath = Path.Combine(directoryInfo.Parent.ToString(), "SaveData");
				}
				else
				{
					saveDataPath = Application.persistentDataPath;
				}
				DirectoryInfo directoryInfo2 = new DirectoryInfo(saveDataPath);
				if (!directoryInfo2.Exists)
				{
					directoryInfo2.Create();
				}
			}
			return saveDataPath;
		}
	}

	public static string ConfigFolderPath => FolderUnderSaveData("Config");

	public static string SavedMapsFolderPath => FolderUnderSaveData("Saves");

	public static string WorldsFolderPath => FolderUnderSaveData("Worlds");

	public static string ExternalHistoryFolderPath => FolderUnderSaveData("External");

	public static string ScreenshotFolderPath => FolderUnderSaveData("Screenshots");

	public static string ConfigFilePath => Path.Combine(ConfigFolderPath, "ModsConfig.xml");

	public static string KnowledgeFilePath => Path.Combine(ConfigFolderPath, "Knowledge.xml");

	public static string PrefsFilePath => Path.Combine(ConfigFolderPath, "Prefs.xml");

	private static string FolderUnderSaveData(string folderName)
	{
		string text = Path.Combine(SaveDataFolderPath, folderName);
		DirectoryInfo directoryInfo = new DirectoryInfo(text);
		if (!directoryInfo.Exists)
		{
			directoryInfo.Create();
		}
		return text;
	}

	public static string FilePathForSavedMap(string mapName)
	{
		return Path.Combine(SavedMapsFolderPath, mapName + ".rwm");
	}

	public static string FilePathForWorld(string worldName)
	{
		return Path.Combine(WorldsFolderPath, worldName + ".rww");
	}

	public static string DefsPath<T>() where T : Def
	{
		if (!DefsPaths.TryGetValue(typeof(T), out var value))
		{
			value = "Defs/" + typeof(T).Name + "s/";
			DefsPaths.Add(typeof(T), value);
		}
		return value;
	}

	public static string ContentPath<T>()
	{
		if (typeof(T) == typeof(AudioClip))
		{
			return "Sounds/";
		}
		if (typeof(T) == typeof(Texture2D))
		{
			return "Textures/";
		}
		if (typeof(T) == typeof(string))
		{
			return "Strings/";
		}
		throw new ArgumentException();
	}

	public static string SafeFilePath(string rawPath)
	{
		string text = rawPath;
		for (int i = 0; i < FilePathRaw.Length; i++)
		{
			text = text.Replace(FilePathRaw[i], FilePathSafe[i]);
		}
		return text;
	}

	public static string SafeURIFromPath(string rawPath)
	{
		string uriString = SafeFilePath(rawPath);
		Uri uri = new Uri(uriString);
		return "file:///" + uri.AbsolutePath;
	}
}
