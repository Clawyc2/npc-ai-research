using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_FoodEat : JobDriver
{
	private const TargetIndex DispenserInd = TargetIndex.A;

	private const TargetIndex FoodInd = TargetIndex.A;

	public JobDriver_FoodEat(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		if (base.TargetThingA is Building_NutrientPasteDispenser)
		{
			yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.InteractionSquare).FailOnDestroyedOrForbidden(TargetIndex.A);
			yield return Toils_Food.TakeMealFromDispenser(TargetIndex.A, pawn);
			yield return Toils_Food.CarryFoodToChewSpot().FailOnDestroyedOrForbidden(TargetIndex.A);
			yield return Toils_Food.PlaceFoodForEating(TargetIndex.A);
		}
		else
		{
			yield return new Toil
			{
				initAction = delegate
				{
					Toil resFood;
					Pawn actor = resFood.actor;
					Thing thing = resFood.actor.CurJob.GetTarget(TargetIndex.A).Thing;
					int num = actor.food.WillEatStackCountOf(thing.def);
					if (num >= thing.stackCount && !Find.Reservations.TryReserve(actor, actor.CurJob.GetTarget(TargetIndex.A), ReservationType.Total))
					{
						actor.jobs.EndCurrentJob(JobCondition.Incompletable);
					}
				},
				defaultCompleteMode = ToilCompleteMode.Instant
			};
			if (pawn.RaceProps.CanUseTechnology)
			{
				yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.ClosestTouch).FailOnDespawnedOrForbidden(TargetIndex.A);
				yield return Toils_Food.PickupFoodAsNeeded(TargetIndex.A, pawn);
				yield return Toils_Food.CarryFoodToChewSpot().FailOnDestroyedOrForbidden(TargetIndex.A);
				yield return Toils_Food.PlaceFoodForEating(TargetIndex.A);
			}
			else
			{
				yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.Touch);
			}
		}
		if (pawn.Faction != null)
		{
			yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		}
		float durationMultiplier = 3f - pawn.healthTracker.GetEfficiency(PawnActivity.Eating) * 2f;
		if (durationMultiplier < 0.3f)
		{
			durationMultiplier = 0.3f;
		}
		yield return Toils_Food.ChewFood(pawn, durationMultiplier).FailOnDespawnedOrForbidden(TargetIndex.A);
		yield return Toils_Food.FinishChewing(pawn);
	}
}
