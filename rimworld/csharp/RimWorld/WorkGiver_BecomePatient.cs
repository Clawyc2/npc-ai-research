using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_BecomePatient : WorkGiver
{
	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.BuildingArtificial);

	public override PathMode PathMode => PathMode.OnSquare;

	public WorkGiver_BecomePatient(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (!(t is Building_Bed building_Bed) || pawn.IsInBed() || !building_Bed.Medical || building_Bed.ForPrisoners || building_Bed.CurSleeper != null || !pawn.healthTracker.CanApplyMedicine || !pawn.CanReserve(building_Bed, ReservationType.Use))
		{
			return null;
		}
		Job job = new Job(JobDefOf.Sleep, building_Bed);
		job.getOutOfMedBedIfTreated = true;
		return job;
	}
}
