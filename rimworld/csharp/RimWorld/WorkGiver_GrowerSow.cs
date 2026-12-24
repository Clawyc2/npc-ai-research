using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_GrowerSow : WorkGiver
{
	public override IEnumerable<IntVec3> PotentialWorkLocsGlobal
	{
		get
		{
			foreach (Building_PlantGrower b in Find.ListerBuildings.AllBuildingsColonistOfClass<Building_PlantGrower>())
			{
				if (b.IsForbidden(Faction.OfColony))
				{
					continue;
				}
				foreach (IntVec3 item in GenAdj.CellsOccupiedBy(b))
				{
					yield return item;
				}
			}
			foreach (Zone_Growing growZone in Find.ZoneManager.ZonesOfType<Zone_Growing>())
			{
				for (int i = 0; i < growZone.cells.Count; i++)
				{
					yield return growZone.cells[i];
				}
			}
		}
	}

	public override PathMode PathMode => PathMode.ClosestTouch;

	public WorkGiver_GrowerSow(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobOn(Pawn pawn, IntVec3 sq)
	{
		ThingDef thingDef = PlantDeftoSowAt(sq);
		if (thingDef == null)
		{
			return null;
		}
		if (!pawn.CanReach(sq, PathMode.Touch))
		{
			return null;
		}
		if (thingDef.plant.sowRequireWalkableAdjacent)
		{
			for (int i = 0; i < 8; i++)
			{
				if (!(sq + GenAdj.AdjacentSquares[i]).Walkable())
				{
					return null;
				}
			}
		}
		List<Thing> list = Find.ThingGrid.ThingsListAt(sq);
		for (int j = 0; j < list.Count; j++)
		{
			Thing thing = list[j];
			if (thing.def == thingDef)
			{
				return null;
			}
			if (thing.def.BlockPlanting && pawn.CanReserve(thing, ReservationType.Total))
			{
				if (thing.def.category == EntityCategory.Plant && thing.def != thingDef)
				{
					return new Job(JobDefOf.CutPlant, thing);
				}
				return GenHaulAI.HaulAsideJobFor(pawn, thing);
			}
		}
		if (pawn.CanReserve(sq, ReservationType.Sow) && thingDef.CanPlantAt(sq))
		{
			Job job = new Job(JobDefOf.Sow, sq);
			job.plantDefToSow = thingDef;
			return job;
		}
		return null;
	}

	private ThingDef PlantDeftoSowAt(IntVec3 sq)
	{
		PlantToGrowSettable plantToGrowSettable = Find.BuildingGrid.BuildingAt(sq) as PlantToGrowSettable;
		if (plantToGrowSettable == null)
		{
			plantToGrowSettable = Find.ZoneManager.ZoneAt(sq) as PlantToGrowSettable;
		}
		if (plantToGrowSettable != null && plantToGrowSettable.ShouldSowNow())
		{
			return plantToGrowSettable.GetPlantDefToGrow();
		}
		return null;
	}
}
