using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_ConstructDeliverResourcesToFrames : WorkGiver_ConstructDeliverResources
{
	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.BuildingArtificial);

	public WorkGiver_ConstructDeliverResourcesToFrames(WorkGiverDef giverDef)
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
			return ResourceDeliverJobFor(pawn, frame);
		}
		return null;
	}
}
