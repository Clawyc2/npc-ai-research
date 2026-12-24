using Verse;

namespace RimWorld;

public class FertilityGrid
{
	public float FertilityAt(IntVec3 loc)
	{
		return CalculateFertilityAt(loc);
	}

	private float CalculateFertilityAt(IntVec3 loc)
	{
		Thing building = loc.GetBuilding();
		if (building != null && building.def.fertility >= 0f)
		{
			return building.def.fertility;
		}
		return Find.TerrainGrid.TerrainAt(loc).fertility;
	}
}
