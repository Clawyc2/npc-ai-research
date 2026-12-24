using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse.Sound;

namespace Verse;

public struct ExplosionInfo
{
	public const float BombBuildingDamageMultiplier = 2f;

	private const float CamShakeMultiplier = 4f;

	public IntVec3 center;

	public float radius;

	public DamageInfo dinfo;

	public ThingDef preExplosionSpawnThingDef;

	public ThingDef postExplosionSpawnThingDef;

	public float explosionSpawnChance;

	public SoundDef explosionSound;

	public ThingDef projectile;

	private static List<IntVec3> hitCells = new List<IntVec3>();

	private static List<Thing> damagedThings = new List<Thing>();

	private static readonly SoundDef ExplosionSoundBomb = SoundDef.Named("Explosion_Bomb");

	private static readonly SoundDef ExplosionSoundFire = SoundDef.Named("Explosion_Fire");

	private static readonly SoundDef ExplosionSoundEMP = SoundDef.Named("Explosion_EMP");

	public void Explode()
	{
		BodyPartDamageInfo value = new BodyPartDamageInfo(null, BodyPartDepth.Outside);
		if (dinfo.Def == DamageTypeDefOf.Bomb)
		{
			value = new BodyPartDamageInfo(null, null);
		}
		if (dinfo.Def == DamageTypeDefOf.Bomb)
		{
			dinfo = new DamageInfo(DamageTypeDefOf.Bomb, 50, dinfo.Instigator, value, projectile);
		}
		if (dinfo.Def == DamageTypeDefOf.Flame)
		{
			dinfo = new DamageInfo(DamageTypeDefOf.Flame, 10, dinfo.Instigator, value, projectile);
		}
		if (dinfo.Def == DamageTypeDefOf.Stun)
		{
			dinfo = new DamageInfo(DamageTypeDefOf.Stun, 35, dinfo.Instigator, value, projectile);
		}
		if (dinfo.Def == DamageTypeDefOf.EMP)
		{
			dinfo = new DamageInfo(DamageTypeDefOf.EMP, 60, dinfo.Instigator, value, projectile);
		}
		if (projectile != null)
		{
			dinfo.ForceSetAmount(projectile.projectile.damageAmountBase);
		}
		bool flag = dinfo.Def == DamageTypeDefOf.EMP;
		foreach (IntVec3 item in CellsToHit())
		{
			hitCells.Add(item);
		}
		for (int i = 0; i < hitCells.Count; i++)
		{
			AffectSquare(hitCells[i], flag);
		}
		damagedThings.Clear();
		if (!flag)
		{
			float magnitude = (center.ToVector3() - Find.CameraMap.transform.position).magnitude;
			Find.CameraMap.shaker.DoShake(4f * radius / magnitude);
		}
		MoteMaker.ThrowFlash(center, "ExplosionFlash", radius * 6f);
		if (flag)
		{
			for (int j = 0; j < 28; j++)
			{
				MoteMaker.TryThrowElectricalSpark(center.ToVector3Shifted() + Gen.RandomHorizontalVector(radius * 0.7f));
			}
		}
		else
		{
			for (int k = 0; k < 4; k++)
			{
				MoteMaker.TryThrowSmoke(center.ToVector3Shifted() + Gen.RandomHorizontalVector(radius * 0.7f), radius * 0.6f);
			}
		}
		if ((!Prefs.DevMode) ? (!explosionSound.NullOrUndefined()) : (explosionSound != null))
		{
			explosionSound.PlayOneShot(center);
		}
		else
		{
			if (dinfo.Def == DamageTypeDefOf.Bomb)
			{
				ExplosionSoundBomb.PlayOneShot(center);
			}
			if (dinfo.Def == DamageTypeDefOf.Stun)
			{
				ExplosionSoundBomb.PlayOneShot(center);
			}
			if (dinfo.Def == DamageTypeDefOf.Flame)
			{
				ExplosionSoundFire.PlayOneShot(center);
			}
			if (dinfo.Def == DamageTypeDefOf.EMP)
			{
				ExplosionSoundEMP.PlayOneShot(center);
			}
		}
		hitCells.Clear();
	}

	public IEnumerable<IntVec3> CellsToHit()
	{
		List<IntVec3> list = new List<IntVec3>();
		int num = GenRadial.NumCellsInRadius(radius);
		for (int i = 0; i < num; i++)
		{
			IntVec3 intVec = center + GenRadial.RadialPattern[i];
			if (intVec.InBounds() && GenSight.LineOfSight(center, intVec, skipFirstSquare: true))
			{
				list.Add(intVec);
			}
		}
		List<IntVec3> list2 = new List<IntVec3>();
		foreach (IntVec3 item in list)
		{
			if (!item.Walkable())
			{
				continue;
			}
			foreach (IntVec3 item2 in item.AdjacentSquaresCardinal())
			{
				if (item2.WithinHorizontalDistanceOf(center, radius) && item2.InBounds() && !item2.Standable() && item2.GetBuilding() != null)
				{
					list2.Add(item2);
				}
			}
		}
		return list.Concat(list2).Distinct();
	}

	private void AffectSquare(IntVec3 c, bool EMP)
	{
		if (c.InBounds())
		{
			if (EMP)
			{
				MoteMaker.ThrowEMPExplosionCell(c);
			}
			else
			{
				MoteMaker.ThrowExplosionCell(c);
			}
			TrySpawnThingIn(c, preExplosionSpawnThingDef);
			List<Thing> list = Find.ThingGrid.ThingsListAt(c);
			for (int i = 0; i < list.Count; i++)
			{
				DoDamageTo(list[i]);
			}
			TrySpawnThingIn(c, postExplosionSpawnThingDef);
			if (dinfo.Def == DamageTypeDefOf.Flame)
			{
				FireUtility.TryStartFireIn(c, Rand.Range(0.2f, 0.6f));
			}
		}
	}

	private void TrySpawnThingIn(IntVec3 c, ThingDef thingDef)
	{
		if (thingDef == null || !(Rand.Value < explosionSpawnChance))
		{
			return;
		}
		if (thingDef.thingClass == typeof(LiquidFuel))
		{
			LiquidFuel liquidFuel = (LiquidFuel)Find.ThingGrid.ThingAt(c, thingDef);
			if (liquidFuel != null)
			{
				liquidFuel.Refill();
				return;
			}
		}
		GenSpawn.Spawn(thingDef, c);
	}

	private void DoDamageTo(Thing t)
	{
		if (t.def.category == EntityCategory.Mote || damagedThings.Contains(t))
		{
			return;
		}
		damagedThings.Add(t);
		if (dinfo.Def == DamageTypeDefOf.Bomb && t.def.eType == EntityType.Fire)
		{
			t.Destroy();
			return;
		}
		DamageInfo damageInfo = new DamageInfo(direction: (!(t.Position == center)) ? (t.Position - center).AngleFlat : ((float)Rand.RangeInclusive(0, 359)), def: dinfo.Def, amount: dinfo.Amount, instigator: dinfo.Instigator, part: dinfo.Part, source: dinfo.Source);
		if (damageInfo.Def == DamageTypeDefOf.Bomb && t.def.category == EntityCategory.Building)
		{
			int amount = (int)Math.Round((float)damageInfo.Amount * 2f);
			damageInfo = new DamageInfo(dinfo.Def, amount, dinfo.Instigator, damageInfo.Direction);
		}
		t.TakeDamage(damageInfo);
	}
}
