using Verse;
using Verse.AI;

namespace RimWorld;

internal class WorkGiver_FightFires : WorkGiver
{
	private const int NearbyPawnRadius = 15;

	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForDef(ThingDefOf.Fire);

	public override PathMode PathMode => PathMode.Touch;

	public WorkGiver_FightFires(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (t.def.eType != EntityType.Fire)
		{
			return null;
		}
		if (((AttachableThing)t).parent is Pawn pawn2 && (pawn2.Faction == pawn.Faction || pawn2.JailerFaction == pawn.Faction || pawn2.JailerFaction == pawn.JailerFaction))
		{
			if (!Find.HomeRegionGrid.Get(t.Position) && Gen.ManhattanDistanceFlat(pawn.Position, pawn2.Position) > 15)
			{
				return null;
			}
		}
		else if (!Find.HomeRegionGrid.Get(t.Position))
		{
			return null;
		}
		if (!pawn.CanReserve(t, ReservationType.Total))
		{
			return null;
		}
		return new Job(JobDefOf.BeatFire, t);
	}
}
