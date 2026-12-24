using RimWorld;

namespace Verse.AI;

public static class Toils_Goto
{
	private const int TicksBetweenBreaks = 400;

	public static Toil GotoThing(TargetIndex ind, PathMode pathMode)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			actor.pather.StartPath(actor.jobs.curJob.GetTarget(ind), pathMode);
		};
		toil.defaultCompleteMode = ToilCompleteMode.PatherArrival;
		toil.FailOnDespawned(ind);
		return toil;
	}

	public static Toil GotoLoc(TargetIndex ind, PathMode pathMode)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			actor.pather.StartPath(actor.jobs.curJob.GetTarget(ind), pathMode);
		};
		toil.defaultCompleteMode = ToilCompleteMode.PatherArrival;
		return toil;
	}

	public static Toil GetOutOfBlueprint(bool onlyTarget, TargetIndex targetInd)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Thing thing = Find.ThingGrid.ThingAt(actor.Position, EntityType.Blueprint);
			if (thing == null)
			{
				actor.jobs.curDriver.BeginNextToil();
			}
			else
			{
				Job curJob = actor.jobs.curJob;
				if (onlyTarget)
				{
					Thing thing2 = curJob.GetTarget(targetInd).Thing as Blueprint;
					if (thing != thing2)
					{
						actor.jobs.curDriver.BeginNextToil();
						return;
					}
				}
				foreach (IntVec3 item in GenAdj.AdjacentSquares8Way(thing).InRandomOrder())
				{
					if (item.Standable())
					{
						actor.pather.StartPath(item, PathMode.OnSquare);
						return;
					}
				}
				foreach (IntVec3 item2 in GenAdj.AdjacentSquares8Way(thing).InRandomOrder())
				{
					if (item2.Walkable())
					{
						actor.pather.StartPath(item2, PathMode.OnSquare);
						return;
					}
				}
				actor.jobs.EndCurrentJob(JobCondition.Incompletable);
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.PatherArrival;
		return toil;
	}
}
