using RimWorld;

namespace Verse;

public class FogGrid : Saveable
{
	public bool[] fogGrid;

	public void ExposeData()
	{
		GridSaveUtility.ExposeBoolGrid(ref fogGrid, "fogGrid");
	}

	public void GenerateInitialFogGrid()
	{
		if (fogGrid == null)
		{
			fogGrid = new bool[CellIndices.NumGridCells];
		}
		foreach (IntVec3 allCell in Find.Map.AllCells)
		{
			fogGrid[CellIndices.CellToIndex(allCell)] = true;
		}
		FogFloodFiller.FloodUnfogQueue(MapGenerator.PlayerStartSpot);
	}

	public void Notify_FogBlockerDestroyed(IntVec3 loc)
	{
		if (!Map.Initialized)
		{
			return;
		}
		Unfog(loc);
		bool flag = false;
		foreach (IntVec3 item in loc.AdjacentSquares8WayInBounds())
		{
			if (item.Fogged())
			{
				Thing building = item.GetBuilding();
				if (building == null || !building.def.MakeFog)
				{
					flag = true;
					FogFloodFiller.FloodUnfogRecursive(item);
				}
				Unfog(item);
			}
		}
		if (flag)
		{
			Find.History.AddGameEvent("AreaRevealed".Translate(), GameEventType.Good, sendLetter: true, loc, string.Empty);
		}
	}

	public bool ShouldBeFogged(IntVec3 loc)
	{
		Thing building = loc.GetBuilding();
		if (building == null || !building.def.MakeFog)
		{
			return false;
		}
		foreach (IntVec3 item in loc.AdjacentSquares8WayInBounds())
		{
			Thing building2 = item.GetBuilding();
			if (building2 == null || !building2.def.MakeFog)
			{
				return false;
			}
		}
		return true;
	}

	public void Unfog(IntVec3 c)
	{
		int num = CellIndices.CellToIndex(c);
		if (fogGrid[num])
		{
			fogGrid[num] = false;
			if (Map.Initialized)
			{
				Find.Map.mapDrawer.MapChanged(c, MapChangeType.FogOfWar);
			}
			Designation designation = Find.DesignationManager.DesignationAt(c, DesignationDefOf.Mine);
			if (designation != null && MineUtility.MineableInCell(c) == null)
			{
				designation.Delete();
			}
		}
	}

	public bool IsFogged(IntVec3 c)
	{
		if (!DebugDrawSettings.drawFog)
		{
			return false;
		}
		if (!c.InBounds())
		{
			return false;
		}
		return fogGrid[CellIndices.CellToIndex(c)];
	}

	public void ClearAllFog()
	{
		for (int i = 0; i < Find.Map.Size.x; i++)
		{
			for (int j = 0; j < Find.Map.Size.z; j++)
			{
				Unfog(new IntVec3(i, 0, j));
			}
		}
	}
}
