using System;
using RimWorld;
using UnityEngine;

namespace Verse.AI;

public abstract class JobGiver_Wander : ThinkNode_JobGiver
{
	protected float wanderRadius;

	protected Func<Pawn, IntVec3, bool> wanderDestValidator;

	protected IntRange ticksBetweenWandersRange;

	protected MoveSpeed moveSpeed = MoveSpeed.Walk;

	private bool nextOrderIsWait = true;

	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		nextOrderIsWait = !nextOrderIsWait;
		if (nextOrderIsWait)
		{
			Job job = new Job(JobDefOf.Wait);
			job.TimeLimit = ticksBetweenWandersRange.RandomInRange;
			return job;
		}
		IntVec3 wanderRoot = GetWanderRoot(pawn);
		IntVec3 loc = RandomWanderDestFor(pawn, wanderRoot);
		if (!loc.IsValid)
		{
			Log.Error(string.Concat(GetType(), " found no wanderDest for ", pawn, " at ", pawn.Position, " near wanderRoot ", wanderRoot));
			Job job2 = new Job(JobDefOf.Wait);
			job2.TimeLimit = 250;
			return job2;
		}
		Find.PawnDestinationManager.ReserveDestinationFor(pawn, loc);
		Job job3 = new Job(JobDefOf.Goto, new TargetPack(loc));
		job3.moveSpeed = moveSpeed;
		return job3;
	}

	protected abstract IntVec3 GetWanderRoot(Pawn pawn);

	private IntVec3 RandomWanderDestFor(Pawn pawn, IntVec3 wanderRoot)
	{
		if (wanderRadius > 12f)
		{
			Log.Warning("wanderRadius of " + wanderRadius + " is greater than Region.GridSize of " + 12 + " and will break.");
		}
		bool flag = Debug.isDebugBuild && DebugDrawSettings.drawDestSearch;
		if (flag)
		{
			Find.DebugDrawer.FlashCell(wanderRoot, "root", 60);
		}
		if (!wanderRoot.Walkable())
		{
			GenCellFinder.TryFindRandomMapCellNearWith(wanderRoot, 6, (IntVec3 c) => c.InBounds(), out var foundSq);
			return foundSq;
		}
		int num = 0;
		int max = GenRadial.NumCellsInRadius(wanderRadius);
		do
		{
			IntVec3 intVec = wanderRoot + GenRadial.RadialPattern[Rand.Range(0, max)];
			if (intVec != pawn.Position && CanWanderToCell(intVec, pawn, wanderRoot, num > 25))
			{
				if (flag)
				{
					Find.DebugDrawer.FlashCell(intVec, "go!", 90);
				}
				return intVec;
			}
			num++;
		}
		while (num < 50);
		int num2 = 0;
		int max2 = GenRadial.NumCellsInRadius(wanderRadius * 0.4f);
		do
		{
			IntVec3 intVec2 = wanderRoot + GenRadial.RadialPattern[Rand.Range(0, max2)];
			if (intVec2 != pawn.Position && CanWanderToCell(intVec2, pawn, wanderRoot, num2 > 25))
			{
				if (flag)
				{
					Find.DebugDrawer.FlashCell(intVec2, "go!", 90);
				}
				return intVec2;
			}
			num2++;
		}
		while (num2 < 50);
		Region region = pawn.Position.GetRegion();
		if (region != null)
		{
			foreach (IntVec3 cell in region.Cells)
			{
				if (CanWanderToCell(cell, pawn, wanderRoot, desperate: true))
				{
					if (flag)
					{
						Find.DebugDrawer.FlashCell(cell, "go!", 90);
					}
					return cell;
				}
			}
		}
		return IntVec3.Invalid;
	}

	private bool CanWanderToCell(IntVec3 c, Pawn pawn, IntVec3 wanderRoot, bool desperate)
	{
		bool flag = Debug.isDebugBuild && DebugDrawSettings.drawDestSearch;
		if (!c.Standable())
		{
			if (flag)
			{
				Find.DebugDrawer.FlashCell(c, "stand", 25);
			}
			return false;
		}
		if (!pawn.CanReach(c, PathMode.OnSquare))
		{
			if (flag)
			{
				Find.DebugDrawer.FlashCell(c, "reach", 60);
			}
			return false;
		}
		if (!desperate && c.GetTerrain().avoidWander)
		{
			if (flag)
			{
				Find.DebugDrawer.FlashCell(c, "terr", 39);
			}
			return false;
		}
		if (Find.PawnDestinationManager.DestinationIsReserved(c, pawn))
		{
			if (flag)
			{
				Find.DebugDrawer.FlashCell(c, "resvd", 75);
			}
			return false;
		}
		if (Find.PathGrid.PerceivedPathCostAt(c) > 20)
		{
			if (flag)
			{
				Find.DebugDrawer.FlashCell(c, "pcost", 40);
			}
			return false;
		}
		if (wanderDestValidator != null && !wanderDestValidator(pawn, c))
		{
			if (flag)
			{
				Find.DebugDrawer.FlashCell(c, "valid", 15);
			}
			return false;
		}
		Building building = Find.BuildingGrid.BuildingAt(c);
		if (building != null && building.def.regionBarrier)
		{
			if (flag)
			{
				Find.DebugDrawer.FlashCell(c, "barrier", 32);
			}
			return false;
		}
		if (!wanderRoot.WithinRegions(c, 21, RegionTraverseParameters.For(pawn)))
		{
			if (flag)
			{
				Find.DebugDrawer.FlashCell(c, "w-reg", 95);
			}
			return false;
		}
		return true;
	}
}
