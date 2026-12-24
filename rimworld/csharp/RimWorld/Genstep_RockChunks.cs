using Verse;

namespace RimWorld;

public class Genstep_RockChunks : Genstep
{
	public float ThreshLooseRock = 0.55f;

	public float PlaceProbabilityPerCell = 0.01f;

	public float RubbleProbability = 0.5f;

	public override void Generate()
	{
		foreach (IntVec3 allCell in Find.Map.AllCells)
		{
			if (MapGenerator.Elevation[allCell] < ThreshLooseRock && Rand.Value < PlaceProbabilityPerCell)
			{
				GrowLowRockFormationFrom(allCell);
			}
		}
	}

	private void GrowLowRockFormationFrom(IntVec3 Root)
	{
		ThingDef named = DefDatabase<ThingDef>.GetNamed("RockRubble");
		IntRot random = IntRot.random;
		IntVec3 intVec = Root;
		while (true)
		{
			IntRot random2 = IntRot.random;
			if (random2 == random)
			{
				continue;
			}
			intVec += random2.FacingSquare;
			if (!intVec.InBounds() || intVec.GetBuilding() != null || intVec.GetFirstItem() != null || MapGenerator.Elevation[intVec] > ThreshLooseRock || !Find.TerrainGrid.TerrainAt(intVec).affordances.Contains(TerrainAffordance.Heavy))
			{
				break;
			}
			GenSpawn.Spawn(ThingDef.Named("ChunkRock"), intVec);
			IntVec3[] adjacentSquaresAndInside = GenAdj.AdjacentSquaresAndInside;
			foreach (IntVec3 intVec2 in adjacentSquaresAndInside)
			{
				if (!(Rand.Value < RubbleProbability))
				{
					continue;
				}
				IntVec3 sq = intVec + intVec2;
				if (!sq.InBounds())
				{
					continue;
				}
				bool flag = false;
				foreach (Thing item in sq)
				{
					if (item.def.category != EntityCategory.Plant && item.def.category != EntityCategory.Item && item.def.category != EntityCategory.Pawn)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					FilthMaker.MakeFilth(sq, named, 1);
				}
			}
		}
	}
}
