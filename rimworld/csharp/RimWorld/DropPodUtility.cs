using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class DropPodUtility
{
	private static List<List<Thing>> tempList = new List<List<Thing>>();

	public static void MakeDropPodAt(IntVec3 loc, DropPodInfo info)
	{
		DropPodIncoming dropPodIncoming = (DropPodIncoming)ThingMaker.MakeThing(ThingDef.Named("DropPodIncoming"));
		dropPodIncoming.contents = info;
		GenSpawn.Spawn(dropPodIncoming, loc);
	}

	public static void DropThingsNear(IntVec3 dropCenter, IEnumerable<Thing> things, int openDelay = 110, bool canInstaDropDuringInit = true, bool leaveSlag = false)
	{
		foreach (Thing thing in things)
		{
			List<Thing> list = new List<Thing>();
			list.Add(thing);
			tempList.Add(list);
		}
		DropThingGroupsNear(dropCenter, tempList, openDelay, canInstaDropDuringInit, leaveSlag);
		tempList.Clear();
	}

	public static void DropThingGroupsNear(IntVec3 dropCenter, List<List<Thing>> thingsGroups, int openDelay = 110, bool canInstaDropDuringInit = true, bool leaveSlag = false)
	{
		foreach (List<Thing> thingsGroup in thingsGroups)
		{
			if (!RCellFinder.TryFindDropPodSpotNear(dropCenter, out var dropSpot))
			{
				Log.Warning(string.Concat("DropThingsNear failed to find a place to drop ", thingsGroup.FirstOrDefault(), " near ", dropCenter, ". Dropping on random square instead."));
				dropSpot = GenCellFinder.RandomCellWith((IntVec3 sq) => sq.Walkable());
			}
			foreach (Thing item in thingsGroup)
			{
				if (item is ThingWithComponents thingWithComponents && thingWithComponents.GetComp<CompForbiddable>() != null)
				{
					thingWithComponents.GetComp<CompForbiddable>().forbidden = true;
				}
			}
			if (canInstaDropDuringInit && Find.TickManager.tickCount < 2)
			{
				foreach (Thing item2 in thingsGroup)
				{
					GenPlace.TryPlaceThing(item2, dropSpot, ThingPlaceMode.Near);
				}
				continue;
			}
			DropPodInfo dropPodInfo = new DropPodInfo();
			foreach (Thing item3 in thingsGroup)
			{
				dropPodInfo.containedThings.Add(item3);
			}
			dropPodInfo.openDelay = openDelay;
			dropPodInfo.leaveSlag = leaveSlag;
			MakeDropPodAt(dropSpot, dropPodInfo);
		}
	}
}
