using System.Collections.Generic;

namespace Verse;

public static class RegionAndRoomUpdater
{
	private static List<Region> newRegions = new List<Region>();

	private static HashSet<Room> reusedOldRooms = new HashSet<Room>();

	private static List<Room> newRooms = new List<Room>();

	private static List<Region> regionGroup = new List<Region>();

	private static bool initialized = false;

	private static bool working = false;

	public static void Reinit()
	{
		initialized = false;
	}

	public static void RebuildAllRegions()
	{
		foreach (IntVec3 item in Find.Map)
		{
			RegionDirtyer.SetDirtyDirect(item);
		}
		foreach (Region allRegion in Find.RegionGrid.AllRegions)
		{
			allRegion.valid = false;
		}
		ResolveRegionAndRoomChanges();
	}

	public static void ResolveRegionAndRoomChanges()
	{
		if (working)
		{
			return;
		}
		working = true;
		if (!initialized)
		{
			RebuildAllRegions();
		}
		if (!RegionDirtyer.SomethingIsDirty)
		{
			working = false;
			return;
		}
		foreach (IntVec3 dirtyCell in RegionDirtyer.DirtyCells)
		{
			Region validRegionAt = Find.RegionGrid.GetValidRegionAt(dirtyCell);
			if (validRegionAt == null)
			{
				Region region = RegionMaker.TryGenerateRegionFrom(dirtyCell);
				if (region != null)
				{
					newRegions.Add(region);
				}
			}
		}
		int num = 0;
		for (int i = 0; i < newRegions.Count; i++)
		{
			if (newRegions[i].newRegionGroupIndex < 0)
			{
				RegionTraverser.FloodAndSetNewRegionIndex(newRegions[i], num);
				num++;
			}
		}
		for (int j = 0; j < num; j++)
		{
			regionGroup.Clear();
			for (int k = 0; k < newRegions.Count; k++)
			{
				if (newRegions[k].newRegionGroupIndex == j)
				{
					regionGroup.Add(newRegions[k]);
				}
			}
			if (regionGroup.Count == 1 && regionGroup[0].portal != null)
			{
				regionGroup[0].Room = Room.MakeNew();
				continue;
			}
			Room room = null;
			bool flag = false;
			for (int l = 0; l < regionGroup.Count; l++)
			{
				foreach (Region nonPortalNeighbor in regionGroup[l].NonPortalNeighbors)
				{
					if (nonPortalNeighbor.Room == null)
					{
						continue;
					}
					if (room == null)
					{
						if (!reusedOldRooms.Contains(nonPortalNeighbor.Room))
						{
							room = nonPortalNeighbor.Room;
						}
					}
					else if (nonPortalNeighbor.Room != room)
					{
						flag = true;
						if (nonPortalNeighbor.Room.RegionCount > room.RegionCount && !reusedOldRooms.Contains(nonPortalNeighbor.Room))
						{
							room = nonPortalNeighbor.Room;
						}
					}
				}
			}
			if (room == null)
			{
				Room item = RegionTraverser.FloodAndSetRooms(regionGroup[0], null);
				newRooms.Add(item);
			}
			else if (!flag)
			{
				for (int m = 0; m < regionGroup.Count; m++)
				{
					regionGroup[m].Room = room;
				}
				reusedOldRooms.Add(room);
			}
			else
			{
				RegionTraverser.FloodAndSetRooms(regionGroup[0], room);
				reusedOldRooms.Add(room);
			}
		}
		foreach (Room reusedOldRoom in reusedOldRooms)
		{
			reusedOldRoom.RoomChanged();
		}
		for (int n = 0; n < newRooms.Count; n++)
		{
			newRooms[n].RoomChanged();
		}
		newRegions.Clear();
		newRooms.Clear();
		reusedOldRooms.Clear();
		RegionDirtyer.SetAllClean();
		initialized = true;
		working = false;
	}
}
