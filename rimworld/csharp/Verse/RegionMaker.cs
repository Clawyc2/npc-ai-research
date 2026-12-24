using System.Collections.Generic;
using RimWorld;

namespace Verse;

public static class RegionMaker
{
	private static Region newReg;

	private static int[] processedIndices = null;

	private static Queue<FloodFillRange> newClosedRanges = new Queue<FloodFillRange>(1000);

	private static int mapWidth;

	private static RegionGrid regionGrid;

	private static int[] leftEdgeOpenIDs;

	private static int[] rightEdgeOpenIDs;

	private static int[] bottomEdgeOpenIDs;

	private static int[] topEdgeOpenIDs;

	public static void Reinit()
	{
		processedIndices = null;
		newClosedRanges.Clear();
		regionGrid = null;
		leftEdgeOpenIDs = new int[Find.Map.Size.z];
		rightEdgeOpenIDs = new int[Find.Map.Size.z];
		bottomEdgeOpenIDs = new int[Find.Map.Size.x];
		topEdgeOpenIDs = new int[Find.Map.Size.x];
	}

	public static Region TryGenerateRegionFrom(IntVec3 root)
	{
		if (!root.Walkable())
		{
			return null;
		}
		regionGrid = Find.RegionGrid;
		Thing building = root.GetBuilding();
		if (building != null && building.def.regionBarrier)
		{
			if (building is Building_Door door)
			{
				return MakePortalRegion(door);
			}
			if (Map.Initialized)
			{
				Log.Error(string.Concat("Unhandled situation: Region could not generate in walkable doorless cell. root=", root, " building=", building));
			}
			return null;
		}
		newReg = Region.MakeNewUnfilled(root);
		FloodRegionFrom(root);
		AddNeighborThings();
		ResolveSpanLinks();
		return newReg;
	}

	private static void AddNeighborThings()
	{
		IntRect extentsLimit = newReg.extentsLimit;
		extentsLimit.Expand(1);
		extentsLimit.ClipInsideMap();
		foreach (IntVec3 item in extentsLimit)
		{
			if (regionGrid.GetValidRegionAt(item) != newReg)
			{
				continue;
			}
			for (int i = 0; i < 8; i++)
			{
				IntVec3 intVec = item + GenAdj.AdjacentSquares[i];
				if (intVec.InBounds() && !intVec.Walkable())
				{
					AddItemsInCellToListing(intVec);
				}
			}
		}
	}

	private static void AddCell(IntVec3 c)
	{
		regionGrid.SetRegionAt(c, newReg);
		if (c.x < newReg.extentsClose.minX)
		{
			newReg.extentsClose.minX = c.x;
		}
		if (c.x > newReg.extentsClose.maxX)
		{
			newReg.extentsClose.maxX = c.x;
		}
		if (c.z < newReg.extentsClose.minZ)
		{
			newReg.extentsClose.minZ = c.z;
		}
		if (c.z > newReg.extentsClose.maxZ)
		{
			newReg.extentsClose.maxZ = c.z;
		}
		AddItemsInCellToListing(c);
	}

