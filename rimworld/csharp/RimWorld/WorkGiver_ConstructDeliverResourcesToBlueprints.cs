using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_ConstructDeliverResourcesToBlueprints : WorkGiver_ConstructDeliverResources
{
	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.Blueprint);

	public WorkGiver_ConstructDeliverResourcesToBlueprints(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (t.Faction != pawn.Faction)
		{
			return null;
		}
		if (t is Blueprint blueprint)
		{
			Thing thing = blueprint.BlockingHaulable();
			if (thing != null)
			{
				return GenHaulAI.HaulAsideJobFor(pawn, thing);
			}
			if (!GenConstructUtility.CanConstruct(blueprint, pawn))
			{
				return null;
			}
			Job job = ResourceDeliverJobFor(pawn, (Constructible)t);
			if (job != null)
			{
				return job;
			}
			Job job2 = NoCostFrameMakeJobFor(pawn, (Constructible)t);
			if (job2 != null)
			{
				return job2;
			}
		}
		return null;
	}

	private Job NoCostFrameMakeJobFor(Pawn pawn, Constructible c)
	{
		if (c is Blueprint && !c.NeededResources().Any())
		{
			Job job = new Job(JobDefOf.PlaceNoCostFrame);
			job.targetA = (Thing)c;
			return job;
		}
		return null;
	}
}
