using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public class WorkGiver_HaulGeneral : WorkGiver_Haul
{
	public override IEnumerable<Thing> PotentialWorkThingsGlobal
	{
		get
		{
			foreach (Thing item in Find.Map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableAlways))
			{
				yield return item;
			}
			IEnumerable<Thing> desHaulables = from d in Find.DesignationManager.allDesignations
				where d.def == DesignationDefOf.Haul && d.target.Thing.holder == null
				select d.target.Thing;
			foreach (Thing item2 in desHaulables)
			{
				yield return item2;
			}
			foreach (Zone_Stockpile stockpile in Find.ZoneManager.ZonesOfType<Zone_Stockpile>())
			{
				foreach (Thing t in stockpile.AllContainedThings)
				{
					if (!t.def.alwaysHaulable && t.def.EverHaulable && Find.DesignationManager.DesignationOn(t, DesignationDefOf.Haul) == null)
					{
						yield return t;
					}
				}
			}
		}
	}

	public override ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.HaulableEver);

	public WorkGiver_HaulGeneral(WorkGiverDef giverDef)
		: base(giverDef)
	{
	}

	public override Job StartingJobForOn(Pawn pawn, Thing t)
	{
		if (!GenHaulAI.PawnCanAutomaticallyHaul(pawn, t))
		{
			return null;
		}
		if (t.def.eType == EntityType.Corpse)
		{
			return null;
		}
		if (!t.def.alwaysHaulable && Find.DesignationManager.DesignationOn(t, DesignationDefOf.Haul) == null)
		{
			Zone zone = Find.ZoneManager.ZoneAt(t.Position);
			if (zone == null || !(zone is Zone_Stockpile))
			{
				return null;
			}
		}
		return GenHaulAI.HaulToStorageJob(pawn, t);
	}
}
