using System;
using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public static class RestUtility
{
	public static Building_Bed FindBedFor(Pawn p)
	{
		return FindBedFor(p, p, p.IsPrisonerOfColony, checkSocialProperness: true);
	}

	public static Building_Bed FindBedFor(Pawn sleeper, Pawn traveler, bool sleeperWillBePrisoner, bool checkSocialProperness)
	{
		Predicate<Thing> bedValidator = delegate(Thing t)
		{
			if (!traveler.CanReserveAndReach(t, ReservationType.Use, PathMode.OnSquare))
			{
				return false;
			}
			Building_Bed building_Bed3 = (Building_Bed)t;
			if (sleeperWillBePrisoner)
			{
				if (!building_Bed3.ForPrisoners)
				{
					return false;
				}
				if (!building_Bed3.Position.IsInPrisonCell())
				{
					return false;
				}
			}
			else
			{
				if (building_Bed3.Faction != sleeper.Faction)
				{
					return false;
				}
				if (building_Bed3.ForPrisoners)
				{
					return false;
				}
			}
			if (building_Bed3.Medical && !sleeper.healthTracker.CanUseMedicalBed)
			{
				return false;
			}
			if (building_Bed3.Medical)
			{
				if (building_Bed3.CurSleeper != null && building_Bed3.CurSleeper != sleeper)
				{
					return false;
				}
			}
			else if (building_Bed3.owner != null && building_Bed3.owner != sleeper)
			{
				return false;
			}
			return (!checkSocialProperness || building_Bed3.IsSociallyProper(sleeper, sleeperWillBePrisoner)) ? true : false;
		};
		if (sleeper.healthTracker.CanUseMedicalBed && sleeper.IsInBed() && sleeper.CurrentBed().Medical)
		{
			return sleeper.CurrentBed();
		}
		IEnumerable<ThingDef> enumerable = from def in DefDatabase<ThingDef>.AllDefs
			where def.eType == EntityType.Bed
			orderby def.building.bed_RestEffectiveness descending
			select def;
		if (sleeper.healthTracker.CanUseMedicalBed)
		{
			foreach (ThingDef item in enumerable)
			{
				Predicate<Thing> validator = (Thing x) => bedValidator(x) && ((Building_Bed)x).Medical;
				Building_Bed building_Bed = (Building_Bed)GenClosest.ClosestThingReachable(sleeper.Position, ThingRequest.ForDef(item), PathMode.OnSquare, RegionTraverseParameters.For(traveler), 9999f, validator);
				if (building_Bed != null)
				{
					return building_Bed;
				}
			}
		}
		if (sleeper.ownership != null && sleeper.ownership.ownedBed != null && bedValidator(sleeper.ownership.ownedBed))
		{
			return sleeper.ownership.ownedBed;
		}
		foreach (ThingDef item2 in enumerable)
		{
			Predicate<Thing> validator = bedValidator;
			Building_Bed building_Bed2 = (Building_Bed)GenClosest.ClosestThingReachable(sleeper.Position, ThingRequest.ForDef(item2), PathMode.OnSquare, RegionTraverseParameters.For(traveler), 9999f, validator);
			if (building_Bed2 != null)
			{
				if (sleeper.ownership != null)
				{
					sleeper.ownership.UnclaimBed();
				}
				return building_Bed2;
			}
		}
		return null;
	}

	public static bool Sleeping(this Pawn p)
	{
		if (p.jobs == null)
		{
			return false;
		}
		Job curJob = p.jobs.curJob;
		if (curJob == null || curJob.def != JobDefOf.Sleep)
		{
			return false;
		}
		JobDriver_Sleep jobDriver_Sleep = (JobDriver_Sleep)p.jobs.curDriver;
		if (!jobDriver_Sleep.CurrentlySleeping)
		{
			return false;
		}
		return true;
	}

	public static Building_Bed CurrentBed(this Pawn p)
	{
		if (!p.Sleeping())
		{
			return null;
		}
		if (!(p.jobs.curJob.targetA.Thing is Building_Bed building_Bed) || building_Bed.CurSleeper != p)
		{
			return null;
		}
		return building_Bed;
	}

	public static bool IsInBed(this Pawn p)
	{
		return p.CurrentBed() != null;
	}
}
