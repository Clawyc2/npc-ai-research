using System.Collections.Generic;
using System.Text;
using Verse;

namespace RimWorld;

public static class GenPlant
{
	public static bool CanPlantAt(this ThingDef plantDef, IntVec3 c)
	{
		if (!c.InBounds())
		{
			return false;
		}
		if (plantDef.category != EntityCategory.Plant)
		{
			Log.Error(string.Concat("Checking CanGrowAt with ", plantDef, " which is not a plant."));
		}
		if (Find.FertilityGrid.FertilityAt(c) < plantDef.plant.fertilityMin)
		{
			return false;
		}
		List<Thing> list = Find.ThingGrid.ThingsListAt(c);
		for (int i = 0; i < list.Count; i++)
		{
			Thing thing = list[i];
			if (thing.def.BlockPlanting)
			{
				return false;
			}
			if (plantDef.passability == Traversability.Impassable && (thing.def.category == EntityCategory.Pawn || thing.def.category == EntityCategory.Item || thing.def.category == EntityCategory.Building || thing.def.category == EntityCategory.Plant))
			{
				return false;
			}
		}
		if (plantDef.passability == Traversability.Impassable)
		{
			for (int j = 0; j < 4; j++)
			{
				IntVec3 intVec = c + GenAdj.CardinalDirections[j];
				if (intVec.InBounds())
				{
					Building building = intVec.GetBuilding();
					if (building != null && building.def.eType == EntityType.Door)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	public static void WritePlantProportions()
	{
		Dictionary<ThingDef, float> dictionary = new Dictionary<ThingDef, float>();
		foreach (ThingDef allWildPlant in Find.Map.Biome.AllWildPlants)
		{
			dictionary.Add(allWildPlant, 0f);
		}
		float num = 0f;
		foreach (IntVec3 allCell in Find.Map.AllCells)
		{
			Plant plant = allCell.GetPlant();
			if (plant != null)
			{
				Dictionary<ThingDef, float> dictionary2;
				Dictionary<ThingDef, float> dictionary3 = (dictionary2 = dictionary);
				ThingDef def;
				ThingDef key = (def = plant.def);
				float num2 = dictionary2[def];
				dictionary3[key] = num2 + 1f;
				num += 1f;
			}
		}
		foreach (ThingDef allWildPlant2 in Find.Map.Biome.AllWildPlants)
		{
			Dictionary<ThingDef, float> dictionary4;
			Dictionary<ThingDef, float> dictionary5 = (dictionary4 = dictionary);
			ThingDef def;
			ThingDef key2 = (def = allWildPlant2);
			float num2 = dictionary4[def];
			dictionary5[key2] = num2 / num;
		}
		Dictionary<ThingDef, float> dictionary6 = CalculateDesiredPlantProportions(Find.Map.Biome);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("PLANT           EXPECTED             FOUND");
		foreach (ThingDef allWildPlant3 in Find.Map.Biome.AllWildPlants)
		{
			stringBuilder.AppendLine(allWildPlant3.label + "       " + dictionary6[allWildPlant3].ToStringPercent() + "        " + dictionary[allWildPlant3].ToStringPercent());
		}
		Log.Message(stringBuilder.ToString());
	}

	public static Dictionary<ThingDef, float> CalculateDesiredPlantProportions(BiomeDef biome)
	{
		Dictionary<ThingDef, float> dictionary = new Dictionary<ThingDef, float>();
		float num = 0f;
		foreach (ThingDef allDef in DefDatabase<ThingDef>.AllDefs)
		{
			if (allDef.plant != null)
			{
				float num2 = biome.CommonalityOfPlant(allDef);
				dictionary.Add(allDef, num2);
				num += num2;
			}
		}
		foreach (ThingDef allWildPlant in biome.AllWildPlants)
		{
			Dictionary<ThingDef, float> dictionary2;
			Dictionary<ThingDef, float> dictionary3 = (dictionary2 = dictionary);
			ThingDef key;
			ThingDef key2 = (key = allWildPlant);
			float num3 = dictionary2[key];
			dictionary3[key2] = num3 / num;
		}
		return dictionary;
	}
}
