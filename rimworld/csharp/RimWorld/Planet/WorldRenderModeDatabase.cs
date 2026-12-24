using System;
using System.Collections.Generic;
using Verse;

namespace RimWorld.Planet;

public static class WorldRenderModeDatabase
{
	private static List<WorldRenderMode> allModes;

	public static IEnumerable<WorldRenderMode> AllModes => allModes;

	static WorldRenderModeDatabase()
	{
		allModes = new List<WorldRenderMode>();
		Reset();
	}

	public static void Reset()
	{
		allModes.Clear();
		foreach (Type item2 in typeof(WorldRenderMode).AllLeafSubclasses())
		{
			WorldRenderMode item = (WorldRenderMode)Activator.CreateInstance(item2);
			allModes.Add(item);
		}
	}

	public static T ModeOfType<T>() where T : WorldRenderMode
	{
		foreach (WorldRenderMode allMode in allModes)
		{
			if (allMode.GetType() == typeof(T))
			{
				return (T)allMode;
			}
		}
		return (T)null;
	}
}