	private static void AddItemsInCellToListing(IntVec3 c)
	{
		List<Thing> list = Find.ThingGrid.ThingsListAt(c);
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (!newReg.ListerThings.Contains(list[i]))
			{
				newReg.ListerThings.Add(list[i]);
			}
		}
	}

	private static Region MakePortalRegion(Building_Door door)
	{
		IntVec3 position = door.Position;
		newReg = Region.MakeNewUnfilled(position);
		newReg.portal = door;
		AddCell(position);
		if ((position + IntVec3.east).Walkable())
		{
			EdgeSpan span = new EdgeSpan(position + IntVec3.east, SpanDirection.North, 1);
			FinalizeSpanIfValid(ref span);
		}
		if ((position + IntVec3.north).Walkable())
		{
			EdgeSpan span2 = new EdgeSpan(position + IntVec3.north, SpanDirection.East, 1);
			FinalizeSpanIfValid(ref span2);
		}
		if ((position + IntVec3.west).Walkable())
		{
			EdgeSpan span3 = new EdgeSpan(position, SpanDirection.North, 1);
			FinalizeSpanIfValid(ref span3);
		}
		if ((position + IntVec3.south).Walkable())
		{
			EdgeSpan span4 = new EdgeSpan(position, SpanDirection.East, 1);
			FinalizeSpanIfValid(ref span4);
		}
		return newReg;
	}

	private static void FloodRegionFrom(IntVec3 root)
	{
		mapWidth = Find.Map.Size.x;
		if (processedIndices == null)
		{
			processedIndices = new int[CellIndices.NumGridCells];
		}
		newClosedRanges.Clear();
		FillRowFrom(root.x, root.z);
		while (newClosedRanges.Count > 0)
		{
			FloodFillRange floodFillRange = newClosedRanges.Dequeue();
			int num = floodFillRange.z - 1;
			int num2 = floodFillRange.z + 1;
			int num3 = CellIndices.CellToIndex(floodFillRange.minX, num2);
			int num4 = CellIndices.CellToIndex(floodFillRange.minX, num);
			for (int i = floodFillRange.minX; i <= floodFillRange.maxX; i++)
			{
				if (floodFillRange.z > newReg.extentsLimit.minZ && !IndexWasProcessed(num4) && CheckRegionableAndProcessNeighbor(num4, IntRot.south))
				{
					FillRowFrom(i, num);
				}
				if (floodFillRange.z < newReg.extentsLimit.maxZ && !IndexWasProcessed(num3) && CheckRegionableAndProcessNeighbor(num3, IntRot.north))
				{
					FillRowFrom(i, num2);
				}
				num3++;
				num4++;
			}
		}
	}

	private static void FillRowFrom(int rootX, int rootZ)
	{
		int num = CellIndices.CellToIndex(rootX, rootZ);
		bool flag = rootZ == newReg.extentsLimit.minZ;
		bool flag2 = rootZ == newReg.extentsLimit.maxZ;
		int num2 = rootX;
		int num3 = num;
		do
		{
			IntVec3 intVec = CellIndices.IndexToCell(num3);
			AddCell(intVec);
			processedIndices[num3] = newReg.id;
			if (flag)
			{
				if (CheckRegionableAndProcessNeighbor(intVec + IntVec3.south, IntRot.south))
				{
					bottomEdgeOpenIDs[intVec.x] = newReg.id;
				}
			}
			else if (flag2 && CheckRegionableAndProcessNeighbor(intVec + IntVec3.north, IntRot.north))
			{
				topEdgeOpenIDs[intVec.x] = newReg.id;
			}
			num2--;
			num3--;
			if (num2 < newReg.extentsLimit.minX)
			{
				if (num2 >= 0 && CheckRegionableAndProcessNeighbor(num3, IntRot.west))
				{
					leftEdgeOpenIDs[rootZ] = newReg.id;
				}
				else if (num2 < 0)
				{
					newReg.touchesMapEdge = true;
				}
				break;
			}
		}
		while (CheckRegionableAndProcessNeighbor(num3, IntRot.west));
		num2++;
		int num4 = rootX;
		num3 = num;
		while (true)
		{
			num4++;
			num3++;
			if (num4 > newReg.extentsLimit.maxX)
			{
				if (num4 < mapWidth && CheckRegionableAndProcessNeighbor(num3, IntRot.east))
				{
					rightEdgeOpenIDs[rootZ] = newReg.id;
				}
				else if (num4 >= mapWidth)
				{
					newReg.touchesMapEdge = true;
				}
				break;
			}
			if (!CheckRegionableAndProcessNeighbor(num3, IntRot.east))
			{
				break;
			}
			IntVec3 intVec2 = CellIndices.IndexToCell(num3);
			AddCell(intVec2);
			processedIndices[num3] = newReg.id;
			if (flag)
			{
				if (CheckRegionableAndProcessNeighbor(intVec2 + IntVec3.south, IntRot.south))
				{
					bottomEdgeOpenIDs[intVec2.x] = newReg.id;
				}
			}
			else if (flag2 && CheckRegionableAndProcessNeighbor(intVec2 + IntVec3.north, IntRot.north))
			{
				topEdgeOpenIDs[intVec2.x] = newReg.id;
			}
		}
		num4--;
		FloodFillRange item = new FloodFillRange(num2, num4, rootZ);
		newClosedRanges.Enqueue(item);
	}

	private static bool CheckRegionableAndProcessNeighbor(int index, IntRot processingDirection)
	{
		return CheckRegionableAndProcessNeighbor(CellIndices.IndexToCell(index), processingDirection);
	}

	private static bool CheckRegionableAndProcessNeighbor(IntVec3 c, IntRot processingDirection)
	{
		if (!c.InBounds())
		{
			newReg.touchesMapEdge = true;
			return false;
		}
		if (!c.Walkable())
		{
			return false;
		}
		Thing barrier = c.GetBarrier();
		if (barrier != null)
		{
			if (barrier.def.eType == EntityType.Door)
			{
				TryMakePortalSpan(c, processingDirection);
			}
			return false;
		}
		return true;
	}

	private static void TryMakePortalSpan(IntVec3 c, IntRot processingDirection)
	{
		EdgeSpan span = ((processingDirection == IntRot.west) ? new EdgeSpan(c + IntVec3.east, SpanDirection.North, 1) : ((processingDirection == IntRot.east) ? new EdgeSpan(c, SpanDirection.North, 1) : ((!(processingDirection == IntRot.north)) ? new EdgeSpan(c + IntVec3.north, SpanDirection.East, 1) : new EdgeSpan(c, SpanDirection.East, 1))));
		FinalizeSpanIfValid(ref span);
	}

	private static bool IndexWasProcessed(int index)
	{
		return processedIndices[index] == newReg.id;
	}

	private static void ResolveSpanLinks()
	{
		EdgeSpan span = default(EdgeSpan);
		EdgeSpan span2 = default(EdgeSpan);
		for (int i = newReg.extentsLimit.minZ; i <= newReg.extentsLimit.maxZ; i++)
		{
			if (leftEdgeOpenIDs[i] == newReg.id)
			{
				MakeOrExpandSpan(ref span, SpanDirection.North, newReg.extentsLimit.minX, i);
			}
			else
			{
				FinalizeSpanIfValid(ref span);
			}
			if (rightEdgeOpenIDs[i] == newReg.id)
			{
				MakeOrExpandSpan(ref span2, SpanDirection.North, newReg.extentsLimit.maxX + 1, i);
			}
			else
			{
				FinalizeSpanIfValid(ref span2);
			}
		}
		FinalizeSpanIfValid(ref span);
		FinalizeSpanIfValid(ref span2);
		EdgeSpan span3 = default(EdgeSpan);
		EdgeSpan span4 = default(EdgeSpan);
		for (int j = newReg.extentsLimit.minX; j <= newReg.extentsLimit.maxX; j++)
		{
			if (bottomEdgeOpenIDs[j] == newReg.id)
			{
				MakeOrExpandSpan(ref span3, SpanDirection.East, j, newReg.extentsLimit.minZ);
			}
			else
			{
				FinalizeSpanIfValid(ref span3);
			}
			if (topEdgeOpenIDs[j] == newReg.id)
			{
				MakeOrExpandSpan(ref span4, SpanDirection.East, j, newReg.extentsLimit.maxZ + 1);
			}
			else
			{
				FinalizeSpanIfValid(ref span4);
			}
		}
		FinalizeSpanIfValid(ref span3);
		FinalizeSpanIfValid(ref span4);
	}

	private static void MakeOrExpandSpan(ref EdgeSpan span, SpanDirection dir, int x, int z)
	{
		if (!span.IsValid)
		{
			span = default(EdgeSpan);
			span.dir = dir;
			span.root = new IntVec3(x, 0, z);
			span.length = 1;
		}
		else
		{
			span.length++;
		}
	}

	private static void FinalizeSpanIfValid(ref EdgeSpan span)
	{
		if (span.IsValid)
		{
			RegionLink regionLink = RegionLinkDatabase.LinkFrom(span);
			regionLink.Register(newReg);
			newReg.links.Add(regionLink);
			span = default(EdgeSpan);
		}
	}
}
