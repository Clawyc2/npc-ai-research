using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;

namespace Verse;

public class MapIniter_LoadFromFile
{
	public static void InitMapFromFile(string mapFileName)
	{
		string text = GenText.ToCommaList(LoadedModManager.LoadedMods.Select((Mod mod) => mod.name));
		Log.Message("Initializing map from file " + mapFileName + " with mods " + text);
		Find.RootMap.curMap = new Map();
		string filePath = GenFilePaths.FilePathForSavedMap(mapFileName);
		List<Thing> list = new List<Thing>();
		Scribe.InitLoading(filePath);
		Scribe_Values.LookValue(ref MapInitData.loadedVersion, "gameVersion");
		if (MapInitData.loadedVersion != VersionControl.versionStringFull)
		{
			Log.Warning("Version mismatch: Map file is version " + MapInitData.loadedVersion + ", we are running version " + VersionControl.versionStringFull + ".");
		}
		Scribe_Deep.LookDeep(ref Find.Map.info, "mapInfo");
		if (!MapFiles.IsAutoSave(mapFileName))
		{
			Find.Map.info.fileName = mapFileName;
		}
		MapIniterUtility.ReinitStaticMapComponents_PreConstruct();
		Find.Map.ConstructComponents();
		MapIniterUtility.ReinitStaticMapComponents_PostConstruct();
		Find.Map.ExposeComponents();
		MapFileCompressor mapFileCompressor = new MapFileCompressor();
		mapFileCompressor.ExposeData();
		List<Thing> second = mapFileCompressor.ThingsToSpawnAfterLoad().ToList();
		List<Thing> list2 = new List<Thing>(10000);
		Scribe_Collections.LookList(ref list2, "things", LookMode.Deep);
		foreach (Thing item in list2.Concat(second))
		{
			list.Add(item);
		}
		Scribe.ExitNode();
		LoadCrossRefHandler.ResolveAllCrossReferences();
		PostLoadInitter.DoAllPostLoadInits();
		foreach (Thing item2 in list)
		{
			try
			{
				GenSpawn.Spawn(item2, item2.Position, item2.rotation);
			}
			catch (Exception ex)
			{
				Log.Error(string.Concat("Exception spawning loaded thing ", item2, ": ", ex));
			}
		}
		MapIniterUtility.FinalizeMapInit();
		if (!Application.isEditor && VersionControl.BuildFromVersionString(MapInitData.loadedVersion) != VersionControl.BuildFromVersionString(VersionControl.versionStringFull))
		{
			string newText = "SaveGameIncompatibleWarningText".Translate(MapInitData.loadedVersion, VersionControl.versionStringFull);
			Find.LayerStack.Add(new Layer_TextMessage("SaveGameIncompatibleWarningTitle".Translate(), newText));
		}
	}
}
