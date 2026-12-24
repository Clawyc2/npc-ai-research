using System.Collections.Generic;
using System.Linq;

namespace Verse;

public class ZoneManager : Saveable
{
	private List<Zone> allZones = new List<Zone>();

	private Zone[,] zoneGrid;

	public ZoneManager()
	{
		if (zoneGrid == null)
		{
			zoneGrid = new Zone[Find.Map.Size.x, Find.Map.Size.z];
		}
	}

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref allZones, "allZones", LookMode.Deep);
		if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			RebuildZoneGrid();
		}
	}

	private void RebuildZoneGrid()
	{
		zoneGrid = new Zone[Find.Map.Size.x, Find.Map.Size.z];
		foreach (Zone allZone in allZones)
		{
			foreach (IntVec3 item in allZone)
			{
				zoneGrid[item.x, item.z] = allZone;
			}
		}
	}

	public void RegisterZone(Zone newZone)
	{
		allZones.Add(newZone);
	}

	public void DeregisterZone(Zone oldZone)
	{
		allZones.Remove(oldZone);
	}

	public void AddZoneGridCell(Zone zone, IntVec3 sq)
	{
		zoneGrid[sq.x, sq.z] = zone;
	}

	public void ClearZoneGridCell(IntVec3 sq)
	{
		zoneGrid[sq.x, sq.z] = null;
	}

	public IEnumerable<T> ZonesOfType<T>() where T : Zone
	{
		foreach (Zone z in allZones)
		{
			if (z is T typedZ)
			{
				yield return typedZ;
			}
		}
	}

	public Zone ZoneAt(IntVec3 sq)
	{
		return zoneGrid[sq.x, sq.z];
	}

	public string NewZoneName(string nameBase)
	{
		for (int i = 1; i <= 1000; i++)
		{
			string cand = nameBase + " " + i;
			if (!allZones.Any((Zone z) => z.zoneName == cand))
			{
				return cand;
			}
		}
		Log.Error("Ran out of zone names.");
		return "Zone X";
	}

	internal void Notify_NoZoneOverlapThingSpawned(Thing thing)
	{
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(thing))
		{
			ZoneAt(item)?.RemoveCell(item);
		}
	}
}
