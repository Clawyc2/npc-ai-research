using System;
using System.Collections.Generic;
using RimWorld;

namespace Verse.AI;

public class JobDriver_HaulToStorageCell : JobDriver
{
	private const TargetIndex HaulableInd = TargetIndex.A;

	private const TargetIndex StoreCellInd = TargetIndex.B;

	public JobDriver_HaulToStorageCell(Pawn pawn)
		: base(pawn)
	{
	}

	public override string GetReport()
	{
		IntVec3 loc = pawn.jobs.curJob.targetB.Loc;
		Thing thing = null;
		thing = ((pawn.carryHands.CarriedThing == null) ? base.TargetThingA : pawn.carryHands.CarriedThing);
		string text = null;
		SlotGroup slotGroup = loc.GetSlotGroup();
		if (slotGroup != null)
		{
			text = slotGroup.parent.SlotYielderLabel();
		}
		if (text != null)
		{
			return "ReportHaulingTo".Translate(thing.Label, text);
		}
		return "ReportHauling".Translate(thing.Label);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyed(TargetIndex.A);
		this.FailOnBurningImmobile(TargetIndex.B);
		if (!base.TargetThingA.IsForbidden(pawn.Faction))
		{
			this.FailOnForbidden(TargetIndex.A);
		}
		yield return Toils_Reserve.Reserve(TargetIndex.B, ReservationType.Store);
		Toil reserveTargetA = Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		yield return reserveTargetA;
		Toil toilGoto = null;
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.ClosestTouch).FailOn((Func<bool>)delegate
		{
			Pawn actor = toilGoto.actor;
			Job curJob = actor.jobs.curJob;
			if (curJob.haulMode == HaulMode.ToCellStorage)
			{
				Thing thing = curJob.GetTarget(TargetIndex.A).Thing;
				IntVec3 loc = actor.jobs.curJob.GetTarget(TargetIndex.B).Loc;
				if (!loc.IsValidStorageFor(thing))
				{
					return true;
				}
			}
			return false;
		});
		yield return Toils_Haul.StartCarryThing(TargetIndex.A);
		if (base.CurJob.haulOpportunisticDuplicates)
		{
			yield return Toils_Haul.CheckForGetOpportunityDuplicate(reserveTargetA);
		}
		Toil carryToSquare = Toils_Haul.CarryHauledThingToCell(TargetIndex.B);
		yield return carryToSquare;
		yield return Toils_Haul.PlaceHauledThingInSquare(TargetIndex.B, carryToSquare);
	}
}
