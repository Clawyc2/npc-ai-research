using System.Collections.Generic;

namespace Verse;

public class RegionGrid
{
	private const int CleanSquaresPerFrame = 16;

	private Region[] regionGrid = new Region[CellIndices.NumGridCells];

	private int curCleanIndex;

	public HashSet<Region> drawnRegions = new HashSet<Region>();

	public IEnumerable<Region> AllRegions
	{
		get
		{
			HashSet<Region> yieldedRegions = new HashSet<Region>();
			int count = CellIndices.NumGridCells;
			for (int i = 0; i < count; i++)
			{
				if (regionGrid[i] != null && !yieldedRegions.Contains(regionGrid[i]))
				{
					yield return regionGrid[i];
					yieldedRegions.Add(regionGrid[i]);
				}
			}
		}
	}

	public Region GetValidRegionAt(IntVec3 loc)
	{
		Region region = regionGrid[CellIndices.CellToIndex(loc)];
		if (region != null && region.valid)
		{
			return region;
		}
		return null;
	}

	public Region GetRegionAt_InvalidAllowed(IntVec3 loc)
	{
		return regionGrid[CellIndices.CellToIndex(loc)];
	}

	public void SetRegionAt(IntVec3 loc, Region reg)
	{
		regionGrid[CellIndices.CellToIndex(loc)] = reg;
	}

	public void UpdateClean()
	{
		if (curCleanIndex >= regionGrid.Length - 16)
		{
			curCleanIndex = 0;
		}
		for (int i = 0; i < 16; i++)
		{
			Region region = regionGrid[curCleanIndex];
			if (region != null && !region.valid)
			{
				regionGrid[curCleanIndex] = null;
			}
			curCleanIndex++;
		}
	}

	public void DebugDraw()
	{
		if (DebugDrawSettings.drawRegionTraversal)
		{
			IntRect currentViewRect = Find.CameraMap.CurrentViewRect;
			currentViewRect.ClipInsideMap();
			foreach (IntVec3 item in currentViewRect)
			{
				Region validRegionAt = GetValidRegionAt(item);
				if (validRegionAt != null && !drawnRegions.Contains(validRegionAt))
				{
					validRegionAt.DebugDraw();
					drawnRegions.Add(validRegionAt);
				}
			}
			drawnRegions.Clear();
		}
		IntVec3 intVec = Gen.MouseWorldCell();
		if (intVec.InBounds())
		{
			if (DebugDrawSettings.drawRooms)
			{
				RoomQuery.RoomAt(intVec)?.DebugDraw();
			}
			if (DebugDrawSettings.drawRegions || DebugDrawSettings.drawRegionLinks)
			{
				GetRegionAt_InvalidAllowed(intVec)?.DebugDrawMouseover();
			}
		}
	}
}
