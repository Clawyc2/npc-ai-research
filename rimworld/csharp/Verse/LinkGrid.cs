namespace Verse;

public static class LinkGrid
{
	private static LinkFlags[] linkGrid;

	public static void Reinit()
	{
		linkGrid = new LinkFlags[CellIndices.NumGridCells];
	}

	public static LinkFlags LinkFlagsAt(IntVec3 c)
	{
		return linkGrid[CellIndices.CellToIndex(c)];
	}

	public static void Notify_LinkerCreatedOrDestroyed(Thing linker)
	{
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(linker))
		{
			LinkFlags linkFlags = LinkFlags.None;
			foreach (Thing item2 in Find.ThingGrid.ThingsAt(item))
			{
				linkFlags |= item2.def.linkFlags;
			}
			linkGrid[CellIndices.CellToIndex(item)] = linkFlags;
		}
	}
}
