using System.Collections.Generic;

namespace Verse;

public static class DefDatabaseHelper
{
	public static void FinalizeDefs<T>(IEnumerable<T> defs) where T : Def
	{
		foreach (T def in defs)
		{
			T current = def;
			current.ResolveReferences();
		}
		foreach (T def2 in defs)
		{
			T current2 = def2;
			foreach (string item in current2.ConfigErrors())
			{
				Log.Warning(string.Concat("Config error in ", current2, ": ", item));
			}
		}
	}
}
