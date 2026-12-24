using System.Collections.Generic;
using System.Linq;
using RimWorld;

namespace Verse;

public sealed class Room
{
	private const int RegionCountHuge = 60;

	private List<Region> regions = new List<Region>();

	public int roomID = -16161616;

	public int lastChangeTick = -1;

	private int numRegionsTouchingMapEdge;

	public bool isPrisonCell;

	private static int nextRoomID = 0;

	private static HashSet<Building_Bed> workingBeds = new HashSet<Building_Bed>();

	public IEnumerable<IntVec3> Cells
	{
		get
		{
			for (int i = 0; i < regions.Count; i++)
			{
				foreach (IntVec3 cell in regions[i].Cells)
				{
					yield return cell;
				}
			}
		}
	}

	public int RegionCount => regions.Count;

	public bool IsHuge => regions.Count > 60;

	public Pawn RoomOwner
	{
		get
		{
			if (TouchesMapEdge)
			{
				return null;
			}
			if (IsHuge)
			{
				return null;
			}
			Pawn pawn = null;
			foreach (Building_Bed containedBed in ContainedBeds)
			{
				if (containedBed.owner != null)
				{
					if (pawn != null)
					{
						return null;
					}
					pawn = containedBed.owner;
				}
			}
			return pawn;
		}
	}

	public IEnumerable<Building_Bed> ContainedBeds
	{
		get
		{
			if (regions.Count > 60)
			{
				Log.Warning("Perf warning: Ran ContainedBeds in huge region " + ToString());
			}
			workingBeds.Clear();
			foreach (IntVec3 sq in Cells)
			{
				foreach (Thing t in Find.ThingGrid.ThingsAt(sq))
				{
					if (t is Building_Bed b && !workingBeds.Contains(b))
					{
						workingBeds.Add(b);
						yield return b;
					}
				}
			}
		}
	}

	public IEnumerable<Thing> AllContainedThings
	{
		get
		{
			ThingGrid thingGrid = Find.ThingGrid;
			foreach (IntVec3 sq in Cells)
			{
				foreach (Thing item in thingGrid.ThingsAt(sq))
				{
					yield return item;
				}
			}
		}
	}

	public bool Dereferenced => regions.Count == 0;

	public bool TouchesMapEdge => numRegionsTouchingMapEdge > 0;

	public string DebugString => "Room ID=" + roomID + "\n  first=" + Cells.FirstOrDefault().ToString() + "\n  RegionsCount=" + RegionCount.ToString() + "\n  numRegionsTouchingMapEdge=" + numRegionsTouchingMapEdge + "\n  lastChangeTick=" + lastChangeTick + "\n  isPrisonCell=" + isPrisonCell;

	public IEnumerator<IntVec3> GetEnumerator()
	{
		foreach (IntVec3 cell in Cells)
		{
			yield return cell;
		}
	}

	public static Room MakeNew()
	{
		Room room = new Room();
		room.roomID = nextRoomID;
		nextRoomID++;
		return room;
	}

	public void AddRegion(Region r)
	{
		regions.Add(r);
		if (r.touchesMapEdge)
		{
			numRegionsTouchingMapEdge++;
		}
	}

	public void RemoveRegion(Region r)
	{
		regions.Remove(r);
		if (r.touchesMapEdge)
		{
			numRegionsTouchingMapEdge--;
		}
	}

	public void RoomChanged()
	{
		if (Map.Initialized)
		{
			RoofMaker.TryGenerateRoofFor(this);
		}
		isPrisonCell = false;
		if (!TouchesMapEdge)
		{
			foreach (Thing allContainedThing in AllContainedThings)
			{
				if (allContainedThing is Building_Bed building_Bed && building_Bed.ForPrisoners)
				{
					isPrisonCell = true;
					break;
				}
			}
		}
		if (isPrisonCell)
		{
			foreach (Building_Bed containedBed in ContainedBeds)
			{
				containedBed.ForPrisoners = true;
			}
		}
		lastChangeTick = Find.TickManager.tickCount;
	}

	public bool ContainsSquare(IntVec3 Sq)
	{
		foreach (IntVec3 cell in Cells)
		{
			if (Sq == cell)
			{
				return true;
			}
		}
		return false;
	}

	public bool ContainsThingOfType(EntityType ttype)
	{
		foreach (IntVec3 cell in Cells)
		{
			foreach (Thing item in Find.ThingGrid.ThingsAt(cell))
			{
				if (item.def.eType == ttype)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void DebugDraw()
	{
		int hashCode = GetHashCode();
		foreach (IntVec3 cell in Cells)
		{
			DebugRender.RenderSquare(cell, hashCode);
		}
	}

	public override string ToString()
	{
		return "Room(roomID=" + roomID + ", first=" + Cells.FirstOrDefault().ToString() + ", RegionsCount=" + RegionCount.ToString() + ", lastChangeTick=" + lastChangeTick + ")";
	}

	public override int GetHashCode()
	{
		int num = roomID;
		num *= 357913941;
		num ^= num << 24;
		num += -357913942;
		num ^= num >> 31;
		return num ^ (num << 31);
	}
}
