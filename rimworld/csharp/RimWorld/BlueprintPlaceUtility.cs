using System.Collections.Generic;
using Verse;

namespace RimWorld;

public static class BlueprintPlaceUtility
{
	private static List<IntVec3> occupiedCellsTemp = new List<IntVec3>();

	public static AcceptanceReport CanPlaceBlueprintAt(EntityDef ent, IntVec3 center, IntRot rot, bool godMode = false)
	{
		occupiedCellsTemp.Clear();
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(center, rot, ent.size))
		{
			occupiedCellsTemp.Add(item);
		}
		foreach (IntVec3 item2 in occupiedCellsTemp)
		{
			if (!item2.InBounds())
			{
				return new AcceptanceReport("OutOfBounds".Translate());
			}
			if (item2.InNoBuildEdgeArea())
			{
				return "TooCloseToMapEdge".Translate();
			}
		}
		if (center.Fogged())
		{
			return "CannotPlaceInUndiscovered".Translate();
		}
		if (ent.PlacementRestrictersInstantiated != null)
		{
			foreach (PlacementRestricter item3 in ent.PlacementRestrictersInstantiated)
			{
				AcceptanceReport result = item3.CanPlaceWithRestriction(ent, center, rot);
				if (!result.accepted)
				{
					return result;
				}
			}
		}
		if (ent.hasInteractionSquare)
		{
			IntVec3 intVec = Building.InteractionCellWhenAt(ent, center, rot);
			if (!intVec.Standable() || !intVec.InBounds())
			{
				return new AcceptanceReport("InteractionSpotBlocked".Translate());
			}
			foreach (Thing item4 in Find.ThingGrid.ThingsAt(intVec))
			{
				if (item4 is Blueprint blueprint && blueprint.def.entityDefToBuild.passability != 0)
				{
					return new AcceptanceReport("InteractionSpotWillBeBlocked".Translate());
				}
			}
		}
		if (ent.passability != 0)
		{
			foreach (IntVec3 item5 in GenAdj.AdjacentSquaresCardinal(center, rot, ent.size))
			{
				if (!item5.InBounds())
				{
					continue;
				}
				foreach (Thing item6 in Find.ThingGrid.ThingsAt(item5))
				{
					ThingDef thingDef = null;
					if (item6 is Blueprint blueprint2)
					{
						if (!(blueprint2.def.entityDefToBuild is ThingDef thingDef2))
						{
							continue;
						}
						thingDef = thingDef2;
					}
					else
					{
						thingDef = item6.def;
					}
					if (thingDef.hasInteractionSquare && occupiedCellsTemp.Contains(Building.InteractionCellWhenAt(thingDef, item6.Position, item6.rotation)))
					{
						return new AcceptanceReport("WouldBlockInteractionSpot".Translate(ent.label, thingDef.label));
					}
				}
			}
		}
		if (ent is TerrainDef terrainDef && Find.TerrainGrid.TerrainAt(center) == terrainDef)
		{
			return new AcceptanceReport("TerrainIsAlready".Translate(terrainDef));
		}
		foreach (Thing item7 in Find.ThingGrid.ThingsAt(center))
		{
			if (item7.Position == center && item7.rotation == rot)
			{
				if (item7.def == ent)
				{
					return new AcceptanceReport("IdenticalThingExists".Translate());
				}
				if (item7 is Blueprint blueprint3 && blueprint3.def.entityDefToBuild == ent)
				{
					return new AcceptanceReport("IdenticalBlueprintExists".Translate());
				}
			}
		}
		if (!ConstructionUtility.CanBuildOnTerrain(ent, center, rot))
		{
			return new AcceptanceReport("TerrainCannotSupport".Translate());
		}
		if (!godMode)
		{
			foreach (IntVec3 item8 in GenAdj.CellsOccupiedBy(center, rot, ent.size))
			{
				foreach (Thing item9 in Find.ThingGrid.ThingsAt(item8))
				{
					if (!GenSpawn.CanPlaceBlueprintOver(ent, item9.def))
					{
						return new AcceptanceReport("SpaceAlreadyOccupied".Translate());
					}
				}
			}
		}
		return AcceptanceReport.WasAccepted;
	}
}
