using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_EmergencyHeal : WorkGiver
{
	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.Pawn);

	public override PathMode PathMode => PathMode.OnSquare;

	public WorkGiver_EmergencyHeal(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (!(t is Pawn pawn2) || !pawn2.IsInBed() || !pawn2.healthTracker.CanApplyMedicine || !pawn2.healthTracker.NeedsImmediateTreatment || !pawn.CanReserve(pawn2, ReservationType.Heal))
		{
			return null;
		}
		Thing closestMedicine = HealWorkGiverUtility.GetClosestMedicine(pawn, pawn2);
		if (closestMedicine != null)
		{
			return new Job(JobDefOf.HealPatient, pawn2, closestMedicine);
		}
		return new Job(JobDefOf.HealPatient, pawn2);
	}
}
