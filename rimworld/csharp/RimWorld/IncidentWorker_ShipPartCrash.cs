using System;
using System.Linq;
using Verse;

namespace RimWorld;

internal class IncidentWorker_ShipPartCrash : IncidentWorker
{
	private const float ShipPointsFactor = 0.9f;

	private const int IncidentMinimumPoints = 300;

	public override bool StorytellerCanUseNow()
	{
		if (Find.ListerThings.ThingsOfDef(ThingDefOf.CrashedShipPart).Any())
		{
			return false;
		}
		if (Find.MapConditionManager.ConditionIsActive(MapConditionDefOf.PsychicDrone))
		{
			return false;
		}
		return true;
	}

	public override bool TryExecute(IncidentParms parms)
	{
		Predicate<IntVec3> validator = delegate(IntVec3 c)
		{
			if (c.Fogged())
			{
				return false;
			}
			foreach (IntVec3 item in GenAdj.CellsOccupiedBy(c, IntRot.north, ThingDefOf.CrashedShipPart.size))
			{
				if (!item.Standable())
				{
					return false;
				}
				if (Find.RoofGrid.Roofed(item))
				{
					return false;
				}
			}
			return c.CanReachColony() ? true : false;
		};
		if (!GenCellFinder.TryFindRandomNotEdgeCellWith(14, validator, out var loc))
		{
			return false;
		}
		GenExplosion.DoExplosion(loc, 3f, DamageTypeDefOf.Flame, null);
		string text = "SpaceshipPartCrash".Translate();
		Find.History.AddGameEvent(text, GameEventType.BadNonUrgent, sendLetter: true, loc, string.Empty);
		Building_PsychicEmanator building_PsychicEmanator = (Building_PsychicEmanator)GenSpawn.Spawn(ThingDefOf.CrashedShipPart, loc);
		building_PsychicEmanator.SetFactionDirect(Faction.OfMechanoids);
		building_PsychicEmanator.pointsLeft = parms.threatPoints * 0.9f;
		if (building_PsychicEmanator.pointsLeft < 300f)
		{
			building_PsychicEmanator.pointsLeft = 300f;
		}
		Find.CameraMap.shaker.DoShake(1f);
		return true;
	}
}
