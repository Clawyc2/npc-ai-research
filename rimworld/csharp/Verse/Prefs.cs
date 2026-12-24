using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using RimWorld;
using UnityEngine;

namespace Verse;

public static class Prefs
{
	private static PrefsData data;

	public static float VolumeGame
	{
		get
		{
			return data.volumeGame;
		}
		set
		{
			data.volumeGame = value;
			Apply();
		}
	}

	public static float VolumeMusic
	{
		get
		{
			return data.volumeMusic;
		}
		set
		{
			data.volumeMusic = value;
			Apply();
		}
	}

	public static bool AdaptiveTrainingEnabled
	{
		get
		{
			return data.adaptiveTrainingEnabled;
		}
		set
		{
			data.adaptiveTrainingEnabled = value;
			Apply();
		}
	}

	public static bool EdgeScreenScroll
	{
		get
		{
			return data.edgeScreenScroll;
		}
		set
		{
			data.edgeScreenScroll = value;
			Apply();
		}
	}

	public static bool RunInBackground
	{
		get
		{
			return data.runInBackground;
		}
		set
		{
			data.runInBackground = value;
			Apply();
		}
	}

	public static bool CustomCursorEnabled
	{
		get
		{
			return data.customCursorEnabled;
		}
		set
		{
			data.customCursorEnabled = value;
			Apply();
		}
	}

	public static int GraphicsQualityIndex
	{
		get
		{
			return data.graphicsQualityIndex;
		}
		set
		{
			data.graphicsQualityIndex = value;
			Apply();
		}
	}

	public static bool DevMode
	{
		get
		{
			if (data == null)
			{
				return true;
			}
			return data.devMode;
		}
		set
		{
			data.devMode = value;
			if (!data.devMode)
			{
				data.logDeepProfileData = false;
			}
			Apply();
		}
	}

	public static List<string> PreferredNames
	{
		get
		{
			return data.preferredNames;
		}
		set
		{
			data.preferredNames = value;
			Apply();
		}
	}

	public static string LangFolderName
	{
		get
		{
			return data.langFolderName;
		}
		set
		{
			data.langFolderName = value;
			Apply();
		}
	}

	public static bool LogDeepProfileData
	{
		get
		{
			return data.logDeepProfileData;
		}
		set
		{
			data.logDeepProfileData = value;
			Apply();
		}
	}

	public static string UserName
	{
		get
		{
			return data.userName;
		}
		set
		{
			data.userName = value;
			Apply();
		}
	}

	public static HistoryUploadPref HistoryUpload
	{
		get
		{
			return data.historyUpload;
		}
		set
		{
			data.historyUpload = value;
			Apply();
		}
	}

	public static string RandomPreferredName
	{
		get
		{
			if (PreferredNames.Where((string name) => !name.NullOrEmpty()).TryRandomElement(out var foundItem))
			{
				return foundItem;
			}
			return null;
		}
	}

	public static void Init()
	{
		bool flag = !new FileInfo(GenFilePaths.PrefsFilePath).Exists;
		data = XmlLoader.ItemFromXmlFile<PrefsData>(GenFilePaths.PrefsFilePath);
		if (flag)
		{
			data.langFolderName = LanguageDatabase.LangNameFromSystemLanguage(Application.systemLanguage);
		}
	}

	public static void Save()
	{
		try
		{
			XDocument xDocument = new XDocument();
			XElement content = XmlSaver.XElementFromObject(data, typeof(PrefsData));
			xDocument.Add(content);
			xDocument.Save(GenFilePaths.PrefsFilePath);
		}
		catch (Exception ex)
		{
			Log.Error("Exception saving prefs: " + ex);
		}
	}

	public static void Apply()
	{
		data.Apply();
	}
}
