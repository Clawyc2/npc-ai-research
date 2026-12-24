using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Verse;

public class LoadedLanguage
{
	public string folderName;

	private string friendlyNameLoaded;

	private bool dataIsLoaded;

	public Texture2D icon = BaseContent.BadTex;

	public Dictionary<string, string> keyedReplacements = new Dictionary<string, string>();

	public List<DefInjectionPackage> defInjections = new List<DefInjectionPackage>();

	public string FriendlyName
	{
		get
		{
			if (!friendlyNameLoaded.NullOrEmpty())
			{
				return friendlyNameLoaded;
			}
			return folderName;
		}
	}

	private IEnumerable<string> FolderPaths
	{
		get
		{
			foreach (Mod mod in LoadedModManager.LoadedMods)
			{
				string langDirPath = Path.Combine(mod.RootFolder, "Languages");
				string myDirPath = Path.Combine(langDirPath, folderName);
				DirectoryInfo myDir = new DirectoryInfo(myDirPath);
				if (myDir.Exists)
				{
					yield return myDirPath;
				}
			}
		}
	}

	public LoadedLanguage(string folderPath)
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(folderPath);
		folderName = directoryInfo.Name;
	}

	public void TryLoadMetadataFrom(string folderPath)
	{
		if (friendlyNameLoaded.NullOrEmpty())
		{
			FileInfo fileInfo = new FileInfo(Path.Combine(folderPath.ToString(), "FriendlyName.txt"));
			if (fileInfo.Exists)
			{
				friendlyNameLoaded = GenFile.TextFromRawFile(fileInfo.ToString());
			}
			else
			{
				friendlyNameLoaded = folderName;
			}
		}
	}

	public void LoadData()
	{
		if (dataIsLoaded)
		{
			return;
		}
		dataIsLoaded = true;
		DeepProfiler.Start("Loading language data: " + folderName);
		foreach (string folderPath in FolderPaths)
		{
			if (icon == BaseContent.BadTex)
			{
				FileInfo fileInfo = new FileInfo(Path.Combine(folderPath.ToString(), "LangIcon.png"));
				if (fileInfo.Exists)
				{
					icon = ModContentLoader<Texture2D>.LoadItem(fileInfo.FullName).contentItem;
				}
			}
			DirectoryInfo directoryInfo = new DirectoryInfo(Path.Combine(folderPath.ToString(), "CodeLinked"));
			if (directoryInfo.Exists)
			{
				Log.Error("Translations aren't called CodeLinked any more. Please rename to Keyed: " + directoryInfo);
			}
			else
			{
				directoryInfo = new DirectoryInfo(Path.Combine(folderPath.ToString(), "Keyed"));
			}
			if (directoryInfo.Exists)
			{
				FileInfo[] files = directoryInfo.GetFiles("*.xml", SearchOption.AllDirectories);
				foreach (FileInfo file in files)
				{
					LoadFromFile_Keyed(file);
				}
			}
			DirectoryInfo directoryInfo2 = new DirectoryInfo(Path.Combine(folderPath.ToString(), "DefLinked"));
			if (directoryInfo2.Exists)
			{
				Log.Error("Translations aren't called DefLinked any more. Please rename to DefInjected: " + directoryInfo2);
			}
			else
			{
				directoryInfo2 = new DirectoryInfo(Path.Combine(folderPath.ToString(), "DefInjected"));
			}
			if (!directoryInfo2.Exists)
			{
				continue;
			}
			DirectoryInfo[] directories = directoryInfo2.GetDirectories("*", SearchOption.TopDirectoryOnly);
			foreach (DirectoryInfo directoryInfo3 in directories)
			{
				string name = directoryInfo3.Name;
				Type typeInAnyAssembly = GenTypes.GetTypeInAnyAssembly(name);
				if (typeInAnyAssembly == null && name.Length > 3)
				{
					typeInAnyAssembly = GenTypes.GetTypeInAnyAssembly(name.Substring(0, name.Length - 1));
				}
				if (typeInAnyAssembly == null)
				{
					Log.Error("Error loading language from " + folderPath + ": dir " + directoryInfo3.Name + " doesn't correspond to any def type. Skipping...");
				}
				else
				{
					FileInfo[] files2 = directoryInfo3.GetFiles("*.xml", SearchOption.AllDirectories);
					foreach (FileInfo file2 in files2)
					{
						LoadFromFile_DefInject(file2, typeInAnyAssembly);
					}
				}
			}
		}
		DeepProfiler.End();
	}

	private void LoadFromFile_Keyed(FileInfo file)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		try
		{
			foreach (KeyValuePair<string, string> item in XmlLoaderSimple.ValuesFromXmlFile(file))
			{
				if (keyedReplacements.ContainsKey(item.Key) || dictionary.ContainsKey(item.Key))
				{
					Log.Error("Duplicate code-linked translation key: " + item.Key + " in language " + folderName);
				}
				else
				{
					dictionary.Add(item.Key, item.Value);
				}
			}
		}
		catch (Exception ex)
		{
			Log.Error(string.Concat("Exception loading from translation file ", file, ": ", ex));
			dictionary.Clear();
		}
		foreach (KeyValuePair<string, string> item2 in dictionary)
		{
			keyedReplacements.Add(item2.Key, item2.Value);
		}
	}

	public void LoadFromFile_DefInject(FileInfo file, Type defType)
	{
		DefInjectionPackage defInjectionPackage = defInjections.Where((DefInjectionPackage di) => di.defType == defType).FirstOrDefault();
		if (defInjectionPackage == null)
		{
			defInjectionPackage = new DefInjectionPackage(defType);
			defInjections.Add(defInjectionPackage);
		}
		defInjectionPackage.AddDataFromFile(file);
	}

	public bool TryGetTextFromKey(string key, out string translated)
	{
		if (!dataIsLoaded)
		{
			LoadData();
		}
		if (!keyedReplacements.TryGetValue(key, out translated))
		{
			translated = key;
			return false;
		}
		return true;
	}

	public void InjectIntoDefs()
	{
		if (!dataIsLoaded)
		{
			LoadData();
		}
		foreach (DefInjectionPackage defInjection in defInjections)
		{
			defInjection.InjectIntoDefs();
		}
	}
}
