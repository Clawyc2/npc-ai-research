namespace Verse.AI;

public static class Toils_Reserve
{
	public static Toil Reserve(TargetIndex ind, ReservationType rType)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			if (!Find.Reservations.TryReserve(toil.actor, toil.actor.jobs.curJob.GetTarget(ind), rType))
			{
				toil.actor.jobs.EndCurrentJob(JobCondition.Incompletable);
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		return toil;
	}

	public static Toil ReserveQueue(TargetIndex ind, ReservationType rType)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			foreach (TargetPack item in toil.actor.jobs.curJob.GetTargetQueue(ind))
			{
				if (!Find.Reservations.TryReserve(toil.actor, item, rType))
				{
					toil.actor.jobs.EndCurrentJob(JobCondition.Incompletable);
				}
			}
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		return toil;
	}

	public static Toil Unreserve(TargetIndex ind, ReservationType rType)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Find.Reservations.Release(toil.actor.jobs.curJob.GetTarget(ind), rType, toil.actor);
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		return toil;
	}
}
