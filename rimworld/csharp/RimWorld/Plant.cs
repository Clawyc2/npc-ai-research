using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Verse;
using Verse.Sound;
using VerseBase;

namespace RimWorld;

public class Plant : Thing
{
	public const float BaseGrowthPercent = 0.05f;

	private const float RotDamagePerTick = 0.005f;

	private const int MinPlantYield = 2;

	private const float MaxAirPressureForDOT = 0.6f;

	private const float SuffocationMaxDOTPerTick = 0.01f;

	private const float GridPosRandomnessFactor = 0.3f;

	private const int TicksWithoutLightBeforeRot = 100000;

	public float growthPercent = 0.05f;

	public int age;

	private int ticksSinceLit;

	private List<int> posIndexList = new List<int>();

	private Color32[] workingColors = new Color32[4];

	private static readonly Material MatSowing = MaterialPool.MatFrom("Things/Plant/Plant_Sowing");

	protected static readonly SoundDef SoundHarvestReady = SoundDef.Named("HarvestReady");

	public bool HarvestableNow => def.plant.Harvestable && growthPercent > def.plant.harvestMinGrowth;

	public override bool EdibleNow => growthPercent > def.plant.harvestMinGrowth;

	public bool Rotting
	{
		get
		{
			if (ticksSinceLit > 100000)
			{
				return true;
			}
			return def.plant.LimitedLifespan && age > def.plant.lifeSpan;
		}
	}

	private string GrowthPercentString
	{
		get
		{
			float num = growthPercent * 100f;
			if (num > 100f)
			{
				num = 100.1f;
			}
			return num.ToString("##0");
		}
	}

