using System;
using System.Collections.Generic;
using RimWorld;

namespace Verse;

public static class MapSaver
{
	public static void SaveToFile(Map map, string mapName)
	{
		try
		{
			HashSet<string> hashSet = new HashSet<string>();
			Scribe.InitWriting(GenFilePaths.FilePathForSavedMap(mapName));
			Scribe.EnterNode("map");
			string value = VersionControl.versionStringFull;
			Scribe_Values.LookValue(ref value, "gameVersion");
			Scribe_Deep.LookDeep(ref Find.Map.info, "mapInfo");
			MapFileCompressor mapFileCompressor = new MapFileCompressor();
			mapFileCompressor.ReadDataFromMap();
			Find.Map.ExposeComponents();
			mapFileCompressor.ExposeData();
			Scribe.EnterNode("things");
			foreach (Thing allThing in map.listerThings.AllThings)
			{
				try
				{
					if (allThing.def.isSaveable && !allThing.IsSaveCompressible())
					{
						if (hashSet.Contains(allThing.ThingID))
						{
							Log.Error("Saving Thing with already-used ID " + allThing.ThingID);
						}
						else
						{
							hashSet.Add(allThing.ThingID);
						}
						Thing target = allThing;
						Scribe_Deep.LookDeep(ref target, "thing");
					}
				}
				catch (Exception ex)
				{
					Log.Error(string.Concat("Exception saving ", allThing, ": ", ex));
				}
			}
			Scribe.ExitNode();
			Scribe.ExitNode();
		}
		finally
		{
			Scribe.FinalizeWriting();
			Scribe.mode = LoadSaveMode.Inactive;
		}
	}
}
