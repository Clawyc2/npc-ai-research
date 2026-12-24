using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.Sound;
using VerseBase;

namespace RimWorld;

public class Fire : AttachableThing, SizeReporter
{
	public const float MinFireSize = 0.1f;

	private const float MinSizeForSpark = 1f;

	private const float TicksBetweenSparksBase = 150f;

	private const float TicksBetweenSparksReductionPerFireSize = 40f;

	private const float MinTicksBetweenSparks = 75f;

	private const float MinFireSizeToEmitSpark = 1f;

	private const float MaxFireSize = 1.75f;

	private const float CellIgniteChancePerTickPerSize = 0.01f;

	private const float MinSizeForCellIgnite = 0.6f;

	private const float FireBaseGrowthPerTick = 0.0005f;

	private const float BaseTicksBetweenDamage = 80f;

	private const float TicksBetweenDamageReductionPerFireSize = 23f;

	private const float MinTicksBetweenDamage = 20f;

	private const int SmokeIntervalRandomAddon = 10;

	private const float BaseSkyExtinguishChance = 0.04f;

	private const int BaseSkyExtinguishDamage = 2;

	public float fireSize = 0.1f;

	private int ticksSinceSpark;

	private int ticksSinceDamage;

	private Material curDrawFrame = BaseContent.BadMat;

	private int ticksUntilFrameChange;

	private Vector2 curDrawOffset = Vector2.zero;

	private int ticksUntilSmoke;

	private Sustainer sustainer;

	private static readonly SoundDef BurningSoundDef = SoundDef.Named("FireBurning");

	private static readonly IntRange SmokeIntervalRange = new IntRange(130, 200);

	private static readonly IntRange FrameChangeIntervalRange = new IntRange(10, 20);

	public override string Label
	{
		get
		{
			if (parent != null)
			{
				return "FireOn".Translate(parent.Label);
			}
			return "Fire".Translate();
		}
	}

	public override string InfoStringAddon => "Burning".Translate() + " (" + "FireSizeLower".Translate(fireSize.ToString("###0.0")) + ")";

	private float TicksBeforeSpark
	{
		get
		{
			if (fireSize < 1f)
			{
				return 999999f;
			}
			float num = 150f - (fireSize - 1f) * 40f;
			if (num < 75f)
			{
				num = 75f;
			}
			return num;
		}
	}

	private float TicksBeforeDamage
	{
		get
		{
			float num = 80f - fireSize * 23f;
			if (num < 20f)
			{
				num = 20f;
			}
			return num;
		}
	}

