using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public static class ContentFinder<T> where T : class
{
	public static T Get(string itemPath, bool reportFailure = true)
	{
		T val = (T)null;
		foreach (Mod loadedMod in LoadedModManager.LoadedMods)
		{
			val = loadedMod.GetContentHolder<T>().Get(itemPath);
			if (val != null)
			{
				return val;
			}
		}
		if (typeof(T) == typeof(Texture2D))
		{
			val = (T)(object)Resources.Load<Texture2D>(GenFilePaths.ContentPath<Texture2D>() + itemPath);
		}
		if (typeof(T) == typeof(AudioClip))
		{
			val = (T)(object)Resources.Load<AudioClip>(GenFilePaths.ContentPath<AudioClip>() + itemPath);
		}
		if (val != null)
		{
			return val;
		}
		if (reportFailure)
		{
			Log.Error(string.Concat("Could not load ", typeof(T), " at ", itemPath, " in any active mod or in base resources."));
		}
		return (T)null;
	}

	public static IEnumerable<T> GetAllInFolder(string folderPath)
	{
		foreach (Mod mod in LoadedModManager.LoadedMods)
		{
			foreach (T item in mod.GetContentHolder<T>().GetAllUnderPath(folderPath))
			{
				yield return item;
			}
		}
		T[] items = null;
		if (typeof(T) == typeof(Texture2D))
		{
			items = (T[])(object)Resources.LoadAll<Texture2D>(GenFilePaths.ContentPath<Texture2D>() + folderPath);
		}
		if (typeof(T) == typeof(AudioClip))
		{
			items = (T[])(object)Resources.LoadAll<AudioClip>(GenFilePaths.ContentPath<AudioClip>() + folderPath);
		}
		if (items != null)
		{
			T[] array = items;
			for (int i = 0; i < array.Length; i++)
			{
				yield return array[i];
			}
		}
	}
}
