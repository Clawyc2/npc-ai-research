using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public class ModContentHolder<T> where T : class
{
	private Mod mod;

	public Dictionary<string, T> contentList = new Dictionary<string, T>();

	public ModContentHolder(Mod mod)
	{
		this.mod = mod;
	}

	public void ClearDestroy()
	{
		if (typeof(Object).IsAssignableFrom(typeof(T)))
		{
			foreach (T value in contentList.Values)
			{
				Object.Destroy((Object)(object)value);
			}
		}
		contentList.Clear();
	}

	public void ReloadAll()
	{
		foreach (LoadedContentItem<T> item in ModContentLoader<T>.LoadAllForMod(mod))
		{
			if (contentList.ContainsKey(item.internalPath))
			{
				Log.Warning(string.Concat("Tried to load duplicate ", typeof(T), " with path: ", item.internalPath));
			}
			else
			{
				contentList.Add(item.internalPath, item.contentItem);
			}
		}
	}

	public T Get(string path)
	{
		if (contentList.TryGetValue(path, out var value))
		{
			return value;
		}
		return (T)null;
	}

	public IEnumerable<T> GetAllUnderPath(string pathRoot)
	{
		foreach (KeyValuePair<string, T> kvp in contentList)
		{
			if (kvp.Key.StartsWith(pathRoot))
			{
				yield return kvp.Value;
			}
		}
	}
}
