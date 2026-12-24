using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_Strip : JobDriver
{
	public JobDriver_Strip(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		Toil gotoThing = new Toil
		{
			initAction = delegate
			{
				pawn.pather.StartPath(base.TargetThingA, PathMode.ClosestTouch);
			},
			defaultCompleteMode = ToilCompleteMode.PatherArrival
		};
		gotoThing.FailOnDestroyedOrForbidden(TargetIndex.A);
		yield return gotoThing;
		yield return new Toil
		{
			initAction = delegate
			{
				if (base.CurJob.targetA.Thing is Strippable strippable)
				{
					strippable.Strip();
				}
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}
