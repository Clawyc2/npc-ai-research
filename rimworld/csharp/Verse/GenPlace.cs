using System.Collections.Generic;
using RimWorld;
using Verse.AI;

namespace Verse;

public static class GenPlace
{
	public static bool TryPlaceDirect(ThingDef thingDef, IntVec3 loc)
	{
		Thing resultingThing;
		return TryPlaceDirect(ThingMaker.MakeThing(thingDef), loc, out resultingThing);
	}

	public static bool TryPlaceDirect(Thing thing, IntVec3 loc)
	{
		Thing resultingThing;
		return TryPlaceDirect(thing, loc, out resultingThing);
	}

	public static bool TryPlaceDirect(Thing thing, IntVec3 loc, out Thing resultingThing)
	{
		bool flag = false;
		if (thing.stackCount > thing.def.stackLimit)
		{
			thing = thing.SplitOff(thing.def.stackLimit);
			flag = true;
		}
		if (thing.def.stackLimit > 1)
		{
			foreach (Thing item in Find.ThingGrid.ThingsAt(loc))
			{
				if (!item.CanStackWith(thing))
				{
					continue;
				}
				if (item.TryAbsorbStack(thing))
				{
					resultingThing = item;
					return !flag;
				}
				resultingThing = null;
				return false;
			}
		}
		resultingThing = GenSpawn.Spawn(thing, loc);
		SlotGroup slotGroup = loc.GetSlotGroup();
		if (slotGroup != null && slotGroup.parent != null)
		{
			slotGroup.parent.Notify_ReceivedThing(resultingThing);
		}
		return !flag;
	}

	public static bool TryPlaceThing(Thing thing, IntVec3 center, ThingPlaceMode mode)
	{
		Thing lastResultingThing;
		return TryPlaceThing(thing, center, mode, out lastResultingThing);
	}

	public static bool TryPlaceThing(Thing thing, IntVec3 center, ThingPlaceMode mode, out Thing lastResultingThing)
	{
		if (thing.def.category == EntityCategory.Filth)
		{
			mode = ThingPlaceMode.Direct;
		}
		switch (mode)
		{
		case ThingPlaceMode.Direct:
			return TryPlaceDirect(thing, center, out lastResultingThing);
		case ThingPlaceMode.Near:
		{
			int num = 0;
			lastResultingThing = null;
			do
			{
				if (!TryFindPlaceSpotNear(center, thing, out var bestSpot))
				{
					return false;
				}
				if (TryPlaceDirect(thing, bestSpot, out lastResultingThing))
				{
					return true;
				}
				num++;
			}
			while (num <= 50);
			Log.Error(string.Concat("Failed to place ", thing, " at ", center, " in mode ", mode, " after 100 tries."));
			lastResultingThing = null;
			return false;
		}
		default:
			Log.Error(string.Concat("TryPlaceThing should not get here: ", thing, " at ", center, " mode=", mode));
			lastResultingThing = null;
			return false;
		}
	}

