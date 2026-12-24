using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class MapGenerator_Plants
{
	private const float PlantMinGrowth = 0.07f;

	private const float PlantGrowthFactor = 1.2f;

	private static Dictionary<ThingDef, int> numExtant = new Dictionary<ThingDef, int>();

	private static int totalExtant = 0;

	private static Dictionary<ThingDef, float> desiredProportions = new Dictionary<ThingDef, float>();

	private static float PlantChoiceWeight(ThingDef def)
	{
		float num = Find.Map.Biome.CommonalityOfPlant(def);
		if (totalExtant > 100)
		{
			float num2 = (float)numExtant[def] / (float)totalExtant;
			if (num2 < desiredProportions[def] * 0.8f)
			{
				num *= 4f;
			}
		}
		return num / def.plant.wildClusterSizeRange.Average;
	}

	private static void RecordAdded(ThingDef plantDef)
	{
		totalExtant++;
		Dictionary<ThingDef, int> dictionary;
		Dictionary<ThingDef, int> dictionary2 = (dictionary = numExtant);
		ThingDef key;
		ThingDef key2 = (key = plantDef);
		int num = dictionary[key];
		dictionary2[key2] = num + 1;
	}

	public static void Generate()
	{
		List<ThingDef> list = Find.Map.Biome.AllWildPlants.ToList();
		foreach (ThingDef item in list)
		{
			numExtant.Add(item, 0);
		}
		desiredProportions = GenPlant.CalculateDesiredPlantProportions(Find.Map.Biome);
		IntVec3 sq;
		foreach (IntVec3 item2 in Find.Map.AllCells.InRandomOrder())
		{
			sq = item2;
			if (sq.GetBuilding() != null || sq.GetCover() != null)
			{
				continue;
			}
			float num = Find.FertilityGrid.FertilityAt(sq);
			float num2 = num * Find.Map.Biome.plantDensity;
			if (Rand.Value >= num2)
			{
				continue;
			}
			IEnumerable<ThingDef> source = list.Where((ThingDef def) => def.CanPlantAt(sq));
			if (!source.Any())
			{
				continue;
			}
			ThingDef thingDef = source.RandomElementByWeight(PlantChoiceWeight);
			int randomInRange = thingDef.plant.wildClusterSizeRange.RandomInRange;
			for (int i = 0; i < randomInRange; i++)
			{
				IntVec3 foundCell;
				if (i == 0)
				{
					foundCell = sq;
				}
				else if (!GenPlantReproduction.TryFindSeedTargFor(thingDef, sq, forMapGen: true, out foundCell))
				{
					break;
				}
				if (thingDef.CanPlantAt(foundCell))
				{
					Plant plant = (Plant)GenSpawn.Spawn(thingDef, foundCell);
					plant.growthPercent = Rand.Range(0.07f, 1f);
					if (plant.def.plant.LimitedLifespan)
					{
						plant.age = Rand.Range(0, plant.def.plant.lifeSpan - 50);
					}
					RecordAdded(thingDef);
				}
			}
		}
		numExtant.Clear();
		desiredProportions.Clear();
		totalExtant = 0;
	}
}
