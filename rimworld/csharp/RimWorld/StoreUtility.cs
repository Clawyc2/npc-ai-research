using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public static class StoreUtility
{
	public static bool IsInAnyStorage(this Thing t)
	{
		SlotGroup slotGroup = Find.SlotGroupManager.SlotGroupAt(t.Position);
		return slotGroup != null;
	}

	public static bool IsInValidStorage(this Thing t)
	{
		return t.Position.GetSlotGroup()?.Settings.AllowedToAccept(t) ?? false;
	}

	public static bool IsValidStorageFor(this IntVec3 sq, Thing storable)
	{
		if (!HasStorageSpaceFor(sq, storable))
		{
			return false;
		}
		SlotGroup slotGroup = sq.GetSlotGroup();
		if (slotGroup == null || !slotGroup.Settings.AllowedToAccept(storable))
		{
			return false;
		}
		return true;
	}

	public static Building StoringBuilding(this Thing t)
	{
		if (!t.SpawnedInWorld)
		{
			return null;
		}
		SlotGroup slotGroup = t.Position.GetSlotGroup();
		if (slotGroup != null)
		{
			if (slotGroup.parent is Building result)
			{
				return result;
			}
			return null;
		}
		return null;
	}

	public static SlotGroup GetSlotGroup(this IntVec3 loc)
	{
		if (Game.Mode == GameMode.Entry || !Map.Initialized)
		{
			return null;
		}
		return Find.SlotGroupManager.SlotGroupAt(loc);
	}

	public static Thing GetStorable(this IntVec3 loc)
	{
		foreach (Thing item in Find.ThingGrid.ThingsAt(loc))
		{
			if (item.def.EverStoreable)
			{
				return item;
			}
		}
		return null;
	}

	private static bool HasStorageSpaceFor(IntVec3 sq, Thing thing)
	{
		List<Thing> list = Find.ThingGrid.ThingsListAt(sq);
		for (int i = 0; i < list.Count; i++)
		{
			Thing thing2 = list[i];
			if (thing2.def.EverStoreable)
			{
				if (thing2.def != thing.def)
				{
					return false;
				}
				if (thing2.stackCount >= thing.def.stackLimit)
				{
					return false;
				}
			}
			if (!thing2.def.itemSurface && thing2.def.passability != 0)
			{
				return false;
			}
		}
		return true;
	}

	public static bool TryFindBestStoreCellFor(Thing item, StoragePriority currentPriority, Faction faction, out IntVec3 foundSquare)
	{
		ReservationManager reservations = Find.Reservations;
		IntVec3 positionCarried = item.PositionCarried;
		StoragePriority storagePriority = currentPriority;
		float num = 2.1474836E+09f;
		IntVec3 intVec = default(IntVec3);
		bool flag = false;
		List<SlotGroup> allGroupsListFast = Find.SlotGroupManager.AllGroupsListFast;
		int count = allGroupsListFast.Count;
		for (int i = 0; i < count; i++)
		{
			SlotGroup slotGroup = allGroupsListFast[i];
			StoragePriority priority = slotGroup.Settings.priority;
			if (priority <= currentPriority || priority < storagePriority || !slotGroup.Settings.AllowedToAccept(item))
			{
				continue;
			}
			List<IntVec3> cellsList = slotGroup.CellsList;
			int count2 = cellsList.Count;
			for (int j = 0; j < count2; j++)
			{
				IntVec3 intVec2 = cellsList[j];
				if (reservations.ReserverOf(intVec2, ReservationType.Store, faction) == null && HasStorageSpaceFor(intVec2, item) && item.Position.CanReach(intVec2, PathMode.ClosestTouch, TraverseMode.PassDoors) && !intVec2.IsBurning())
				{
					float lengthHorizontalSquared = (positionCarried - intVec2).LengthHorizontalSquared;
					if (priority > storagePriority || lengthHorizontalSquared < num)
					{
						flag = true;
						intVec = intVec2;
						num = lengthHorizontalSquared;
						storagePriority = priority;
					}
				}
			}
		}
		if (!flag)
		{
			foundSquare = IntVec3.Invalid;
			return false;
		}
		foundSquare = intVec;
		return true;
	}
}
