using UnityEngine;

namespace Verse;

public class BuildingGrid
{
	public Building[] buildingGrid;

	public BuildingGrid()
	{
		buildingGrid = new Building[CellIndices.NumGridCells];
	}

	public Building BuildingAt(IntVec3 c)
	{
		return buildingGrid[CellIndices.CellToIndex(c)];
	}

	public void Register(Building building)
	{
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(building))
		{
			if (Debug.isDebugBuild && BuildingAt(item) != null && !BuildingAt(item).Destroyed)
			{
				Log.Error(string.Concat("Added building ", building.Label, " over building ", BuildingAt(item).Label, " at ", item, ". Destroying old blocker."));
				BuildingAt(item).Destroy();
				break;
			}
			buildingGrid[CellIndices.CellToIndex(item)] = building;
		}
	}

	public void DeRegister(Building building)
	{
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(building))
		{
			buildingGrid[CellIndices.CellToIndex(item)] = null;
		}
	}
}
