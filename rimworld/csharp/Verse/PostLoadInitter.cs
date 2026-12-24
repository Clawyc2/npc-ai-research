using System.Collections.Generic;

namespace Verse;

public static class PostLoadInitter
{
	private static HashSet<Saveable> saveablesToPostLoad = new HashSet<Saveable>();

	public static void RegisterForPostLoadInit(Saveable s)
	{
		if (s == null || saveablesToPostLoad.Contains(s))
		{
			Log.Warning("Bad register in RegisterforPostLoadInit: " + s);
		}
		else
		{
			saveablesToPostLoad.Add(s);
		}
	}

	public static void DoAllPostLoadInits()
	{
		Scribe.mode = LoadSaveMode.PostLoadInit;
		foreach (Saveable item in saveablesToPostLoad)
		{
			item.ExposeData();
		}
		saveablesToPostLoad.Clear();
		Scribe.mode = LoadSaveMode.Inactive;
	}
}
