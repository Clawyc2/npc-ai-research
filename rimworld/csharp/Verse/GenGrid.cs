using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse.AI;

namespace Verse;

public static class GenGrid
{
	public const int NoBuildEdgeWidth = 10;

	public static bool InNoBuildEdgeArea(this IntVec3 sq)
	{
		return sq.CloseToEdge(10);
	}

	public static bool CloseToEdge(this IntVec3 sq, int edgeDist)
	{
		return sq.x < edgeDist || sq.z < edgeDist || sq.x >= Find.Map.Size.x - edgeDist || sq.z >= Find.Map.Size.z - edgeDist;
	}

	public static bool OnEdge(this IntVec3 sq)
	{
		return sq.x == 0 || sq.x == Find.Map.Size.x - 1 || sq.z == 0 || sq.z == Find.Map.Size.z - 1;
	}

	public static bool InBounds(this IntVec3 sq)
	{
		return sq.x >= 0 && sq.z >= 0 && sq.x < Find.Map.Size.x && sq.z < Find.Map.Size.z;
	}

	public static bool InBounds(this Vector3 v)
	{
		return v.x >= 0f && v.z >= 0f && v.x < (float)Find.Map.Size.x && v.z < (float)Find.Map.Size.z;
	}

	public static bool Walkable(this IntVec3 loc)
	{
		return Find.PathGrid.Walkable(loc);
	}

	public static bool Standable(this IntVec3 loc)
	{
		if (!Find.PathGrid.Walkable(loc))
		{
			return false;
		}
		foreach (Thing item in Find.ThingGrid.ThingsAt(loc))
		{
			if (item.def.passability != 0)
			{
				return false;
			}
		}
		return true;
	}

	public static bool SupportsStructureType(this IntVec3 loc, TerrainAffordance surfaceType)
	{
		return loc.GetTerrain().affordances.Contains(surfaceType);
	}

	public static bool CanReachColony(this IntVec3 loc)
	{
		if (!Map.Initialized)
		{
			return loc.CanReach(MapGenerator.PlayerStartSpot, PathMode.OnSquare, RegionTraverseParameters.For(TraverseMode.PassDoors));
		}
		foreach (Thing item in Find.ListerPawns.ColonistsAndPrisoners.Cast<Thing>().Concat(Find.ListerBuildings.allBuildingsColonist.Cast<Thing>()))
		{
			if (loc.CanReach(item, PathMode.Touch, RegionTraverseParameters.For(TraverseMode.PassDoors)))
			{
				return true;
			}
		}
		return false;
	}

	public static bool CanBeSeenOver(this IntVec3 loc)
	{
		if (!loc.InBounds())
		{
			return false;
		}
		Building building = loc.GetBuilding();
		if (building != null && building.def.Fillage == FillCategory.Full)
		{
			return false;
		}
		return true;
	}

	public static bool CanBeSeenOverFast(this IntVec3 loc)
	{
		Building building = loc.GetBuilding();
		if (building != null && building.def.Fillage == FillCategory.Full)
		{
			return false;
		}
		return true;
	}

	public static bool HasItemSurface(this IntVec3 loc)
	{
		List<Thing> list = Find.ThingGrid.ThingsListAt(loc);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].def.itemSurface)
			{
				return true;
			}
		}
		return false;
	}
}
