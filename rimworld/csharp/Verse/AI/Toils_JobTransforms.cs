using System.Collections.Generic;
using System.Linq;
using RimWorld;

namespace Verse.AI;

public static class Toils_JobTransforms
{
	public static Toil ExtractNextTargetFromQueue(TargetIndex ind)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			List<TargetPack> targetQueue = curJob.GetTargetQueue(ind);
			if (targetQueue != null && targetQueue.Count > 0)
			{
				Thing thing = targetQueue[0].Thing;
				targetQueue.RemoveAt(0);
				curJob.SetTarget(ind, thing);
			}
		};
		return toil;
	}

	public static Toil SetMaxNumToCarryFromNumToBring(TargetIndex ind)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			curJob.maxNumToCarry = curJob.numToBring[0];
			curJob.numToBring.RemoveAt(0);
			if (actor.carryHands.CarriedThing != null)
			{
				curJob.maxNumToCarry += actor.carryHands.CarriedThing.stackCount;
			}
			if (curJob.maxNumToCarry > 75)
			{
				Log.Error("Recipe demanded over 75 " + curJob.GetTarget(ind).Thing.def);
				curJob.maxNumToCarry = 75;
			}
		};
		return toil;
	}

	public static Toil SetTargetToOpenSquareOnTable(TargetIndex tableInd, TargetIndex carryItemInd, TargetIndex squareTargetInd)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			Thing thing = curJob.GetTarget(carryItemInd).Thing;
			Building_WorkTable building_WorkTable = (Building_WorkTable)curJob.GetTarget(tableInd).Thing;
			IntVec3 interactSquare = building_WorkTable.InteractionCell;
			IOrderedEnumerable<IntVec3> orderedEnumerable = from sq in GenAdj.CellsOccupiedBy(building_WorkTable)
				orderby (sq - interactSquare).LengthHorizontalSquared
				select sq;
			foreach (IntVec3 item in orderedEnumerable)
			{
				bool flag = false;
				foreach (Thing item2 in Find.ThingGrid.ThingsAt(item))
				{
					if (item2.def.category == EntityCategory.Item && item2.def != thing.def)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					curJob.SetTarget(squareTargetInd, item);
					return;
				}
			}
			curJob.SetTarget(squareTargetInd, building_WorkTable.Position);
		};
		return toil;
	}
}
