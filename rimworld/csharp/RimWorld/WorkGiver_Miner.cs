using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_Miner : WorkGiver
{
	public override IEnumerable<Thing> PotentialWorkThingsGlobal
	{
		get
		{
			foreach (Designation des in Find.DesignationManager.DesignationsOfDef(DesignationDefOf.Mine))
			{
				bool mayBeAccessible = false;
				for (int i = 0; i < 4; i++)
				{
					IntVec3 c = des.target.Loc + GenAdj.CardinalDirections[i];
					if (c.InBounds() && c.Walkable())
					{
						mayBeAccessible = true;
						break;
					}
				}
				if (mayBeAccessible)
				{
					Thing j = MineUtility.MineableInCell(des.target.Loc);
					if (j != null)
					{
						yield return j;
					}
				}
			}
		}
	}

	public override PathMode PathMode => PathMode.Touch;

	public WorkGiver_Miner(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (!t.def.mineable)
		{
			return null;
		}
		if (Find.DesignationManager.DesignationAt(t.Position, DesignationDefOf.Mine) == null)
		{
			return null;
		}
		if (!pawn.CanReserve(t, ReservationType.Total))
		{
			return null;
		}
		bool flag = false;
		for (int i = 0; i < 8; i++)
		{
			IntVec3 intVec = t.Position + GenAdj.AdjacentSquares[i];
			if (intVec.InBounds() && intVec.Standable())
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			for (int j = 0; j < 8; j++)
			{
				IntVec3 intVec2 = t.Position + GenAdj.AdjacentSquares[j];
				if (intVec2.InBounds() && intVec2.Walkable() && !intVec2.Standable())
				{
					Thing firstHaulable = intVec2.GetFirstHaulable();
					if (firstHaulable != null && firstHaulable.def.passability == Traversability.PassThroughOnly)
					{
						return GenHaulAI.HaulAsideJobFor(pawn, firstHaulable);
					}
				}
			}
			return null;
		}
		return new Job(JobDefOf.Mine, new TargetPack(t));
	}
}
