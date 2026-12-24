using Verse;

namespace RimWorld.Planet;

public static class WorldSquareFinder
{
	public static IntVec2 RandomDecentLandingSite()
	{
		IntVec2 intVec = IntVec2.zero;
		for (int i = 0; i < 500; i++)
		{
			intVec = new IntVec2(Rand.Range(10, Find.World.Size.x - 10), Rand.Range(10, Find.World.Size.z - 10));
			WorldSquare worldSquare = Find.World.grid.Get(intVec);
			if (worldSquare.biome.canLand && worldSquare.biome.implemented)
			{
				return intVec;
			}
		}
		Log.Error("Found no decent landing site.");
		return intVec;
	}
}
