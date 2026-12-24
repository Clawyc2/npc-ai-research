using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_BeatFire : JobDriver
{
	protected Fire TargetFire => (Fire)base.CurJob.targetA.Thing;

	public JobDriver_BeatFire(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		Toil approach = new Toil
		{
			initAction = delegate
			{
				pawn.Reserve(TargetFire, ReservationType.Total);
				pawn.pather.StartPath(TargetFire, PathMode.Touch);
			}
		};
		approach.FailOnDespawned(TargetIndex.A);
		approach.defaultCompleteMode = ToilCompleteMode.PatherArrival;
		yield return approach;
		Toil beat = new Toil
		{
			tickAction = delegate
			{
				pawn.natives.TryBeatFire(TargetFire);
				if (TargetFire.Destroyed)
				{
					pawn.jobs.EndCurrentJob(JobCondition.Succeeded);
				}
			}
		};
		beat.FailOnDespawned(TargetIndex.A);
		beat.defaultCompleteMode = ToilCompleteMode.Never;
		yield return beat;
	}
}
