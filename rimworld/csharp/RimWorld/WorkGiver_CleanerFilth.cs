using Verse;
using Verse.AI;

namespace RimWorld;

internal class WorkGiver_CleanerFilth : WorkGiver
{
	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.Filth);

	public override PathMode PathMode => PathMode.OnSquare;

	public WorkGiver_CleanerFilth(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (t.def.category != EntityCategory.Filth)
		{
			return null;
		}
		if (!Find.HomeRegionGrid.Get(t.Position))
		{
			return null;
		}
		if (!pawn.CanReserve(t, ReservationType.Total))
		{
			return null;
		}
		return new Job(JobDefOf.Clean, t);
	}
}
