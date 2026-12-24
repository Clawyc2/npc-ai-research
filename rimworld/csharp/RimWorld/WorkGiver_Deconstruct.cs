using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_Deconstruct : WorkGiver
{
	public override IEnumerable<Thing> PotentialWorkThingsGlobal
	{
		get
		{
			foreach (Designation des in Find.DesignationManager.DesignationsOfDef(DesignationDefOf.Deconstruct))
			{
				yield return des.target.Thing;
			}
		}
	}

	public override PathMode PathMode => PathMode.Touch;

	public WorkGiver_Deconstruct(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (t.Faction != pawn.Faction)
		{
			return null;
		}
		if (!pawn.CanReserve(t, ReservationType.Total))
		{
			return null;
		}
		if (Find.DesignationManager.DesignationOn(t, DesignationDefOf.Deconstruct) == null)
		{
			return null;
		}
		if (t is Building building)
		{
			return new Job(JobDefOf.Deconstruct, building);
		}
		return null;
	}
}