	public override Vector3 DrawPos => base.DrawPos + new Vector3(curDrawOffset.x, 0f, curDrawOffset.y) * fireSize;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref fireSize, "fireSize", 0f);
	}

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		RecalcPathsOnAndAroundMe();
		Find.ConceptTracker.TeachOpportunity(ConceptDefOf.HomeRegion, this, OpportunityType.Important);
		SoundInfo info = SoundInfo.InWorld(this, MaintenanceType.PerTick);
		sustainer = SustainerAggregatorUtility.AggregateOrSpawnSustainerFor(this, BurningSoundDef, info);
	}

	public override Material DrawMat(IntRot rot)
	{
		return curDrawFrame;
	}

	public float CurrentSize()
	{
		return fireSize;
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		if (sustainer.externalParams.sizeAggregator == null)
		{
			sustainer.externalParams.sizeAggregator = new SoundSizeAggregator();
		}
		sustainer.externalParams.sizeAggregator.RemoveReporter(this);
		base.Destroy(mode);
		RecalcPathsOnAndAroundMe();
	}

	private void RecalcPathsOnAndAroundMe()
	{
		IntVec3[] adjacentSquaresAndInside = GenAdj.AdjacentSquaresAndInside;
		foreach (IntVec3 intVec in adjacentSquaresAndInside)
		{
			IntVec3 intVec2 = base.Position + intVec;
			if (intVec2.InBounds())
			{
				Find.PathGrid.RecalculatePerceivedPathCostAt(intVec2);
			}
		}
	}

	public override void Tick()
	{
		sustainer.Maintain();
		if (fireSize > 0.7f && Rand.Value < fireSize * 0.01f)
		{
			MoteMaker.TryThrowMicroSparks(DrawPos);
		}
		ticksUntilSmoke--;
		if (ticksUntilSmoke <= 0)
		{
			MoteMaker.TryThrowSmoke(DrawPos, fireSize);
			if (parent == null)
			{
				Vector3 spawnLoc = DrawPos + fireSize * new Vector3(Rand.Value - 0.5f, 0f, Rand.Value - 0.5f);
				MoteMaker.TryThrowFireGlow(spawnLoc, fireSize);
			}
			float num = fireSize / 2f;
			if (num > 1f)
			{
				num = 1f;
			}
			num = 1f - num;
			ticksUntilSmoke = SmokeIntervalRange.Lerped(num) + (int)(10f * Rand.Value);
		}
		ticksUntilFrameChange--;
		if (ticksUntilFrameChange <= 0)
		{
			ticksUntilFrameChange = FrameChangeIntervalRange.RandomInRange;
			Material material = curDrawFrame;
			while (curDrawFrame == material)
			{
				curDrawFrame = def.folderDrawMats.RandomListElement();
			}
			curDrawOffset = new Vector3(Rand.Range(-0.05f, 0.05f), 0f, Rand.Range(-0.05f, 0.05f));
		}
		if (parent == null && fireSize > 0.6f)
		{
			float num2 = fireSize * 0.01f;
			foreach (Thing item in Find.ThingGrid.ThingsAt(base.Position).ToList())
			{
				if (Rand.Value < num2 && item.CanEverAttachFire())
				{
					item.TryIgnite(fireSize / 2f);
				}
			}
		}
		ticksSinceDamage++;
		if ((float)ticksSinceDamage >= TicksBeforeDamage)
		{
			Thing thing = null;
			if (parent != null)
			{
				thing = parent;
			}
			else
			{
				List<Thing> list = (from t in Find.ThingGrid.ThingsAt(base.Position)
					where t.def.Flammable
					select t).ToList();
				if (list.Count > 0)
				{
					thing = list.RandomListElement();
				}
				if (thing == null)
				{
					Destroy();
					return;
				}
			}
			if (!thing.CanEverAttachFire() || fireSize > 0.6f)
			{
				BodyPartDamageInfo value = new BodyPartDamageInfo(null, BodyPartDepth.Outside);
				thing.TakeDamage(new DamageInfo(DamageTypeDefOf.Flame, 1, this, value));
			}
			ticksSinceDamage = 0;
		}
		ticksSinceSpark++;
		if ((float)ticksSinceSpark >= TicksBeforeSpark)
		{
			ThrowSpark();
			ticksSinceSpark = 0;
		}
		fireSize += 0.0005f;
		if (fireSize > 1.75f)
		{
			fireSize = 1.75f;
		}
		if (Find.WeatherManager.RainRate > 0.01f)
		{
			Thing building = base.Position.GetBuilding();
			if (((building != null && building.def.holdsRoof) || !Find.RoofGrid.Roofed(base.Position)) && Rand.Value < 0.04f)
			{
				TakeDamage(new DamageInfo(DamageTypeDefOf.Extinguish, 2, null));
			}
		}
	}

	public override void Draw()
	{
		float num = fireSize / 1.2f;
		if (num > 1.2f)
		{
			num = 1.2f;
		}
		Vector3 s = new Vector3(num, 1f, num);
		Matrix4x4 matrix = default(Matrix4x4);
		matrix.SetTRS(DrawPos, rotation.AsQuat, s);
		Graphics.DrawMesh(MeshPool.plane10, matrix, DrawMat(rotation), 0);
	}

	protected override void ApplyDamage(DamageInfo d)
	{
		if (d.Def == DamageTypeDefOf.Extinguish)
		{
			fireSize -= (float)d.Amount / 100f;
			if (fireSize <= 0.1f)
			{
				Destroy();
			}
		}
	}

	protected void ThrowSpark()
	{
		IntVec3 position = base.Position;
		position = ((!(Rand.Value < 0.8f)) ? (base.Position + GenRadial.ManualRadialPattern[Rand.RangeInclusive(10, 20)]) : (base.Position + GenRadial.ManualRadialPattern[Rand.RangeInclusive(1, 8)]));
		Spark spark = (Spark)GenSpawn.Spawn(ThingDef.Named("Spark"), base.Position);
		spark.Launch(this, new TargetPack(position));
	}
}
