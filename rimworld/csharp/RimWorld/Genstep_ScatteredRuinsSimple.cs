using Verse;

namespace RimWorld;

public class Genstep_ScatteredRuinsSimple : Genstep_Scatterer
{
	public IntRange shedSizeRange = new IntRange(4, 8);

	public IntRange wallLengthRange = new IntRange(6, 14);

	protected override bool CanScatterAt(IntVec3 loc)
	{
		if (!base.CanScatterAt(loc))
		{
			return false;
		}
		if (!loc.SupportsStructureType(TerrainAffordance.Heavy))
		{
			return false;
		}
		return true;
	}

	protected override void ScatterAt(IntVec3 loc)
	{
		if (Rand.Value < 0.5f)
		{
			MakeLongWall(loc, wallLengthRange.RandomInRange, Rand.Value < 0.5f);
			return;
		}
		IntVec3 intVec = loc;
		IntRect mapRect = new IntRect(intVec.x, intVec.z, shedSizeRange.RandomInRange, shedSizeRange.RandomInRange);
		MakeShed(mapRect);
	}

	private void TrySetCellAsWall(IntVec3 sq)
	{
		foreach (Thing item in sq)
		{
			if (!item.def.destroyable)
			{
				return;
			}
		}
		Find.TerrainGrid.SetTerrain(sq, TerrainDef.Named("StoneTile"));
		ThingDef def = ThingDef.Named("WallStone");
		GenSpawn.Spawn(def, sq);
	}

	private void MakeLongWall(IntVec3 start, int extendDist, bool horizontal)
	{
		TerrainDef newTerr = TerrainDef.Named("StoneTile");
		IntVec3 intVec = start;
		for (int i = 0; i < extendDist; i++)
		{
			if (!intVec.InBounds())
			{
				break;
			}
			TrySetCellAsWall(intVec);
			if (Rand.Value < 0.4f)
			{
				foreach (IntVec3 item in intVec.AdjacentSquares8WayAndInside())
				{
					if (item.InBounds() && Rand.Value < 0.5f)
					{
						Find.TerrainGrid.SetTerrain(item, newTerr);
					}
				}
			}
			if (horizontal)
			{
				intVec.x++;
			}
			else
			{
				intVec.z++;
			}
		}
	}

	private void MakeShed(IntRect mapRect)
	{
		mapRect.ClipInsideMap();
		foreach (IntVec3 item in mapRect)
		{
			if (item.x == mapRect.minX || item.x == mapRect.maxX || item.z == mapRect.minZ || item.z == mapRect.maxZ)
			{
				if (!(Rand.Value < 0.1f))
				{
					TrySetCellAsWall(item);
				}
			}
			else
			{
				Find.BuildingGrid.BuildingAt(item)?.Destroy();
				Find.TerrainGrid.SetTerrain(item, TerrainDef.Named("StoneTile"));
			}
		}
	}
}
