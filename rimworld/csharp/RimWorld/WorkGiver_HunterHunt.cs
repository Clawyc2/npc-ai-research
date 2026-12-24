using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_HunterHunt : WorkGiver
{
	public override IEnumerable<Thing> PotentialWorkThingsGlobal
	{
		get
		{
			foreach (Designation des in Find.DesignationManager.DesignationsOfDef(DesignationDefOf.Hunt))
			{
				yield return des.target.Thing;
			}
		}
	}

	public override PathMode PathMode => PathMode.OnSquare;

	public WorkGiver_HunterHunt(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (!(t is Pawn pawn2) || !pawn2.RaceProps.IsAnimal)
		{
			return null;
		}
		if (!pawn.CanReserve(t, ReservationType.Total))
		{
			return null;
		}
		if (Find.DesignationManager.DesignationOn(t, DesignationDefOf.Hunt) == null)
		{
			return null;
		}
		return new Job(JobDefOf.Hunt, pawn2);
	}
}
