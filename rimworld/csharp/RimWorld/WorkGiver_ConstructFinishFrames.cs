using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_ConstructFinishFrames : WorkGiver
{
	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.BuildingFrames);

	public WorkGiver_ConstructFinishFrames(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (t.Faction != pawn.Faction)
		{
			return null;
		}
		if (t is Frame frame)
		{
			if (!GenConstructUtility.CanConstruct(frame, pawn))
			{
				return null;
			}
			if (frame.NeededResources().Any())
			{
				return null;
			}
			return new Job(JobDefOf.FinishFrame, frame);
		}
		return null;
	}
}
