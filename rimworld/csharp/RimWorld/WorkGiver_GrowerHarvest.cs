using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_GrowerHarvest : WorkGiver
{
	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.CultivatedPlant);

	public override PathMode PathMode => PathMode.Touch;

	public WorkGiver_GrowerHarvest(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (!(t is Plant plant))
		{
			return null;
		}
		if (plant.def.plant.Harvestable && plant.LifeStage == PlantLifeStage.Mature && pawn.CanReserve(plant, ReservationType.Total))
		{
			bool flag = false;
			Zone zone = Find.ZoneManager.ZoneAt(plant.Position);
			if (zone != null && zone is Zone_Growing)
			{
				flag = true;
			}
			else
			{
				Building building = Find.BuildingGrid.BuildingAt(plant.Position);
				if (building != null && building is Building_PlantGrower)
				{
					flag = true;
				}
			}
			if (flag)
			{
				return new Job(JobDefOf.Harvest, new TargetPack(plant));
			}
		}
		return null;
	}
}
