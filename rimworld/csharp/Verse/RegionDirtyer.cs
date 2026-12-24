using System.Collections.Generic;

namespace Verse;

public static class RegionDirtyer
{
	private static List<IntVec3> dirtyCells = new List<IntVec3>();

	public static bool SomethingIsDirty => dirtyCells.Count > 0;

	public static IEnumerable<IntVec3> DirtyCells => dirtyCells;

	public static void SetAllClean()
	{
		dirtyCells.Clear();
	}

	public static void SetDirtyDirect(IntVec3 c)
	{
		dirtyCells.Add(c);
	}

	public static void Notify_BarrierSpawned(Thing newBarrier)
	{
		foreach (IntVec3 item in newBarrier.AdjacentSquares8WayAndInside())
		{
			if (item.InBounds())
			{
				Region validRegionAt = Find.RegionGrid.GetValidRegionAt(item);
				if (validRegionAt != null)
				{
					DirtyRegion(validRegionAt);
				}
			}
		}
	}

	public static void Notify_BarrierDespawned(Thing oldBarrier)
	{
		Region validRegionAt = Find.RegionGrid.GetValidRegionAt(oldBarrier.Position);
		if (validRegionAt != null)
		{
			DirtyRegion(validRegionAt);
		}
		foreach (IntVec3 item in GenAdj.AdjacentSquares8Way(oldBarrier))
		{
			if (item.InBounds())
			{
				Region validRegionAt2 = Find.RegionGrid.GetValidRegionAt(item);
				if (validRegionAt2 != null)
				{
					DirtyRegion(validRegionAt2);
				}
			}
		}
		if (oldBarrier.def.size.x == 1 && oldBarrier.def.size.z == 1)
		{
			dirtyCells.Add(oldBarrier.Position);
			return;
		}
		foreach (IntVec3 item2 in GenAdj.CellsOccupiedBy(oldBarrier))
		{
			dirtyCells.Add(item2);
		}
	}

	public static void DirtyRegion(Region reg)
	{
		reg.valid = false;
		reg.Room = null;
		for (int i = 0; i < reg.links.Count; i++)
		{
			reg.links[i].Deregister(reg);
		}
		foreach (IntVec3 cell in reg.Cells)
		{
			dirtyCells.Add(cell);
			if (DebugDrawSettings.drawRegionDirties)
			{
				Find.DebugDrawer.FlashCell(cell);
			}
		}
	}
}
