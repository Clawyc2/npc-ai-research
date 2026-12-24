using System;
using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public abstract class WorkGiver_ConstructDeliverResources : WorkGiver
{
	private const float NearbyConstructScanRadius = 8f;

	public WorkGiver_ConstructDeliverResources(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	protected Job ResourceDeliverJobFor(Pawn pawn, Constructible c)
	{
		foreach (ThingAmount need in c.NeededResources())
		{
			Predicate<Thing> predicate = delegate(Thing th)
			{
				if (th.def != need.thingDef)
				{
					return false;
				}
				if (th.IsForbidden(pawn.Faction))
				{
					return false;
				}
				return pawn.CanReserve(th, ReservationType.Total) ? true : false;
			};
			Predicate<Thing> validator = predicate;
			Thing foundRes = GenClosest.ClosestThingReachable(pawn.Position, ThingRequest.ForGroup(ThingRequestGroup.HaulableAlways), PathMode.ClosestTouch, RegionTraverseParameters.For(pawn), 9999f, validator);
			if (foundRes == null)
			{
				continue;
			}
			int num = 0;
			List<Thing> list = new List<Thing>();
			list.Add(foundRes);
			num += foundRes.stackCount;
			foreach (Thing item in GenRadial.RadialDistinctThingsAround(foundRes.Position, 5f, useCenter: false))
			{
				if (item.def == foundRes.def && GenAI.CanUseItem(pawn, item))
				{
					list.Add(item);
					num += item.stackCount;
					if (num > foundRes.def.stackLimit)
					{
						num = foundRes.def.stackLimit;
						break;
					}
				}
			}
			int num2 = need.count;
			HashSet<Thing> hashSet = new HashSet<Thing>();
			foreach (Thing item2 in GenRadial.RadialDistinctThingsAround(((Thing)c).Position, 8f, useCenter: false))
			{
				if (num2 >= num)
				{
					break;
				}
				if (item2.Faction == pawn.Faction && item2 is Constructible constructible && constructible is Blueprint && item2 != c && !hashSet.Contains(item2) && GenConstructUtility.CanConstruct(item2, pawn))
				{
					int num3 = GenConstructUtility.AmountNeededByOf(constructible, foundRes.def);
					if (num3 != 0 && num3 + num2 <= num)
					{
						hashSet.Add(item2);
						num2 += num3;
					}
				}
			}
			hashSet.Add((Thing)c);
			Thing thing = hashSet.MinBy((Thing nee) => Gen.ManhattanDistanceFlat(foundRes.Position, nee.Position));
			hashSet.Remove(thing);
			int num4 = 0;
			int num5 = 0;
			do
			{
				num4 += list[num5].stackCount;
				num5++;
			}
			while (num4 < num2 && num5 < list.Count);
			list.RemoveRange(num5, list.Count - num5);
			list.Remove(foundRes);
			Job job = new Job(JobDefOf.HaulToContainer);
			job.targetA = foundRes;
			job.targetQueueA = new List<TargetPack>();
			foreach (Thing item3 in list)
			{
				job.targetQueueA.Add(item3);
			}
			job.targetB = thing;
			job.targetQueueB = new List<TargetPack>();
			foreach (Thing item4 in hashSet)
			{
				job.targetQueueB.Add(item4);
			}
			job.maxNumToCarry = num2;
			job.haulMode = HaulMode.ToContainer;
			return job;
		}
		JobFailReason.Is("MissingMaterials".Translate());
		return null;
	}
}
