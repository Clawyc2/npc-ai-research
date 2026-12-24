using System.Collections.Generic;
using RimWorld;

namespace Verse;

public static class GridsUtility
{
	public static Region GetRegion(this IntVec3 loc)
	{
		return Find.RegionGrid.GetValidRegionAt(loc);
	}

	public static Room GetRoom(this IntVec3 loc)
	{
		return RoomQuery.RoomAt(loc);
	}

	public static Room GetRoom(this Thing t)
	{
		return RoomQuery.RoomAt(t.Position);
	}

	public static RoofDef GetRoof(this IntVec3 c)
	{
		return Find.RoofGrid.RoofDefAt(c);
	}

	public static bool Roofed(this IntVec3 c)
	{
		return Find.RoofGrid.Roofed(c);
	}

	public static TerrainDef GetTerrain(this IntVec3 c)
	{
		return Find.TerrainGrid.TerrainAt(c);
	}

	public static Zone GetZone(this IntVec3 c)
	{
		return Find.ZoneManager.ZoneAt(c);
	}

	public static Thing GetBarrier(this IntVec3 c)
	{
		Thing thing = Find.BuildingGrid.BuildingAt(c);
		if (thing != null && thing.def.regionBarrier)
		{
			return thing;
		}
		thing = c.GetPlant();
		if (thing != null && thing.def.regionBarrier)
		{
			return thing;
		}
		return null;
	}

	public static Plant GetPlant(this IntVec3 c)
	{
		List<Thing> list = Find.ThingGrid.ThingsListAt(c);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].def.category == EntityCategory.Plant)
			{
				return (Plant)list[i];
			}
		}
		return null;
	}

	public static Thing GetFirstHaulable(this IntVec3 c)
	{
		List<Thing> list = Find.ThingGrid.ThingsListAt(c);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].def.designateHaulable)
			{
				return list[i];
			}
		}
		return null;
	}

	public static Thing GetFirstItem(this IntVec3 c)
	{
		List<Thing> list = Find.ThingGrid.ThingsListAt(c);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].def.category == EntityCategory.Item)
			{
				return list[i];
			}
		}
		return null;
	}

	public static Building GetBuilding(this IntVec3 c)
	{
		return Find.BuildingGrid.BuildingAt(c);
	}

	public static Thing GetCover(this IntVec3 c)
	{
		return Find.CoverGrid.CoverAt(c);
	}

	public static bool IsInPrisonCell(this IntVec3 c)
	{
		Room room = RoomQuery.RoomAt(c);
		if (room != null)
		{
			return room.isPrisonCell;
		}
		for (int i = 0; i < 8; i++)
		{
			IntVec3 c2 = c + GenAdj.AdjacentSquares[i];
			Room room2 = RoomQuery.RoomAt(c2);
			if (room2 != null)
			{
				return room2.isPrisonCell;
			}
		}
		Log.Error(string.Concat("Checking prison cell status of ", c, " which is not in or adjacent to a room."));
		return false;
	}

	public static bool IsBuried(this Thing t)
	{
		if (t.def.eType != EntityType.Corpse)
		{
			return false;
		}
		SlotGroup slotGroup = Find.SlotGroupManager.SlotGroupAt(t.Position);
		if (slotGroup == null)
		{
			return false;
		}
		return slotGroup.parent is Building_Storage building_Storage && building_Storage.def == ThingDefOf.Grave;
	}
}
