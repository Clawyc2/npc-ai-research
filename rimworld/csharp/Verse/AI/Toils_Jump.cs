using System.Collections.Generic;

namespace Verse.AI;

public static class Toils_Jump
{
	public static Toil Jump(Toil jumpToil)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			toil.actor.jobs.curDriver.JumpToToil(jumpToil);
		};
		return toil;
	}

	public static Toil JumpIfTargetDespawned(TargetIndex ind, Toil jumpToil)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			if (!toil.actor.jobs.curJob.GetTarget(ind).Thing.SpawnedInWorld)
			{
				toil.actor.jobs.curDriver.JumpToToil(jumpToil);
			}
		};
		return toil;
	}

	public static Toil JumpIfCannotHitTarget(TargetIndex ind, Toil jumpToil)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			if (!toil.actor.jobs.curJob.verbToUse.CanHitTarget(toil.actor.jobs.curJob.GetTarget(ind)))
			{
				toil.actor.jobs.curDriver.JumpToToil(jumpToil);
			}
		};
		return toil;
	}

	public static Toil JumpIfHaveTargetInQueue(TargetIndex ind, Toil jumpToil)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			List<TargetPack> targetQueue = curJob.GetTargetQueue(ind);
			if (targetQueue != null && targetQueue.Count > 0)
			{
				actor.jobs.curDriver.JumpToToil(jumpToil);
			}
		};
		return toil;
	}
}
