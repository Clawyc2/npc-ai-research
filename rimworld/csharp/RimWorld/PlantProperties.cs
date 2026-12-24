using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class PlantProperties
{
	public List<BiomePlantRecord> wildBiomes = new List<BiomePlantRecord>();

	public float wildCommonalityMaxFraction = 1.25f;

	public IntRange wildClusterSizeRange = IntRange.one;

	public float wildClusterRadius = -1f;

	public bool sowableGround;

	public bool sowableHydroponic;

	public float sowWork = 200f;

	public bool sowRequireWalkableAdjacent;

	public float harvestWork = 190f;

	public FloatRange harvestYieldRange = FloatRange.zero;

	public bool harvestDestroys;

	public ThingDef harvestedThingDef;

	public string harvestTag;

	public float harvestMinGrowth = 0.65f;

	public SoundDef harvestingSound;

	public SoundDef harvestFinishSound;

	public float growthPer20kTicks = 0.25f;

	public PsychGlow growMinGlow = PsychGlow.Overlit;

	public float fertilityMin = 0.9f;

	public float fertilityFactorGrowthRate = 0.5f;

	public float fertilityFactorPlantChance;

	public int lifeSpan = -1;

	public bool shootsSeeds = true;

	public ThingDef seedDef;

	public float seedShootMinGrowthPercent = 999f;

	public float seedShootRadius = 6f;

	public float topWindExposure = 0.25f;

	public int maxMeshCount = 1;

	public FloatRange visualSizeRange = new FloatRange(0.9f, 1.1f);

	public bool Harvestable => harvestYieldRange.max > 0.001f;

	public bool LimitedLifespan => lifeSpan > 0;

	public float WildClusterRadiusActual
	{
		get
		{
			if (wildClusterRadius > 0f)
			{
				return wildClusterRadius;
			}
			return seedShootRadius;
		}
	}
}
