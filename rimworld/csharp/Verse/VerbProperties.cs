using System;
using RimWorld;
using UnityEngine;

namespace Verse;

public class VerbProperties
{
	private const float DistTouch = 4f;

	private const float DistShort = 15f;

	private const float DistMedium = 30f;

	private const float DistLong = 50f;

	[LoadAlias("id")]
	public VerbCategory category = VerbCategory.Nonnative;

	public Type verbClass;

	public string label = "Verb label";

	public string description = "Verb needs description.";

	public int warmupTicks;

	public int cooldownTicks;

	public float minRange;

	public float range = 1f;

	public int burstShotCount = 1;

	public int ticksBetweenBurstShots = 15;

	public SoundDef fireSound;

	public float noiseRadius;

	public bool hasStandardCommand;

	public bool targetable = true;

	public TargetingParameters targetParams = new TargetingParameters();

	public bool requireLineOfSight = true;

	public bool mustCastOnOpenGround;

	public bool ai_IsBuildingDestroyer;

	public bool ai_IsWeapon = true;

	public bool ai_IsIncendiary;

	public ThingDef projectileDef;

	public bool canMiss;

	public float forcedMissRadius;

	public float accuracyTouch = 1f;

	public float accuracyShort = 1f;

	public float accuracyMedium = 1f;

	public float accuracyLong = 1f;

	public bool NeedsLineOfSight => !projectileDef.projectile.flyOverhead;

	public string AccuracySummaryString => accuracyTouch.ToStringPercent() + " - " + accuracyShort.ToStringPercent() + " - " + accuracyMedium.ToStringPercent() + " - " + accuracyLong.ToStringPercent();

	public float HitMultiplierAtDist(float dist)
	{
		float num = ((dist <= 4f) ? accuracyTouch : ((dist <= 15f) ? Mathf.Lerp(accuracyTouch, accuracyShort, (dist - 4f) / 11f) : ((dist <= 30f) ? Mathf.Lerp(accuracyShort, accuracyMedium, (dist - 15f) / 15f) : ((!(dist <= 50f)) ? accuracyLong : Mathf.Lerp(accuracyMedium, accuracyLong, (dist - 30f) / 20f)))));
		if (num < 0.01f)
		{
			num = 0.01f;
		}
		if (num > 1f)
		{
			num = 1f;
		}
		return num;
	}
}
