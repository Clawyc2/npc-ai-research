using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;

namespace Verse;

public sealed class Region
{
	public const int GridSize = 12;

	public int id = -1;

	private Room roomInt;

	public List<RegionLink> links = new List<RegionLink>();

	public IntRect extentsClose;

	public IntRect extentsLimit;

	public Building_Door portal;

	private int precalculatedHashCode;

	public bool touchesMapEdge;

	public bool valid = true;

	private ListerThings listerThings = new ListerThings();

	public uint[] closedIndex = new uint[RegionTraverser.NumWorkers];

	public uint reachedIndex;

	public int newRegionGroupIndex = -1;

	private int debug_makeTick = -1000;

	private int debug_lastTraverseTick = -1000;

	private static int nextId = 1;

	public IEnumerable<IntVec3> Cells
	{
		get
		{
			RegionGrid regions = Find.RegionGrid;
			foreach (IntVec3 c in extentsClose)
			{
				if (regions.GetRegionAt_InvalidAllowed(c) == this)
				{
					yield return c;
				}
			}
		}
	}

	public IEnumerable<Region> Neighbors
	{
		get
		{
			for (int li = 0; li < links.Count; li++)
			{
				RegionLink link = links[li];
				for (int ri = 0; ri < 2; ri++)
				{
					if (link.regions[ri] != null && link.regions[ri] != this && link.regions[ri].valid)
					{
						yield return link.regions[ri];
					}
				}
			}
		}
	}

	public IEnumerable<Region> NonPortalNeighbors
	{
		get
		{
			for (int li = 0; li < links.Count; li++)
			{
				RegionLink link = links[li];
				for (int ri = 0; ri < 2; ri++)
				{
					if (link.regions[ri] != null && link.regions[ri] != this && link.regions[ri].portal == null && link.regions[ri].valid)
					{
						yield return link.regions[ri];
					}
				}
			}
		}
	}

	public Room Room
	{
		get
		{
			return roomInt;
		}
		set
		{
			if (value != roomInt)
			{
				if (roomInt != null)
				{
					roomInt.RemoveRegion(this);
				}
				roomInt = value;
				if (roomInt != null)
				{
					roomInt.AddRegion(this);
				}
			}
		}
	}

	public string DebugString
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("id: " + id);
			stringBuilder.AppendLine("links count: " + links.Count);
			foreach (RegionLink link in links)
			{
				stringBuilder.AppendLine("  --" + link.ToString());
			}
			stringBuilder.AppendLine("valid: " + valid);
			stringBuilder.AppendLine("makeTick: " + debug_makeTick);
			stringBuilder.AppendLine("roomID: " + ((Room == null) ? "null room!" : Room.roomID.ToString()));
			stringBuilder.AppendLine("extentsClose: " + extentsClose);
			stringBuilder.AppendLine("extentsLimit: " + extentsLimit);
			stringBuilder.AppendLine("ListerThings:");
			foreach (Thing allThing in listerThings.AllThings)
			{
				stringBuilder.AppendLine("  --" + allThing);
			}
			return stringBuilder.ToString();
		}
	}

	public bool DebugIsNew => debug_makeTick > Find.TickManager.tickCount - 60;

	public ListerThings ListerThings => listerThings;

	private Region()
	{
	}

	public static Region MakeNewUnfilled(IntVec3 root)
	{
		Region region = new Region();
		region.debug_makeTick = Find.TickManager.tickCount;
		region.id = nextId;
		nextId++;
		region.precalculatedHashCode = region.id;
		region.precalculatedHashCode *= 357913941;
		region.precalculatedHashCode ^= region.precalculatedHashCode << 24;
		region.precalculatedHashCode += -357913942;
		region.precalculatedHashCode ^= region.precalculatedHashCode >> 31;
		region.precalculatedHashCode ^= region.precalculatedHashCode << 31;
		region.extentsClose.minX = root.x;
		region.extentsClose.maxX = root.x;
		region.extentsClose.minZ = root.z;
		region.extentsClose.maxZ = root.z;
		region.extentsLimit.minX = root.x - root.x % 12;
		region.extentsLimit.maxX = root.x + 12 - (root.x + 12) % 12 - 1;
		region.extentsLimit.minZ = root.z - root.z % 12;
		region.extentsLimit.maxZ = root.z + 12 - (root.z + 12) % 12 - 1;
		region.extentsLimit.ClipInsideMap();
		return region;
	}

	public bool Allows(RegionTraverseParameters traverseParams)
	{
		switch (traverseParams.mode)
		{
		case TraverseMode.ByPawn:
			if (portal != null)
			{
				if (traverseParams.pawn.HostileTo(portal))
				{
					return traverseParams.canBash;
				}
				return portal.WillOpenFor(traverseParams.pawn);
			}
			return true;
		case TraverseMode.NoPassDoors:
			return portal == null;
		case TraverseMode.PassDoors:
			return true;
		default:
			throw new NotImplementedException();
		}
	}

	public override string ToString()
	{
		string text = ((portal == null) ? "null" : portal.ToString());
		return "Region(id=" + id + ", linksCount=" + links.Count + ", portal=" + text + ", listerThingCount=" + listerThings.AllThings.Count() + ")";
	}

	public void DebugDraw()
	{
		if (DebugDrawSettings.drawRegionTraversal && debug_lastTraverseTick > Find.TickManager.tickCount - 10)
		{
			GenDraw.DrawFieldEdges(Cells.ToList(), Color.blue);
		}
	}

	public void DebugDrawMouseover()
	{
		int num = Mathf.RoundToInt(Time.realtimeSinceStartup * 2f) % 2;
		if (DebugDrawSettings.drawRegions)
		{
			GenDraw.DrawFieldEdges(color: DebugIsNew ? Color.yellow : ((!valid) ? Color.red : Color.green), squares: Cells.ToList());
			foreach (Region neighbor in Neighbors)
			{
				GenDraw.DrawFieldEdges(neighbor.Cells.ToList(), Color.grey);
			}
		}
		if (!DebugDrawSettings.drawRegionLinks)
		{
			return;
		}
		foreach (RegionLink link in links)
		{
			if (num != 1)
			{
				continue;
			}
			foreach (IntVec3 cell in link.span.Cells)
			{
				DebugRender.RenderSquare(cell, DebugSolidColorMats.MaterialOf(Color.magenta));
			}
		}
	}

	public void Debug_Notify_Traversed()
	{
		debug_lastTraverseTick = Find.TickManager.tickCount;
	}

	public override int GetHashCode()
	{
		return precalculatedHashCode;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is Region region))
		{
			return false;
		}
		return region.id == id;
	}
}
