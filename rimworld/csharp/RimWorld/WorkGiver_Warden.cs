using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_Warden : WorkGiver
{
	private const int PrisonerBeatingNumAttacks = 5;

	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.Pawn);

	public override PathMode PathMode => PathMode.OnSquare;

	public WorkGiver_Warden(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (!(t is Pawn pawn2) || !pawn2.IsPrisonerOfColony || pawn2.holder != null || pawn2.MindState.Sanity == SanityState.Psychotic)
		{
			return null;
		}
		if (!pawn2.Incapacitated && pawn.CanReserve(pawn2, ReservationType.Total) && (!pawn2.healthTracker.CanUseMedicalBed || !pawn2.IsInBed() || !pawn2.CurrentBed().Medical))
		{
			bool flag = pawn2.ownership.ownedBed != null && RoomQuery.RoomAt(pawn2.ownership.ownedBed.Position) != RoomQuery.RoomAt(pawn2.Position);
			bool flag2 = false;
			if (!flag)
			{
				Room room = pawn2.GetRoom();
				if (room != null)
				{
					foreach (Building_Bed containedBed in room.ContainedBeds)
					{
						if (containedBed.ForPrisoners && (containedBed.owner == null || containedBed.owner == pawn2) && (containedBed.CurSleeper == null || containedBed.CurSleeper == pawn2) && !containedBed.Medical)
						{
							flag2 = true;
							break;
						}
					}
				}
			}
			if (flag || !flag2)
			{
				Building_Bed building_Bed = RestUtility.FindBedFor(pawn2, pawn, sleeperWillBePrisoner: true, checkSocialProperness: false);
				if (building_Bed != null)
				{
					Job job = new Job(JobDefOf.EscortPrisonerToBed, pawn2, building_Bed);
					job.maxNumToCarry = 1;
					return job;
				}
			}
		}
		if (pawn2.Incapacitated && !pawn2.IsInBed() && pawn.CanReserve(pawn2, ReservationType.Total))
		{
			Thing thing = RestUtility.FindBedFor(pawn2, pawn, sleeperWillBePrisoner: true, checkSocialProperness: true);
			if (thing != null && pawn2.CanReserve(thing, ReservationType.Total))
			{
				Job job2 = new Job(JobDefOf.TakeWoundedPrisonerToBed, pawn2, thing);
				job2.maxNumToCarry = 1;
				return job2;
			}
		}
		if (pawn2.prisoner.getsFood && pawn2.food.Food.ShouldTrySatisfy)
		{
			Thing thing2 = FoodUtility.BestFoodSourceFor(pawn, pawn2);
			if (thing2 != null)
			{
				if (pawn2.Incapacitated || (pawn2.IsInBed() && pawn2.CurrentBed().Medical))
				{
					if (pawn.CanReserve(pawn2, ReservationType.Feed))
					{
						return new Job(JobDefOf.FeedPatient, thing2, pawn2);
					}
				}
				else
				{
					bool flag3 = false;
					if (pawn2.carryHands.CarriedThing != null && FoodUtility.NutritionAvailableFromFor(pawn2.carryHands.CarriedThing, pawn2) > 0f)
					{
						flag3 = true;
					}
					if (!flag3)
					{
						float num = 0f;
						float num2 = 0f;
						Room room2 = RoomQuery.RoomAt(pawn2.Position);
						if (room2 != null)
						{
							foreach (Thing allContainedThing in room2.AllContainedThings)
							{
								float num3 = FoodUtility.NutritionAvailableFromFor(allContainedThing, pawn2);
								num2 += num3;
								if (allContainedThing is Pawn pawn3 && pawn3.IsPrisonerOfColony && pawn3.food.Food.ShouldTrySatisfy && (pawn3.carryHands.CarriedThing == null || !pawn3.RaceProps.CanEat(pawn3.carryHands.CarriedThing)))
								{
									num += pawn3.food.NutritionWanted;
								}
							}
						}
						if (num2 >= num - 50f)
						{
							flag3 = true;
						}
					}
					if (!flag3 && pawn.CanReserve(t, ReservationType.Feed))
					{
						Job job3 = new Job(JobDefOf.DeliverFood, thing2, pawn2);
						job3.targetC = RCellFinder.SpotToEatStandingNear(pawn2.Position);
						return job3;
					}
				}
			}
		}
		if (pawn2.prisoner.ScheduledForInteraction && pawn.CanReserve(t, ReservationType.Interpersonal))
		{
			PrisonerInteractionMode interactionMode = pawn2.prisoner.interactionMode;
			bool flag4 = interactionMode == PrisonerInteractionMode.FriendlyChat && pawn2.Sleeping();
			if ((interactionMode == PrisonerInteractionMode.Execution || !pawn2.Incapacitated) && !flag4)
			{
				switch (pawn2.prisoner.interactionMode)
				{
				case PrisonerInteractionMode.FriendlyChat:
					return new Job(JobDefOf.PrisonerFriendlyChat, t);
				case PrisonerInteractionMode.Execution:
					return new Job(JobDefOf.PrisonerExecution, t);
				default:
					Log.Error("Work warden failed to give prisoner job.");
					return null;
				}
			}
		}
		return null;
	}
}
