using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobGiver_WanderColony : JobGiver_Wander
{
	private static List<IntVec3> gatherSpots = new List<IntVec3>();

	public JobGiver_WanderColony()
	{
		wanderRadius = 7f;
		ticksBetweenWandersRange = new IntRange(125, 200);
		wanderDestValidator = (Pawn pawn, IntVec3 loc) => true;
	}

	protected override IntVec3 GetWanderRoot(Pawn pawn)
	{
		gatherSpots.Clear();
		for (int i = 0; i < GatherSpotLister.activeSpots.Count; i++)
		{
			IntVec3 position = GatherSpotLister.activeSpots[i].parent.Position;
			if (pawn.CanReach(position, PathMode.Touch))
			{
				gatherSpots.Add(position);
			}
		}
		if (gatherSpots.Count > 0)
		{
			return gatherSpots.RandomListElement();
		}
		List<Building> allBuildingsColonist = Find.ListerBuildings.allBuildingsColonist;
		if (allBuildingsColonist.Count == 0)
		{
			return Find.ListerPawns.FreeColonists.RandomElement().Position;
		}
		int num = 0;
		IntVec3 intVec;
		while (true)
		{
			num++;
			if (num > 20)
			{
				return pawn.Position;
			}
			Building building = allBuildingsColonist.RandomListElement();
			if (!Find.HomeRegionGrid.Get(building.Position))
			{
				continue;
			}
			int num2 = 15 + num * 2;
			if (!((pawn.Position - building.Position).LengthHorizontalSquared > (float)(num2 * num2)))
			{
				intVec = GenAdj.AdjacentSquares8Way(building).ToList().RandomListElement();
				if (intVec.Standable() && pawn.CanReach(intVec, PathMode.OnSquare) && !intVec.IsInPrisonCell())
				{
					break;
				}
			}
		}
		return intVec;
	}
}
