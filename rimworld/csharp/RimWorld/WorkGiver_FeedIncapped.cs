using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_FeedIncapped : WorkGiver
{
	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.Pawn);

	public override PathMode PathMode => PathMode.Touch;

	public WorkGiver_FeedIncapped(WorkGiverDef def)
		: base(def)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (!(t is Pawn pawn2))
		{
			return null;
		}
		if (pawn2.Faction != Faction.OfColony && !pawn2.IsPrisonerOfColony)
		{
			return null;
		}
		if (pawn2.IsPrisonerOfColony && !pawn2.prisoner.getsFood)
		{
			return null;
		}
		if (!pawn.CanReserve(t, ReservationType.Feed))
		{
			return null;
		}
		Pawn pawn3 = (Pawn)t;
		if (!pawn3.food.Food.ShouldTrySatisfy)
		{
			return null;
		}
		if (!pawn3.Incapacitated)
		{
			if (!pawn3.IsInBed() || !pawn3.CurrentBed().Medical)
			{
				return null;
			}
		}
		else if (!pawn3.IsInBed())
		{
			return null;
		}
		Thing thing = FoodUtility.BestFoodSourceFor(pawn, pawn3);
		if (thing != null)
		{
			Job job = new Job(JobDefOf.FeedPatient);
			job.targetA = new TargetPack(thing);
			job.targetB = new TargetPack(pawn3);
			return job;
		}
		return null;
	}
}
