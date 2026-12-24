using Verse;
using Verse.AI;

namespace RimWorld;

public abstract class WorkGiver_Haul : WorkGiver
{
	public WorkGiver_Haul(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (!GenHaulAI.PawnCanAutomaticallyHaul(pawn, t))
		{
			return null;
		}
		return GenHaulAI.HaulToStorageJob(pawn, t);
	}
}
