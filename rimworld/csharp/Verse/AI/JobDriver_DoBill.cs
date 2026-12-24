using System.Collections.Generic;
using RimWorld;

namespace Verse.AI;

public class JobDriver_DoBill : JobDriver
{
	private const TargetIndex TableInd = TargetIndex.A;

	private const TargetIndex IngredientInd = TargetIndex.B;

	private const TargetIndex OpenTableSquareInd = TargetIndex.C;

	public JobDriver_DoBill(Pawn pawn)
		: base(pawn)
	{
	}

	public override string GetReport()
	{
		return pawn.jobs.curJob.reportString;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedOrForbidden(TargetIndex.A);
		this.FailOnBurningImmobile(TargetIndex.A);
		this.FailOn(delegate
		{
			if (pawn.jobs.curJob.GetTarget(TargetIndex.A).Thing is Building_WorkTable building_WorkTable)
			{
				if (pawn.jobs.curJob.bill.deleted)
				{
					return true;
				}
				if (!building_WorkTable.UsableNow)
				{
					return true;
				}
			}
			return false;
		});
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Use);
		yield return Toils_Reserve.ReserveQueue(TargetIndex.B, ReservationType.Total);
		Toil extract = Toils_JobTransforms.ExtractNextTargetFromQueue(TargetIndex.B);
		yield return extract;
		Toil getToHaulTarget = Toils_Goto.GotoThing(TargetIndex.B, PathMode.ClosestTouch).FailOnDespawned(TargetIndex.B);
		yield return getToHaulTarget;
		yield return Toils_JobTransforms.SetMaxNumToCarryFromNumToBring(TargetIndex.B);
		yield return Toils_Haul.StartCarryThing(TargetIndex.B);
		yield return Toils_Haul.JumpWithNextTargetInQueue(getToHaulTarget, TargetIndex.B);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.InteractionSquare).FailOnDestroyed(TargetIndex.B);
		yield return Toils_JobTransforms.SetTargetToOpenSquareOnTable(TargetIndex.A, TargetIndex.B, TargetIndex.C);
		yield return Toils_Haul.PlaceHauledThingInSquare(TargetIndex.C);
		yield return Toils_Jump.JumpIfHaveTargetInQueue(TargetIndex.B, extract);
		yield return Toils_Recipe.DoRecipeWork().FailOnDespawnedOrForbiddenPlacedTargets();
		yield return Toils_Recipe.FinishRecipeAndStartStoringProduct();
		yield return Toils_Reserve.Reserve(TargetIndex.B, ReservationType.Store);
		Toil carryToCell = Toils_Haul.CarryHauledThingToCell(TargetIndex.B);
		yield return carryToCell;
		yield return Toils_Haul.PlaceHauledThingInSquare(TargetIndex.B, carryToCell);
		yield return new Toil
		{
			initAction = delegate
			{
				Toil recount;
				if (recount.actor.jobs.curJob.bill.repeatMode == BillRepeatMode.TargetCount)
				{
					Find.ResourceCounter.UpdateResourceCounts();
				}
			}
		};
	}
}
