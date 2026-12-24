using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_Heal : WorkGiver
{
	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.Pawn);

	public override PathMode PathMode => PathMode.OnSquare;

	public WorkGiver_Heal(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (!(t is Pawn pawn2) || !pawn2.IsInBed() || !pawn2.healthTracker.CanApplyMedicine || pawn.food.Food.Starving || pawn.rest.Rest.CurFatigueLevel == FatigueLevel.Exhausted || !pawn.CanReserve(pawn2, ReservationType.Heal))
		{
			return null;
		}
		Thing thing = null;
		if (pawn2.healthTracker.MedicineCountToFullyHeal > 0 && (!pawn2.IsPrisonerOfColony || pawn2.prisoner.getsMedicine))
		{
			thing = HealWorkGiverUtility.GetClosestMedicine(pawn, pawn2);
		}
		if (thing != null)
		{
			return new Job(JobDefOf.HealPatient, pawn2, thing);
		}
		return new Job(JobDefOf.HealPatient, pawn2);
	}
}
