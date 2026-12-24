using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Verse;

public static class DefDatabase<T> where T : Def, new()
{
	private static List<T> defsList = new List<T>();

	private static Dictionary<string, T> defsByName = new Dictionary<string, T>();

	public static IEnumerable<T> AllDefs => defsList;

	public static List<T> AllDefsListForReading => defsList;

	public static void AddAllInMods()
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (Mod item in LoadedModManager.LoadedMods.OrderBy((Mod m) => m.OverwritePriority))
		{
			hashSet.Clear();
			foreach (T allDef in item.DefSetOf<T>().AllDefs)
			{
				if (hashSet.Contains(allDef.defName))
				{
					Debug.LogError(string.Concat("Mod ", item, " has multiple ", typeof(T), "s named ", allDef.defName, ". Skipping."));
					continue;
				}
				if (allDef.defName == "UnnamedDef")
				{
					string text = "Unnamed" + typeof(T).Name + Rand.Range(1, 100000) + "A";
					Debug.LogError(typeof(T).Name + " in " + item.name + " with label " + allDef.label + " lacks a defName. Giving name " + text);
					allDef.defName = text;
				}
				if (defsByName.TryGetValue(allDef.defName, out var value))
				{
					Remove(value);
				}
				Add(allDef);
			}
		}
	}

	public static void Add(IEnumerable<T> defs)
	{
		foreach (T def in defs)
		{
			Add(def);
		}
	}

	public static void Add(T def)
	{
		while (defsByName.ContainsKey(def.defName))
		{
			Log.Error(string.Concat("Adding duplicate ", typeof(T), " name: ", def.defName));
			def.defName += Mathf.RoundToInt(Rand.Value * 1000f);
		}
		defsList.Add(def);
		defsByName.Add(def.defName, def);
	}

	private static void Remove(T def)
	{
		defsByName.Remove(def.defName);
		defsList.Remove(def);
	}

	public static void Clear()
	{
		defsList.Clear();
		defsByName.Clear();
	}

	public static void FinalizeLoad()
	{
		DefDatabaseHelper.FinalizeDefs(AllDefs);
	}

	public static T GetNamed(string defName)
	{
		if (defsByName.TryGetValue(defName, out var value))
		{
			return value;
		}
		Log.Error(string.Concat("Failed to find ", typeof(T), " named ", defName, ". There are ", defsList.Count, " defs loaded."));
		return (T)null;
	}

	public static T GetNamedSilentFail(string defName)
	{
		if (defsByName.TryGetValue(defName, out var value))
		{
			return value;
		}
		return (T)null;
	}

	public static T GetByShortHash(ushort shortHash)
	{
		for (int i = 0; i < defsList.Count; i++)
		{
			if (defsList[i].shortHash == shortHash)
			{
				return defsList[i];
			}
		}
		return (T)null;
	}

	public static T GetRandom()
	{
		return defsList.RandomListElement();
	}
}
