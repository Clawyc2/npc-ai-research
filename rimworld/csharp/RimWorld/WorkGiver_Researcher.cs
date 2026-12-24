using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_Researcher : WorkGiver
{
	public override ThingRequest PotentialWorkThingRequest
	{
		get
		{
			if (Find.ResearchManager.currentProj == null)
			{
				return ThingRequest.ForGroup(ThingRequestGroup.Nothing);
			}
			return ThingRequest.ForGroup(ThingRequestGroup.BuildingArtificial);
		}
	}

	public WorkGiver_Researcher(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (Find.ResearchManager.currentProj == null)
		{
			return null;
		}
		if (t.def.eType != EntityType.Building_ResearchBench)
		{
			return null;
		}
		if (!pawn.CanReserve(t, ReservationType.Use))
		{
			return null;
		}
		return new Job(JobDefOf.Research, new TargetPack(t));
	}
}
