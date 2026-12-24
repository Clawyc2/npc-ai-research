using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_Wear : JobDriver
{
	public JobDriver_Wear(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		Toil gotoApparel = new Toil
		{
			initAction = delegate
			{
				pawn.pather.StartPath(base.TargetThingA, PathMode.ClosestTouch);
			},
			defaultCompleteMode = ToilCompleteMode.PatherArrival
		};
		gotoApparel.FailOnDestroyedOrForbidden(TargetIndex.A);
		yield return gotoApparel;
		yield return new Toil
		{
			initAction = delegate
			{
				pawn.apparel.SetApparel((Apparel)base.CurJob.targetA.Thing);
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}
