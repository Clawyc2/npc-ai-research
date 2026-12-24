using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Verse;

public static class ModContentLoader<T> where T : class
{
	private static string[] AcceptableExtensionsAudio = new string[7] { ".wav", ".mp3", ".ogg", ".xm", ".it", ".mod", ".s3m" };

	private static string[] AcceptableExtensionsTexture = new string[2] { ".png", ".jpg" };

	private static string[] AcceptableExtensionsString = new string[1] { ".txt" };

	private static bool IsAcceptableExtension(string extension)
	{
		string[] array;
		if (typeof(T) == typeof(AudioClip))
		{
			array = AcceptableExtensionsAudio;
		}
		else if (typeof(T) == typeof(Texture2D))
		{
			array = AcceptableExtensionsTexture;
		}
		else
		{
			if (typeof(T) != typeof(string))
			{
				Log.Error("Unknown content type " + typeof(T));
				return false;
			}
			array = AcceptableExtensionsString;
		}
		string[] array2 = array;
		foreach (string text in array2)
		{
			if (extension.ToLower() == text)
			{
				return true;
			}
		}
		return false;
	}

	public static IEnumerable<LoadedContentItem<T>> LoadAllForMod(Mod mod)
	{
		string contentDirPath = Path.Combine(mod.RootFolder, GenFilePaths.ContentPath<T>());
		DirectoryInfo contentDir = new DirectoryInfo(contentDirPath);
		if (!contentDir.Exists)
		{
			yield break;
		}
		DeepProfiler.Start(string.Concat("Loading assets of type ", typeof(T), " for mod ", mod));
		FileInfo[] files = contentDir.GetFiles("*.*", SearchOption.AllDirectories);
		foreach (FileInfo file in files)
		{
			if (IsAcceptableExtension(file.Extension))
			{
				LoadedContentItem<T> loadedItem = LoadItem(file.FullName, contentDirPath);
				if (loadedItem != null)
				{
					yield return loadedItem;
				}
			}
		}
		DeepProfiler.End();
	}

	public static LoadedContentItem<T> LoadItem(string absFilePath, string contentDirPath = null)
	{
		string text = absFilePath;
		if (contentDirPath != null)
		{
			text = text.Substring(contentDirPath.ToString().Length);
		}
		text = text.Substring(0, text.Length - Path.GetExtension(text).Length);
		text = text.Replace('\\', '/');
		try
		{
			if (typeof(T) == typeof(string))
			{
				string filePath = GenFilePaths.SafeFilePath(absFilePath);
				string text2 = GenFile.TextFromRawFile(filePath);
				T contentItem = (T)(object)text2;
				return new LoadedContentItem<T>(text, contentItem);
			}
			if (Prefs.LogDeepProfileData)
			{
				DeepProfiler.Start();
			}
			string url = GenFilePaths.SafeURIFromPath(absFilePath);
			WWW wWW = new WWW(url);
			uint num = 0u;
			while (!wWW.isDone)
			{
				num++;
			}
			if (Prefs.LogDeepProfileData)
			{
				DeepProfiler.End("Loading file (spins=" + num + ") " + absFilePath);
			}
			if (wWW.error != null)
			{
				Log.Error(wWW.error);
				return null;
			}
			T contentItem2 = (T)null;
			if (typeof(T) == typeof(AudioClip))
			{
				contentItem2 = (T)(object)wWW.audioClip;
			}
			if (typeof(T) == typeof(Texture2D))
			{
				contentItem2 = (T)(object)wWW.texture;
			}
			return new LoadedContentItem<T>(text, contentItem2);
		}
		catch (Exception ex)
		{
			Log.Error(string.Concat("Exception loading ", typeof(T), " from file.\nFile:", absFilePath, "\nException: ", ex.ToString(), "\ncontentDirPath: ", contentDirPath, "\n*\n*"));
		}
		return null;
	}
}
