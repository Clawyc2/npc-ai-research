using RimWorld;

namespace Verse.AI;

public static class GenHaulAI
{
	public static bool PawnCanAutomaticallyHaul(Pawn p, Thing t)
	{
		if (!t.def.EverHaulable)
		{
			return false;
		}
		if (t.IsForbidden(p.Faction))
		{
			JobFailReason.Is("ForbiddenLower".Translate());
			return false;
		}
		if (!t.def.alwaysHaulable && Find.DesignationManager.DesignationOn(t, DesignationDefOf.Haul) == null && !t.IsInValidStorage())
		{
			return false;
		}
		if (!p.CanReserveAndReach(t, ReservationType.Total, PathMode.ClosestTouch))
		{
			return false;
		}
		if (t.def.IsFood && !t.IsSociallyProper(p))
		{
			JobFailReason.Is("PrisonerRoomLower".Translate());
			return false;
		}
		if (t.IsBurning())
		{
			JobFailReason.Is("BurningLower".Translate());
			return false;
		}
		return true;
	}

	public static Job HaulToStorageJob(Pawn p, Thing t)
	{
		StoragePriority currentPriority = StoragePriorityAtFor(t.Position, t);
		if (!StoreUtility.TryFindBestStoreCellFor(t, currentPriority, p.Faction, out var foundSquare))
		{
			JobFailReason.Is("NoEmptyPlaceLower".Translate());
			return null;
		}
		return HaulMaxNumToSquareJob(p, t, foundSquare);
	}

	public static Job HaulMaxNumToSquareJob(Pawn p, Thing t, IntVec3 storeSquare)
	{
		Job job = new Job(JobDefOf.HaulToCell, t, storeSquare);
		if (Find.SlotGroupManager.SlotGroupAt(storeSquare) != null)
		{
			Thing thing = Find.ThingGrid.ThingAt(storeSquare, t.def);
			if (thing != null)
			{
				job.maxNumToCarry = t.def.stackLimit - thing.stackCount;
			}
			else
			{
				job.maxNumToCarry = 99999;
			}
		}
		else
		{
			job.maxNumToCarry = 99999;
		}
		job.haulOpportunisticDuplicates = true;
		job.haulMode = HaulMode.ToCellStorage;
		return job;
	}

	public static StoragePriority StoragePriorityAtFor(IntVec3 sq, Thing t)
	{
		if (!t.SpawnedInWorld)
		{
			return StoragePriority.Unstored;
		}
		SlotGroup slotGroup = Find.SlotGroupManager.SlotGroupAt(sq);
		if (slotGroup == null || !slotGroup.Settings.AllowedToAccept(t))
		{
			return StoragePriority.Unstored;
		}
		return slotGroup.Settings.priority;
	}

	public static Job HaulAsideJobFor(Pawn p, Thing t)
	{
		if (!t.def.EverHaulable)
		{
			return null;
		}
		if (t.IsBurning())
		{
			return null;
		}
		if (!p.CanReserveAndReach(t, ReservationType.Total, PathMode.ClosestTouch))
		{
			return null;
		}
		if (!TryFindSpotToPlaceHaulableCloseTo(t, p, t.PositionCarried, out var spot))
		{
			return null;
		}
		Job job = new Job(JobDefOf.HaulToCell, t, spot);
		job.maxNumToCarry = 99999;
		job.haulOpportunisticDuplicates = false;
		job.haulMode = HaulMode.ToCellNonStorage;
		return job;
	}

	private static bool TryFindSpotToPlaceHaulableCloseTo(Thing haulable, Pawn worker, IntVec3 center, out IntVec3 spot)
	{
		for (int i = 1; i < GenRadial.NumCellsInRadius(7f); i++)
		{
			IntVec3 intVec = center + GenRadial.RadialPattern[i];
			if (HaulablePlaceValidator(haulable, worker, intVec) && center.WithinRegions(intVec, 8, RegionTraverseParameters.For(worker)))
			{
				spot = intVec;
				return true;
			}
		}
		for (int j = 1; j < GenRadial.RadialPattern.Length; j++)
		{
			IntVec3 intVec2 = center + GenRadial.RadialPattern[j];
			if (HaulablePlaceValidator(haulable, worker, intVec2))
			{
				spot = intVec2;
				return true;
			}
		}
		spot = center;
		return false;
	}

	private static bool HaulablePlaceValidator(Thing haulable, Pawn worker, IntVec3 c)
	{
		if (!worker.CanReserveAndReach(c, ReservationType.Store, PathMode.OnSquare))
		{
			return false;
		}
		if (GenPlace.HaulPlaceBlockerIn(haulable, c, checkBlueprints: true) != null)
		{
			return false;
		}
		if (!c.Standable())
		{
			return false;
		}
		if (haulable != null && haulable.def.BlockPlanting)
		{
			Zone zone = Find.ZoneManager.ZoneAt(c);
			if (zone is Zone_Growing)
			{
				return false;
			}
		}
		if (haulable.def.passability != 0)
		{
			for (int i = 0; i < 8; i++)
			{
				IntVec3 sq = c + GenAdj.AdjacentSquares[i];
				if (Find.DesignationManager.DesignationAt(sq, DesignationDefOf.Mine) != null)
				{
					return false;
				}
			}
		}
		return true;
	}
}
