using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Autosaver
{
	private const int TicksBetweenSaves = 20000;

	private const int NumAutosaves = 5;

	private int ticksUntilSave = 20000;

	public void AutosaverTick()
	{
		ticksUntilSave--;
		if (ticksUntilSave <= 0)
		{
			ticksUntilSave = 20000;
			LongEventHandler.QueueLongEvent(DoAutosave, "Autosaving".Translate());
		}
	}

	private void DoAutosave()
	{
		string mapName = NewAutosaveFileName();
		MapSaver.SaveToFile(Find.Map, mapName);
	}

	private void DoMemoryCleanup()
	{
		Resources.UnloadUnusedAssets();
	}

	private string NewAutosaveFileName()
	{
		string text = (from name in AutoSaveNames()
			where !MapFiles.HaveMapNamed(name)
			select name).FirstOrDefault();
		if (text != null)
		{
			return text;
		}
		return AutoSaveNames().MinBy((string name) => new FileInfo(GenFilePaths.FilePathForSavedMap(name)).LastWriteTime);
	}

	private IEnumerable<string> AutoSaveNames()
	{
		for (int i = 1; i <= 5; i++)
		{
			yield return "Autosave-" + i;
		}
	}
}
