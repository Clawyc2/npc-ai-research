using System.Collections.Generic;
using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld;

public class BiomeDef : Def
{
	public bool implemented = true;

	public bool canLand = true;

	public float animalDensity = 1f;

	public float plantDensity = 0.5f;

	public List<WeatherCommonalityRecord> baseWeatherCommonalities = new List<WeatherCommonalityRecord>();

	public List<TerrainThreshold> terrainsByElevation = new List<TerrainThreshold>();

	public List<TerrainThreshold> terrainsByFertility = new List<TerrainThreshold>();

	public List<SoundDef> ambientSounds = new List<SoundDef>();

	public List<TerrainPatchMaker> terrainPatchMakers = new List<TerrainPatchMaker>();

	private List<BiomePlantRecord> wildPlants = new List<BiomePlantRecord>();

	private List<BiomeAnimalRecord> wildAnimals = new List<BiomeAnimalRecord>();

	public Texture2D baseTexture = BaseContent.WhiteTex;

	public Color baseColor = Color.red;

	public bool hideTerrain;

	public Material BaseMaterial
	{
		get
		{
			MaterialRequest req = default(MaterialRequest);
			req.baseMat = MatBases.Transparent;
			req.baseTex = baseTexture;
			req.color = baseColor;
			return MaterialPool.MatFrom(req);
		}
	}

	public IEnumerable<ThingDef> AllWildPlants
	{
		get
		{
			foreach (ThingDef thingDef in DefDatabase<ThingDef>.AllDefs)
			{
				if (thingDef.category == EntityCategory.Plant && CommonalityOfPlant(thingDef) > 0f)
				{
					yield return thingDef;
				}
			}
		}
	}

	public IEnumerable<PawnKindDef> AllWildAnimals
	{
		get
		{
			foreach (PawnKindDef kindDef in DefDatabase<PawnKindDef>.AllDefs)
			{
				if (CommonalityOfAnimal(kindDef) > 0f)
				{
					yield return kindDef;
				}
			}
		}
	}

	public float CommonalityOfAnimal(PawnKindDef animalDef)
	{
		for (int i = 0; i < animalDef.race.race.wildBiomes.Count; i++)
		{
			if (animalDef.race.race.wildBiomes[i].biome == this)
			{
				return animalDef.race.race.wildBiomes[i].commonality;
			}
		}
		for (int j = 0; j < wildAnimals.Count; j++)
		{
			if (wildAnimals[j].animal == animalDef)
			{
				return wildAnimals[j].commonality;
			}
		}
		return 0f;
	}

	public float CommonalityOfPlant(ThingDef plantDef)
	{
		for (int i = 0; i < plantDef.plant.wildBiomes.Count; i++)
		{
			if (plantDef.plant.wildBiomes[i].biome == this)
			{
				return plantDef.plant.wildBiomes[i].commonality;
			}
		}
		for (int j = 0; j < wildPlants.Count; j++)
		{
			if (wildPlants[j].plant == plantDef)
			{
				return wildPlants[j].commonality;
			}
		}
		return 0f;
	}

	public static BiomeDef Named(string defName)
	{
		return DefDatabase<BiomeDef>.GetNamed(defName);
	}
}
