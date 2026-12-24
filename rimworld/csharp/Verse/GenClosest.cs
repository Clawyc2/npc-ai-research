using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Verse.AI;

namespace Verse;

public static class GenClosest
{
	private const int LocalTraverseRegionsBeforeGlobal = 30;

	public static Thing ClosestThingReachable(IntVec3 start, ThingRequest thingReq, PathMode pathMode, RegionTraverseParameters traverseParams, float maxDistance = 9999f, Predicate<Thing> validator = null, IEnumerable<Thing> customGlobalSearchSet = null)
	{
		if (customGlobalSearchSet == null || !customGlobalSearchSet.Any())
		{
			if (thingReq.group == ThingRequestGroup.Nothing)
			{
				return null;
			}
			if (!Find.ListerThings.ThingsMatching(thingReq).Any())
			{
				return null;
			}
		}
		if (thingReq.group == ThingRequestGroup.Everything && thingReq.singleDef == null)
		{
			Log.Error("Cannot do ClosestThingReachable searching everything without restriction.");
			return null;
		}
		Thing thing = RegionTraverser.FindClosestThing(start, thingReq, pathMode, traverseParams, validator, 30, maxDistance);
		if (thing == null && !DebugSettings.noGlobalWorkSearches)
		{
			Predicate<Thing> validator2 = (Thing t) => validator(t) && start.CanReach(t, pathMode, traverseParams);
			thing = ((customGlobalSearchSet == null) ? ClosestThingGlobal(start, Find.ListerThings.ThingsMatching(thingReq), maxDistance, validator2) : ClosestThingGlobal(start, customGlobalSearchSet, maxDistance, validator2));
		}
		return thing;
	}

	public static Thing ClosestThingGlobal(IntVec3 center, IEnumerable searchSet, float maxDistance = 99999f, Predicate<Thing> validator = null)
	{
		float num = 2.1474836E+09f;
		Thing result = null;
		float num2 = maxDistance * maxDistance;
		foreach (Thing item in searchSet)
		{
			float lengthHorizontalSquared = (center - item.Position).LengthHorizontalSquared;
			if (lengthHorizontalSquared < num && lengthHorizontalSquared < num2 && (validator == null || validator(item)) && item.SpawnedInWorld)
			{
				result = item;
				num = lengthHorizontalSquared;
			}
		}
		return result;
	}

	public static Thing ClosestThingReachableGlobal(IntVec3 center, IEnumerable searchSet, PathMode pathMode, RegionTraverseParameters traverseParams, float maxDistance = 9999f, Predicate<Thing> validator = null)
	{
		int num = 0;
		int num2 = 0;
		float num3 = maxDistance * maxDistance;
		float num4 = 2.1474836E+09f;
		Thing result = null;
		foreach (Thing item in searchSet)
		{
			num2++;
			float lengthHorizontalSquared = (center - item.Position).LengthHorizontalSquared;
			if (lengthHorizontalSquared < num4 && lengthHorizontalSquared < num3 && center.CanReach(item, pathMode, traverseParams) && (validator == null || validator(item)) && item.SpawnedInWorld)
			{
				num++;
				result = item;
				num4 = lengthHorizontalSquared;
			}
		}
		return result;
	}

	public static Thing ClosestThingReachablePrioritized(IntVec3 center, IEnumerable searchSet, PathMode pathMode, RegionTraverseParameters traverseParams, Predicate<Thing> validator, Func<Thing, int> priorityGetter)
	{
		Thing result = null;
		int num = int.MinValue;
		float num2 = 2.1474836E+09f;
		foreach (Thing item in searchSet)
		{
			int num3 = priorityGetter(item);
			if (num3 >= num && !item.Destroyed && center.CanReach(item, pathMode, traverseParams))
			{
				float lengthHorizontalSquared = (center - item.Position).LengthHorizontalSquared;
				if ((num3 > num || lengthHorizontalSquared < num2) && validator(item))
				{
					result = item;
					num2 = lengthHorizontalSquared;
					num = num3;
				}
			}
		}
		return result;
	}
}
