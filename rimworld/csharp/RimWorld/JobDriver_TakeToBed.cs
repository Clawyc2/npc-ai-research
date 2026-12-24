using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_TakeToBed : JobDriver
{
	protected Pawn Takee => (Pawn)base.CurJob.targetA.Thing;

	protected Building_Bed DropBed => (Building_Bed)base.CurJob.targetB.Thing;

	public JobDriver_TakeToBed(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		yield return Toils_Reserve.Reserve(TargetIndex.B, ReservationType.Use);
		yield return new Toil
		{
			initAction = delegate
			{
				if (Takee.ownership.ownedBed != DropBed && !DropBed.Medical)
				{
					Takee.ownership.ClaimBed(DropBed);
				}
			}
		};
		yield return ToilFailConditions.FailOn(condition: delegate
		{
			if (DropBed.Medical)
			{
				if (DropBed.CurSleeper != null && DropBed.CurSleeper != Takee)
				{
					return true;
				}
			}
			else if (DropBed.owner != Takee)
			{
				return true;
			}
			return false;
		}, f: Toils_Goto.GotoThing(TargetIndex.A, PathMode.ClosestTouch).FailOnDestroyedOrForbidden(TargetIndex.A).FailOnDestroyedOrForbidden(TargetIndex.B)).FailOn(() => base.CurJob.def == JobDefOf.Arrest && !Takee.CanBeArrested()).FailOn(() => !pawn.CanReach(DropBed, PathMode.OnSquare));
		yield return Toils_Haul.StartCarryThing(TargetIndex.A);
		yield return new Toil
		{
			initAction = delegate
			{
				if ((base.CurJob.def == JobDefOf.Arrest || base.CurJob.def == JobDefOf.Capture) && Takee.JailerFaction != Faction.OfColony)
				{
					Takee.SetJailerFaction(Faction.OfColony);
					Takee.inventory.container.RemoveAll((Thing t) => t.def == ThingDefOf.DoorKey);
				}
			}
		};
		yield return Toils_Goto.GotoThing(TargetIndex.B, PathMode.Touch).FailOnDestroyed(TargetIndex.A);
		yield return Toils_Reserve.Unreserve(TargetIndex.B, ReservationType.Use);
		yield return new Toil
		{
			initAction = delegate
			{
				IntVec3 position = DropBed.Position;
				pawn.carryHands.TryDropCarriedThing(position, ThingPlaceMode.Direct, out var _);
				if ((Takee.Incapacitated || (Takee.healthTracker.CanUseMedicalBed && DropBed.Medical)) && !DropBed.Destroyed && (DropBed.owner == Takee || (DropBed.Medical && DropBed.CurSleeper == null)))
				{
					Takee.jobs.Notify_TuckedIntoBed(DropBed);
				}
				if (Takee.IsPrisonerOfColony)
				{
					Find.ConceptTracker.TeachOpportunity(ConceptDefOf.PrisonerTab, Takee, OpportunityType.GoodToKnow);
				}
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}