	public override string LabelMouseover
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(def.label);
			stringBuilder.Append(" (" + "PercentGrowth".Translate(GrowthPercentString));
			if (Rotting)
			{
				stringBuilder.Append(", " + "DyingLower".Translate());
			}
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}
	}

	private bool HasEnoughLightToGrow => Find.GlowGrid.PsychGlowAt(base.Position) >= def.plant.growMinGlow;

	private float LocalFertility => Find.FertilityGrid.FertilityAt(base.Position);

	public PlantLifeStage LifeStage
	{
		get
		{
			if (growthPercent < 0.001f)
			{
				return PlantLifeStage.Sowing;
			}
			if (growthPercent > 0.999f)
			{
				return PlantLifeStage.Mature;
			}
			return PlantLifeStage.Growing;
		}
	}

	public bool GrowingNow => LifeStage == PlantLifeStage.Growing && HasEnoughLightToGrow && GenDate.CurFullDayPercent > 0.3f && GenDate.CurFullDayPercent < 0.8f;

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		for (int i = 0; i < def.plant.maxMeshCount; i++)
		{
			posIndexList.Add(i);
		}
		posIndexList.Shuffle();
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref growthPercent, "growthPercent", 0f);
		Scribe_Values.LookValue(ref age, "age", 0);
		Scribe_Values.LookValue(ref ticksSinceLit, "ticksSinceLit", 0);
	}

	public override float Eaten(float nutritionWanted, Pawn eater)
	{
		PlantCollected();
		return def.food.nutrition;
	}

	public void PlantCollected()
	{
		if (def.plant.harvestDestroys)
		{
			Destroy();
			return;
		}
		growthPercent = 0.08f;
		Find.MapDrawer.MapChanged(base.Position, MapChangeType.Things);
	}

	public override void TickRare()
	{
		if (!HasEnoughLightToGrow)
		{
			ticksSinceLit += 250;
		}
		else
		{
			ticksSinceLit = 0;
		}
		if (GrowingNow)
		{
			float num = LocalFertility * def.plant.fertilityFactorGrowthRate + (1f - def.plant.fertilityFactorGrowthRate);
			growthPercent += num * 250f * (def.plant.growthPer20kTicks / 20000f);
			if (LifeStage == PlantLifeStage.Mature && Find.Map.Biome.CommonalityOfPlant(def) == 0f)
			{
				SoundHarvestReady.PlayOneShot(base.Position);
			}
		}
		if (def.plant.LimitedLifespan)
		{
			age += 250;
			if (Rotting)
			{
				int amount = Mathf.CeilToInt(1.25f);
				TakeDamage(new DamageInfo(DamageTypeDefOf.Rotting, amount, null));
			}
		}
		if (!base.Destroyed)
		{
			GenPlantReproduction.TickReproduceFrom(this);
		}
	}

	public int YieldNow()
	{
		if (!HarvestableNow)
		{
			return 0;
		}
		if (def.plant.harvestYieldRange.max <= 1f)
		{
			return Mathf.RoundToInt(def.plant.harvestYieldRange.max);
		}
		float lerpPct = Mathf.InverseLerp(def.plant.harvestMinGrowth, 1f, growthPercent);
		float num = def.plant.harvestYieldRange.LerpThroughRange(lerpPct);
		num *= Mathf.Lerp(0.5f, 1f, (float)health / (float)def.maxHealth);
		int num2 = Gen.RandomRoundToInt(num);
		if (num2 < 2)
		{
			num2 = 2;
		}
		return num2;
	}

	public override Material DrawMat(IntRot rot)
	{
		if (LifeStage == PlantLifeStage.Sowing)
		{
			return MatSowing;
		}
		return base.DrawMat(rot);
	}

	public override void PrintOnto(SectionLayer layer)
	{
		Vector3 vector = this.TrueCenter();
		Rand.Seed = base.Position.GetHashCode();
		float num = ((def.plant.maxMeshCount != 1) ? 0.5f : 0.05f);
		int num2 = Mathf.CeilToInt(growthPercent * (float)def.plant.maxMeshCount);
		if (num2 < 1)
		{
			num2 = 1;
		}
		int num3 = 1;
		switch (def.plant.maxMeshCount)
		{
		case 1:
			num3 = 1;
			break;
		case 4:
			num3 = 2;
			break;
		case 9:
			num3 = 3;
			break;
		case 16:
			num3 = 4;
			break;
		case 25:
			num3 = 5;
			break;
		default:
			Log.Error(string.Concat(def, " must have plant.MaxMeshCount that is a perfect square."));
			break;
		}
		float num4 = 1f / (float)num3;
		Vector3 vector2 = Vector3.zero;
		Vector2 size = Vector2.zero;
		int num5 = 0;
		int count = posIndexList.Count;
		for (int i = 0; i < count; i++)
		{
			int num6 = posIndexList[i];
			float num7 = def.plant.visualSizeRange.LerpThroughRange(growthPercent);
			if (def.plant.maxMeshCount == 1)
			{
				vector2 = vector + new Vector3(Rand.Range(0f - num, num), 0f, Rand.Range(0f - num, num));
				float num8 = Mathf.Floor(vector.z);
				if (vector2.z - num7 / 2f < num8)
				{
					vector2.z = num8 + num7 / 2f;
				}
			}
			else
			{
				vector2 = base.Position.ToVector3();
				vector2.y = def.altitude;
				vector2.x += 0.5f * num4;
				vector2.z += 0.5f * num4;
				int num9 = num6 / num3;
				int num10 = num6 % num3;
				vector2.x += (float)num9 * num4;
				vector2.z += (float)num10 * num4;
				float num11 = num4 * 0.3f;
				vector2 += new Vector3(Rand.Range(0f - num11, num11), 0f, Rand.Range(0f - num11, num11));
			}
			bool flag = Rand.Value < 0.5f;
			Material mat = def.folderDrawMats.RandomListElement();
			workingColors[1].a = (workingColors[2].a = (byte)(255f * def.plant.topWindExposure));
			workingColors[0].a = (workingColors[3].a = 0);
			if (def.overdraw)
			{
				num7 += 2f;
			}
			size = new Vector2(num7, num7);
			bool flipUv = flag;
			Printer_Plane.PrintPlane(layer, vector2, size, mat, 0f, flipUv, null, workingColors);
			num5++;
			if (num5 >= num2)
			{
				break;
			}
		}
		if (def.sunShadowInfo != null)
		{
			float num12 = 0.85f;
			num12 = ((!(size.y < 1f)) ? 0.81f : 0.6f);
			Vector3 center = vector2;
			center.z -= size.y / 2f * num12;
			center.y -= 0.04f;
			Printer_Shadow.PrintShadow(layer, center, def.sunShadowInfo);
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("PercentGrowth".Translate(GrowthPercentString));
		if (LifeStage != 0)
		{
			if (LifeStage == PlantLifeStage.Growing)
			{
				if (!HasEnoughLightToGrow)
				{
					stringBuilder.AppendLine("NotGrowingNow".Translate(def.plant.growMinGlow.HumanName().ToLower()));
				}
				else if (!GrowingNow)
				{
					stringBuilder.AppendLine("NotGrowingNowNight".Translate());
				}
				else
				{
					stringBuilder.AppendLine("Growing".Translate());
				}
				int numTicks = (int)((1f - growthPercent) * (20000f / def.plant.growthPer20kTicks));
				stringBuilder.AppendLine("FullyGrownIn".Translate(numTicks.TickstoDaysString()));
			}
			else if (LifeStage == PlantLifeStage.Mature)
			{
				if (def.plant.Harvestable)
				{
					stringBuilder.AppendLine("ReadyToHarvest".Translate());
				}
				else
				{
					stringBuilder.AppendLine("Mature".Translate());
				}
			}
		}
		return stringBuilder.ToString();
	}

	public void CropBlighted()
	{
		if (Rand.Value < 0.85f)
		{
			Destroy();
		}
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.Destroy(mode);
		Find.DesignationManager.RemoveAllDesignationsOn(this);
	}
}
