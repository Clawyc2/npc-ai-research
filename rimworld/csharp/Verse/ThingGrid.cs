using System.Collections.Generic;

namespace Verse;

public class ThingGrid
{
	private List<Thing>[] thingGrid;

	public ThingGrid()
	{
		thingGrid = new List<Thing>[CellIndices.NumGridCells];
		foreach (int item in CellIndices.AllCellIndicesOnMap)
		{
			thingGrid[item] = new List<Thing>(16);
		}
	}

	public void Register(Thing t)
	{
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(t))
		{
			if (!item.InBounds())
			{
				Log.Warning(string.Concat(t, " tried to register out of bounds at ", item, ". Destroying."));
				t.Destroy();
				break;
			}
			thingGrid[CellIndices.CellToIndex(item)].Add(t);
		}
	}

	public void Deregister(Thing t)
	{
		if (!t.SpawnedInWorld)
		{
			return;
		}
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(t))
		{
			if (!item.InBounds())
			{
				Log.Warning(string.Concat(t, " tried to de-register out of bounds at ", item, ". Destroying."));
				t.Destroy();
				break;
			}
			int num = CellIndices.CellToIndex(item);
			if (thingGrid[num].Contains(t))
			{
				thingGrid[num].Remove(t);
			}
		}
	}

	public IEnumerable<Thing> ThingsAt(IntVec3 c)
	{
		if (c.InBounds())
		{
			List<Thing> list = thingGrid[CellIndices.CellToIndex(c)];
			for (int i = 0; i < list.Count; i++)
			{
				yield return list[i];
			}
		}
	}

	public List<Thing> ThingsListAt(IntVec3 c)
	{
		if (!c.InBounds())
		{
			return null;
		}
		return thingGrid[CellIndices.CellToIndex(c)];
	}

	public bool CellContains(IntVec3 c, EntityType eType)
	{
		return ThingAt(c, eType) != null;
	}

	public Thing ThingAt(IntVec3 c, EntityType eType)
	{
		if (!c.InBounds())
		{
			return null;
		}
		List<Thing> list = thingGrid[CellIndices.CellToIndex(c)];
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].def.eType == eType)
			{
				return list[i];
			}
		}
		return null;
	}

	public bool CellContains(IntVec3 c, EntityCategory cat)
	{
		return ThingAt(c, cat) != null;
	}

	public Thing ThingAt(IntVec3 c, EntityCategory cat)
	{
		if (!c.InBounds())
		{
			return null;
		}
		List<Thing> list = thingGrid[CellIndices.CellToIndex(c)];
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].def.category == cat)
			{
				return list[i];
			}
		}
		return null;
	}

	public Thing ThingAt(IntVec3 c, ThingDef def)
	{
		if (!c.InBounds())
		{
			return null;
		}
		List<Thing> list = thingGrid[CellIndices.CellToIndex(c)];
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].def == def)
			{
				return list[i];
			}
		}
		return null;
	}

	public T ThingAt<T>(IntVec3 c) where T : Thing
	{
		if (!c.InBounds())
		{
			return (T)null;
		}
		List<Thing> list = thingGrid[CellIndices.CellToIndex(c)];
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] is T result)
			{
				return result;
			}
		}
		return (T)null;
	}
}
