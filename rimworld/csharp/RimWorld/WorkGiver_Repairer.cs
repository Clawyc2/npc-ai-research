using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_Repairer : WorkGiver
{
	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.BuildingArtificial);

	public override PathMode PathMode => PathMode.Touch;

	public WorkGiver_Repairer(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (!(t is Building building))
		{
			return null;
		}
		if (t.Faction != pawn.Faction)
		{
			return null;
		}
		if (pawn.Faction == Faction.OfColony && !Find.HomeRegionGrid.Get(t.Position))
		{
			return null;
		}
		if (!building.def.useStandardHealth || building.health == building.def.maxHealth)
		{
			return null;
		}
		if (!pawn.CanReserve(building, ReservationType.Total))
		{
			return null;
		}
		if (building.IsBurning())
		{
			return null;
		}
		return new Job(JobDefOf.Repair, new TargetPack(t));
	}
}
