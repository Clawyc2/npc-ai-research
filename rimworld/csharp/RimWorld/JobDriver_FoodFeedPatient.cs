using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_FoodFeedPatient : JobDriver
{
	private const float FeedDurationMultiplier = 1.5f;

	protected Thing Food => base.CurJob.targetA.Thing;

	protected Pawn Deliveree => (Pawn)base.CurJob.targetB.Thing;

	public JobDriver_FoodFeedPatient(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedOrForbidden(TargetIndex.B);
		this.FailOn(delegate
		{
			if (!Deliveree.Incapacitated && (!Deliveree.IsInBed() || !Deliveree.CurrentBed().Medical))
			{
				return true;
			}
			return (Deliveree.IsPrisonerOfColony && !Deliveree.prisoner.getsFood) ? true : false;
		});
		yield return Toils_Reserve.Reserve(TargetIndex.B, ReservationType.Feed);
		if (base.TargetThingA is Building_NutrientPasteDispenser)
		{
			yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.InteractionSquare).FailOnForbidden(TargetIndex.A);
			yield return Toils_Food.TakeMealFromDispenser(TargetIndex.A, pawn);
		}
		else
		{
			yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
			yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.ClosestTouch).FailOnForbidden(TargetIndex.A);
			yield return Toils_Food.PickupFoodAsNeeded(TargetIndex.A, Deliveree);
		}
		yield return Toils_Goto.GotoThing(TargetIndex.B, PathMode.Touch);
		yield return Toils_Food.ChewFood(Deliveree, 1.5f);
		yield return Toils_Food.FinishChewing(Deliveree);
	}
}
