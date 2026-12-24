using System.Collections.Generic;

namespace Verse.AI;

public class JobDriver_Equip : JobDriver
{
	public JobDriver_Equip(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		Toil gotoEquipment = new Toil
		{
			initAction = delegate
			{
				pawn.pather.StartPath(base.TargetThingA, PathMode.ClosestTouch);
			},
			defaultCompleteMode = ToilCompleteMode.PatherArrival
		};
		gotoEquipment.FailOnDestroyedOrForbidden(TargetIndex.A);
		yield return gotoEquipment;
		yield return new Toil
		{
			initAction = delegate
			{
				((Equipment)base.CurJob.targetA.Thing).TakenAndEquippedBy(pawn);
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}
