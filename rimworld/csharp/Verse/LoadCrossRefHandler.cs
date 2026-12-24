using System.Collections.Generic;

namespace Verse;

public static class LoadCrossRefHandler
{
	private static List<Saveable> crossReferencingSaveables = new List<Saveable>();

	public static void RegisterLoadedSaveable(Saveable s)
	{
		if (s != null)
		{
			crossReferencingSaveables.Add(s);
		}
	}

	public static void ResolveAllCrossReferences()
	{
		Scribe.mode = LoadSaveMode.ResolvingCrossRefs;
		foreach (Saveable crossReferencingSaveable in crossReferencingSaveables)
		{
			if (crossReferencingSaveable is LoadReferenceable reffable)
			{
				LoadedObjectDirectory.RegisterLoaded(reffable);
			}
		}
		foreach (Saveable crossReferencingSaveable2 in crossReferencingSaveables)
		{
			crossReferencingSaveable2.ExposeData();
		}
		LoadIDsWantedBank.ConfirmClear();
		crossReferencingSaveables.Clear();
		LoadedObjectDirectory.Clear();
	}

	public static T NextResolvedRef<T>() where T : LoadReferenceable
	{
		string next = LoadIDsWantedBank.GetNext();
		return LoadedObjectDirectory.ObjectWithLoadID<T>(next);
	}

	public static List<T> NextResolvedRefList<T>()
	{
		List<string> nextList = LoadIDsWantedBank.GetNextList();
		List<T> list = new List<T>();
		foreach (string item in nextList)
		{
			list.Add(LoadedObjectDirectory.ObjectWithLoadID<T>(item));
		}
		return list;
	}
}
