using System;
using System.Collections.Generic;

namespace Verse;

public static class LoadedObjectDirectory
{
	private static Dictionary<string, LoadReferenceable> allObjectsByLoadID = new Dictionary<string, LoadReferenceable>();

	public static void Clear()
	{
		allObjectsByLoadID.Clear();
	}

	public static void RegisterLoaded(LoadReferenceable reffable)
	{
		try
		{
			allObjectsByLoadID.Add(reffable.GetUniqueLoadID(), reffable);
		}
		catch (Exception ex3)
		{
			string text = "[excepted]";
			try
			{
				text = reffable.GetUniqueLoadID();
			}
			catch (Exception)
			{
			}
			string text2 = "[excepted]";
			try
			{
				text2 = reffable.ToString();
			}
			catch (Exception)
			{
			}
			Log.Error(string.Concat("Exception registering ", reffable.GetType(), " ", text2, " in loaded object directory with unique load ID ", text, ": ", ex3));
		}
	}

	public static T ObjectWithLoadID<T>(string loadID)
	{
		if (loadID.NullOrEmpty() || loadID == "null")
		{
			return default(T);
		}
		if (allObjectsByLoadID.TryGetValue(loadID, out var value))
		{
			if (value == null)
			{
				return default(T);
			}
			try
			{
				return (T)value;
			}
			catch (Exception ex)
			{
				Log.Error(string.Concat("Exception getting object with load id ", loadID, " of type ", typeof(T), ". What we loaded was ", value.ToString(), ". Exception:\n", ex.ToString()));
				return default(T);
			}
		}
		Log.Warning(string.Concat("Could not resolve reference to object with loadID ", loadID, " of type ", typeof(T), ". Was it compressed away, destroyed, had no ID number, or not saved/loaded right?"));
		return default(T);
	}
}
