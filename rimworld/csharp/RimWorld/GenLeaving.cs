using UnityEngine;
using Verse;

namespace RimWorld;

public static class GenLeaving
{
	private const int LeavingStackBaseSize = 50;

	private const int LeavingMinStackSize = 15;

	private const int LeavingStackVariance = 5;

	public static void DoItemLeavingsFor(Thing diedThing, DestroyMode mode)
	{
		if (!Map.Initialized || mode == DestroyMode.Vanish)
		{
			return;
		}
		if (!diedThing.Destroyed)
		{
			Log.Error("DoLeavingsFor should run after a thing is destroyed: " + diedThing);
			return;
		}
		ThingContainer thingContainer;
		if (diedThing is Frame frame)
		{
			thingContainer = frame.resourceContainer;
		}
		else
		{
			thingContainer = new ThingContainer();
			if (mode == DestroyMode.Kill)
			{
				for (int i = 0; i < diedThing.def.killedLeavings.Count; i++)
				{
					Thing thing = ThingMaker.MakeThing(diedThing.def.killedLeavings[i].thingDef);
					thing.stackCount = diedThing.def.killedLeavings[i].count;
					thingContainer.TryAdd(thing);
				}
			}
			if (diedThing is Building && (diedThing.def.leaveResourcesWhenKilled || mode == DestroyMode.Deconstruct))
			{
				float num = 1f;
				switch (mode)
				{
				case DestroyMode.Deconstruct:
					num = 0.75f;
					break;
				case DestroyMode.Kill:
					num = 0.5f;
					break;
				}
				for (int j = 0; j < diedThing.def.costList.Count; j++)
				{
					Thing thing2 = ThingMaker.MakeThing(diedThing.def.costList[j].thingDef);
					thing2.stackCount = Mathf.RoundToInt((float)diedThing.def.costList[j].count * num);
					thingContainer.TryAdd(thing2);
				}
			}
		}
		if (diedThing.Faction != null && diedThing.Faction.IsHostileToward(Faction.OfColony))
		{
			foreach (Thing item in thingContainer)
			{
				item.SetForbidden(value: true, warnOnFail: false);
			}
		}
		IntVec3 dropLoc = GenAdj.CellsOccupiedBy(diedThing).RandomElement();
		if (!thingContainer.TryDropAll(dropLoc, ThingPlaceMode.Near))
		{
			Log.Warning(string.Concat("Failed to place all leavings for destroyed thing ", diedThing, " at ", diedThing.Position));
		}
	}
}
