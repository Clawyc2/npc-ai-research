namespace Verse.AI;

public static class Toils_Combat
{
	public static Toil SetJobToUseToBestAttackVerb()
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			curJob.verbToUse = actor.BestAttackVerb;
		};
		return toil;
	}

	public static bool TryFindStandardCastPosition(Pawn caster, Thing target, Verb verb, out IntVec3 dest)
	{
		CastPositionRequest newReq = default(CastPositionRequest);
		newReq.caster = caster;
		newReq.target = target;
		newReq.verb = verb;
		newReq.maxRangeFromTarget = verb.verbProps.range;
		newReq.wantCoverFromTarget = false;
		return CastPositionFinder.TryFindCastPosition(newReq, out dest);
	}

	public static Toil GotoCastPosition(TargetIndex targetInd)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			if (!TryFindStandardCastPosition(toil.actor, curJob.GetTarget(targetInd).Thing, curJob.verbToUse, out var dest))
			{
				toil.actor.jobs.EndCurrentJob(JobCondition.Incompletable);
			}
			else
			{
				toil.actor.pather.StartPath(dest, PathMode.OnSquare);
			}
		};
		toil.FailOnDespawned(TargetIndex.A);
		toil.defaultCompleteMode = ToilCompleteMode.PatherArrival;
		return toil;
	}

	public static Toil CastVerb(TargetIndex targetInd)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			toil.actor.jobs.curJob.verbToUse.TryStartCastOn(toil.actor.jobs.curJob.GetTarget(targetInd));
		};
		toil.defaultCompleteMode = ToilCompleteMode.FinishedBusy;
		return toil;
	}
}
