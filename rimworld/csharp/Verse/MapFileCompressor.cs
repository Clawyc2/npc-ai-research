using System.Collections.Generic;

namespace Verse;

public class MapFileCompressor : Saveable
{
	private string compressedString;

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref compressedString, "compressedThingMap");
	}

	public void ReadDataFromMap()
	{
		CompressibilityDecider.DetermineReferences();
		compressedString = GridSaveUtility.CompressedStringForShortGrid(HashValueForSquare);
	}

	private ushort HashValueForSquare(IntVec3 curSq)
	{
		ushort num = 0;
		foreach (Thing item in Find.ThingGrid.ThingsAt(curSq))
		{
			if (item.IsSaveCompressible())
			{
				if (num != 0)
				{
					Log.Error(string.Concat("Found two compressible things in ", curSq, ". The last was ", item));
				}
				num = item.def.shortHash;
			}
		}
		return num;
	}

	public IEnumerable<Thing> ThingsToSpawnAfterLoad()
	{
		Dictionary<ushort, ThingDef> thingDefsByShortHash = new Dictionary<ushort, ThingDef>();
		foreach (ThingDef def2 in DefDatabase<ThingDef>.AllDefs)
		{
			if (thingDefsByShortHash.ContainsKey(def2.shortHash))
			{
				Log.Error(string.Concat("Hash collision between ", def2, " and  ", thingDefsByShortHash[def2.shortHash], ": both have short hash ", def2.shortHash));
			}
			else
			{
				thingDefsByShortHash.Add(def2.shortHash, def2);
			}
		}
		foreach (GridSaveUtility.LoadedGridShort gridThing in GridSaveUtility.LoadedUShortGrid(compressedString))
		{
			if (gridThing.val != 0)
			{
				ThingDef def = null;
				try
				{
					def = thingDefsByShortHash[gridThing.val];
				}
				catch (KeyNotFoundException)
				{
					Log.Error("Map compressor decompression error: No thingDef with short hash " + gridThing.val + ". Adding as null to dictionary.");
					thingDefsByShortHash.Add(gridThing.val, null);
				}
				Thing th = ThingMaker.MakeThing(def);
				th.SetPositionDirect(gridThing.pos);
				yield return th;
			}
		}
	}
}
