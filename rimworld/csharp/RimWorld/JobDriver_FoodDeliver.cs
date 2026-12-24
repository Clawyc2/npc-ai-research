using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_FoodDeliver : JobDriver
{
	private Pawn Deliveree => (Pawn)base.CurJob.targetB.Thing;

	public JobDriver_FoodDeliver(Pawn pawn)
		: base(pawn)
	{
	}

	public override string GetReport()
	{
		return "Delivering food to " + Deliveree.Nickname + ".";
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(TargetIndex.B, ReservationType.Feed);
		if (base.TargetThingA is Building_NutrientPasteDispenser)
		{
			yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.InteractionSquare);
			yield return Toils_Food.TakeMealFromDispenser(TargetIndex.A, pawn);
		}
		else
		{
			yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
			yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.ClosestTouch);
			yield return Toils_Food.PickupFoodAsNeeded(TargetIndex.A, Deliveree);
		}
		Toil toil2 = new Toil
		{
			initAction = delegate
			{
				Pawn actor = toil2.actor;
				Job curJob = actor.jobs.curJob;
				actor.pather.StartPath(curJob.targetC, PathMode.OnSquare);
			},
			defaultCompleteMode = ToilCompleteMode.PatherArrival
		};
		toil2.FailOnDestroyedOrForbidden(TargetIndex.B);
		toil2.AddFailCondition(delegate
		{
			Pawn pawn = (Pawn)toil2.actor.jobs.curJob.targetB.Thing;
			if (pawn.Incapacitated)
			{
				return true;
			}
			if (!pawn.IsPrisonerOfColony)
			{
				return true;
			}
			return (!pawn.prisoner.getsFood) ? true : false;
		});
		yield return toil2;
		yield return new Toil
		{
			initAction = delegate
			{
				Toil toil;
				pawn.carryHands.TryDropCarriedThing(toil.actor.jobs.curJob.targetC.Loc, ThingPlaceMode.Direct, out var _);
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}
