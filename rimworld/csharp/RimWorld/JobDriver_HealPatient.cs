using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_HealPatient : JobDriver
{
	private const int BaseHealingDuration = 1000;

	protected Thing Medicine => base.CurJob.targetB.Thing;

	protected Pawn Deliveree => (Pawn)base.CurJob.targetA.Thing;

	public JobDriver_HealPatient(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedOrForbidden(TargetIndex.A);
		this.FailOn(delegate
		{
			if (!Deliveree.IsInBed())
			{
				return true;
			}
			return (!Deliveree.healthTracker.NeedsImmediateTreatment && (pawn.food.Food.Starving || pawn.rest.Rest.CurFatigueLevel == FatigueLevel.Exhausted)) ? true : false;
		});
		AddEndCondition(() => (!Deliveree.healthTracker.CanApplyMedicine) ? JobCondition.Succeeded : JobCondition.Ongoing);
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Heal);
		if (base.TargetThingB != null)
		{
			Toil reserveTargetB = Toils_Reserve.Reserve(TargetIndex.B, ReservationType.Total);
			yield return reserveTargetB;
			yield return Toils_Goto.GotoThing(TargetIndex.B, PathMode.ClosestTouch).FailOnForbidden(TargetIndex.B);
			yield return Toils_Heal.PickupMedicine(TargetIndex.B, Deliveree);
			yield return Toils_Haul.CheckForGetOpportunityDuplicate(reserveTargetB, TargetIndex.B);
		}
		Toil gotoToil = Toils_Goto.GotoThing(TargetIndex.A, PathMode.Touch);
		yield return gotoToil;
		int duration = (int)(1f / SkillNeedDef.Named("HealingSpeed").FactorFor(pawn) * 1000f);
		yield return Toils_General.Wait(duration);
		yield return Toils_Heal.ApplyMedicine(Deliveree);
		yield return Toils_Jump.Jump(gotoToil);
	}
}