	private static bool TryFindPlaceSpotNear(IntVec3 center, Thing thing, out IntVec3 bestSpot)
	{
		PlaceSpotQuality placeSpotQuality = PlaceSpotQuality.Unusable;
		bestSpot = center;
		for (int i = 0; i < 9; i++)
		{
			IntVec3 intVec = center + GenRadial.ManualRadialPattern[i];
			PlaceSpotQuality placeSpotQuality2 = PlaceSpotQualityAt(intVec, thing, center);
			if (placeSpotQuality2 > placeSpotQuality)
			{
				bestSpot = intVec;
				placeSpotQuality = placeSpotQuality2;
			}
			if (placeSpotQuality == PlaceSpotQuality.Perfect)
			{
				break;
			}
		}
		if (placeSpotQuality >= PlaceSpotQuality.Okay)
		{
			return true;
		}
		foreach (IntVec3 item in GenRadial.RadialPatternInRadius(3f))
		{
			IntVec3 intVec = center + item;
			PlaceSpotQuality placeSpotQuality2 = PlaceSpotQualityAt(intVec, thing, center);
			if (placeSpotQuality2 > placeSpotQuality)
			{
				bestSpot = intVec;
				placeSpotQuality = placeSpotQuality2;
			}
			if (placeSpotQuality == PlaceSpotQuality.Perfect)
			{
				break;
			}
		}
		if (placeSpotQuality >= PlaceSpotQuality.Okay)
		{
			return true;
		}
		foreach (IntVec3 item2 in GenRadial.RadialPatternInRadius(10.9f))
		{
			IntVec3 intVec = center + item2;
			PlaceSpotQuality placeSpotQuality2 = PlaceSpotQualityAt(intVec, thing, center);
			if (placeSpotQuality2 > placeSpotQuality)
			{
				bestSpot = intVec;
				placeSpotQuality = placeSpotQuality2;
			}
			if (placeSpotQuality == PlaceSpotQuality.Perfect)
			{
				break;
			}
		}
		if (placeSpotQuality > PlaceSpotQuality.Unusable)
		{
			return true;
		}
		bestSpot = center;
		return false;
	}

	public static PlaceSpotQuality PlaceSpotQualityAt(IntVec3 c, Thing thing, IntVec3 center)
	{
		if (!c.InBounds())
		{
			return PlaceSpotQuality.Unusable;
		}
		PlaceSpotQuality placeSpotQuality = PlaceSpotQuality.Perfect;
		List<Thing> list = Find.ThingGrid.ThingsListAt(c);
		for (int i = 0; i < list.Count; i++)
		{
			Thing thing2 = list[i];
			if (thing2.def.passability == Traversability.Impassable)
			{
				return PlaceSpotQuality.Unusable;
			}
			if (thing.def.saveCompressible && thing2.def.saveCompressible)
			{
				return PlaceSpotQuality.Unusable;
			}
			if (thing2.def.eType == EntityType.Door)
			{
				return PlaceSpotQuality.Bad;
			}
			if (thing2 is Pawn pawn)
			{
				if (pawn.Incapacitated)
				{
					placeSpotQuality = PlaceSpotQuality.Bad;
				}
				else if (placeSpotQuality > PlaceSpotQuality.Okay)
				{
					placeSpotQuality = PlaceSpotQuality.Okay;
				}
			}
			if (thing2.def.category == EntityCategory.Item)
			{
				if (thing2.def == thing.def && thing2.stackCount < thing.def.stackLimit)
				{
					return PlaceSpotQuality.Perfect;
				}
				if (thing2.def.selectable)
				{
					placeSpotQuality = PlaceSpotQuality.Bad;
				}
			}
			if (thing2.def.category == EntityCategory.Plant && thing2.def.selectable)
			{
				placeSpotQuality = PlaceSpotQuality.Bad;
			}
		}
		if (!center.CanReach(c, PathMode.OnSquare, RegionTraverseParameters.For(TraverseMode.PassDoors)))
		{
			return PlaceSpotQuality.Unusable;
		}
		return placeSpotQuality;
	}

	public static Thing HaulPlaceBlockerIn(Thing haulThing, IntVec3 c, bool checkBlueprints)
	{
		List<Thing> list = Find.ThingGrid.ThingsListAt(c);
		for (int i = 0; i < list.Count; i++)
		{
			Thing thing = list[i];
			if (checkBlueprints && thing.def.eType == EntityType.Blueprint)
			{
				return thing;
			}
			if ((thing.def.category != EntityCategory.Plant || thing.def.passability != 0) && thing.def.category != EntityCategory.Filth)
			{
				if (thing.def.EverHaulable)
				{
					return thing;
				}
				if (haulThing != null && GenSpawn.SpawningWipes(haulThing.def, thing.def))
				{
					return thing;
				}
				if (thing.def.passability != 0 && !thing.def.itemSurface)
				{
					return thing;
				}
			}
		}
		return null;
	}
}
