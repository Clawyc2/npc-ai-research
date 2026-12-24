using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_PlantsCut : WorkGiver
{
	public override IEnumerable<Thing> PotentialWorkThingsGlobal
	{
		get
		{
			IEnumerable<Designation> plantEnum = Find.DesignationManager.allDesignations.Where((Designation des) => des.def == DesignationDefOf.CutPlant || des.def == DesignationDefOf.HarvestPlant);
			foreach (Designation plantDes in plantEnum)
			{
				yield return plantDes.target.Thing;
			}
		}
	}

	public override PathMode PathMode => PathMode.Touch;

	public WorkGiver_PlantsCut(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (t.def.category != EntityCategory.Plant)
		{
			return null;
		}
		if (!pawn.CanReserve(t, ReservationType.Total))
		{
			return null;
		}
		foreach (Designation item in Find.DesignationManager.AllDesignationsOn(t))
		{
			if (item.def == DesignationDefOf.HarvestPlant)
			{
				if (item.def == DesignationDefOf.HarvestPlant && !((Plant)t).HarvestableNow)
				{
					return null;
				}
				return new Job(JobDefOf.Harvest, t);
			}
			if (item.def == DesignationDefOf.CutPlant)
			{
				return new Job(JobDefOf.CutPlant, t);
			}
		}
		return null;
	}
}
