using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class BackstoryDatabase
{
	public static Dictionary<string, Backstory> allBackstories = new Dictionary<string, Backstory>();

	public static void Clear()
	{
		allBackstories.Clear();
	}

	public static void ReloadAllBackstories()
	{
		foreach (Backstory item in XmlLoader.LoadXmlDataInResourcesFolder<Backstory>("Backstories/Default"))
		{
			item.PostLoad();
			item.ResolveReferences();
			foreach (string item2 in item.ConfigErrors())
			{
				Log.Error(item2);
			}
			AddBackstory(item);
		}
	}

	public static void AddBackstory(Backstory bs)
	{
		if (allBackstories.ContainsKey(bs.defName))
		{
			Log.Error("Already have backstory named " + bs.defName + "\n\nOld desc=" + allBackstories[bs.defName].baseDesc + "\n\nNew desc=" + bs.baseDesc);
		}
		else
		{
			allBackstories.Add(bs.defName, bs);
		}
	}

	public static Backstory GetNamed(string defName)
	{
		if (defName == null)
		{
			Log.Error("Null backstory defName requested. Giving random...");
			return RandomBackstory(BackstorySlot.Adulthood);
		}
		if (allBackstories.TryGetValue(defName, out var value))
		{
			return value;
		}
		Log.Error("Backstory named " + defName + " not found. Giving random...");
		return RandomBackstory(BackstorySlot.Adulthood);
	}

	public static Backstory RandomBackstory(BackstorySlot slot)
	{
		return allBackstories.Where((KeyValuePair<string, Backstory> bs) => bs.Value.slot == slot).RandomElement().Value;
	}
}
