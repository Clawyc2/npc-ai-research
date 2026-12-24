using System.Collections.Generic;
using RimWorld;

namespace Verse.AI;

public class JobDriver_HaulToContainer : JobDriver
{
	public JobDriver_HaulToContainer(Pawn pawn)
		: base(pawn)
	{
	}

	public override string GetReport()
	{
		Thing thing = null;
		thing = ((pawn.carryHands.CarriedThing == null) ? base.TargetThingA : pawn.carryHands.CarriedThing);
		return "ReportHaulingTo".Translate(thing.Label, base.CurJob.targetB.Thing.LabelShort);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyed(TargetIndex.A);
		this.FailOnForbidden(TargetIndex.A);
		this.FailOnDestroyed(TargetIndex.B);
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		yield return Toils_Reserve.ReserveQueue(TargetIndex.A, ReservationType.Total);
		yield return Toils_Reserve.Reserve(TargetIndex.B, ReservationType.Total);
		yield return Toils_Reserve.ReserveQueue(TargetIndex.B, ReservationType.Total);
		Toil getToHaulTarget = Toils_Goto.GotoThing(TargetIndex.A, PathMode.ClosestTouch);
		yield return getToHaulTarget;
		yield return Toils_Haul.StartCarryThing(TargetIndex.A);
		yield return Toils_Haul.JumpWithNextTargetInQueue(getToHaulTarget, TargetIndex.A);
		Toil carryToContainer = Toils_Haul.CarryHauledThingToContainer();
		yield return carryToContainer;
		yield return Toils_Goto.GetOutOfBlueprint(onlyTarget: true, TargetIndex.B);
		yield return Toils_Construct.MakeFrameFromBlueprintIfNecessary(TargetIndex.B);
		yield return Toils_Haul.DepositHauledThingInContainer(TargetIndex.B);
		yield return Toils_Haul.JumpToCarryToNextContainerIfPossible(carryToContainer);
	}
}
