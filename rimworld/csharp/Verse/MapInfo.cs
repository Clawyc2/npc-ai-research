using RimWorld;
using RimWorld.Planet;
using UnityEngine;

namespace Verse;

public class MapInfo : Saveable
{
	public string fileName;

	private IntVec3 sizeInt = default(IntVec3);

	public IntVec2 worldCoords = IntVec2.Invalid;

	public string historyGameplayID;

	public string historyFirstUploadDate = "000000";

	public int historyFirstUploadTime;

	public IntVec3 Size
	{
		get
		{
			return sizeInt;
		}
		set
		{
			sizeInt = value;
		}
	}

	public int PowerOfTwoOverMapSize
	{
		get
		{
			int num = Mathf.Max(sizeInt.x, sizeInt.z);
			int num2;
			for (num2 = 1; num2 <= num; num2 *= 2)
			{
			}
			return num2;
		}
	}

	public int NumCells => Size.x * Size.y * Size.z;

	public MapInfo()
	{
		fileName = MapFiles.UnusedDefaultName();
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref fileName, "name");
		Scribe_Values.LookValue(ref sizeInt, "size");
		Scribe_Values.LookValue(ref worldCoords, "worldCoords");
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			string value = Current.World.info.FileNameNoExtension;
			Scribe_Values.LookValue(ref value, "worldFileName");
		}
		else if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			Scribe.SaveState();
			string value2 = "error";
			Scribe_Values.LookValue(ref value2, "worldFileName");
			WorldLoader.LoadWorldFromFile(GenFilePaths.FilePathForWorld(value2), finalize: false);
			Scribe.RestoreState();
		}
		Scribe_Values.LookValue(ref historyGameplayID, "historyGameplayID");
		Scribe_Values.LookValue(ref historyFirstUploadDate, "historyFirstUploadDate");
		Scribe_Values.LookValue(ref historyFirstUploadTime, "historyFirstUploadTime", 0);
		Scribe_Values.LookValue(ref ThingIDCounter.maxThingIDIndex, "maxThingIDIndex", 0);
	}
}
