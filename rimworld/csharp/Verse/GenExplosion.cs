using System.Linq;
using RimWorld;

namespace Verse;

public static class GenExplosion
{
	public const int StandardBombDamage = 50;

	public const int StandardFlameDamage = 10;

	public const int StandardStunDamage = 35;

	public const int StandardEMPDamage = 60;

	public static void DoExplosion(IntVec3 loc, float radius, DamageTypeDef damType, Thing instigator, SoundDef explosionSound = null, ThingDef projectile = null)
	{
		ExplosionInfo explosionInfo = default(ExplosionInfo);
		explosionInfo.center = loc;
		explosionInfo.radius = radius;
		int amount = 0;
		if (damType == DamageTypeDefOf.Bomb)
		{
			amount = 50;
		}
		if (damType == DamageTypeDefOf.Flame)
		{
			amount = 10;
		}
		if (damType == DamageTypeDefOf.Stun)
		{
			amount = 35;
		}
		if (damType == DamageTypeDefOf.EMP)
		{
			amount = 60;
		}
		if (projectile != null)
		{
			amount = projectile.projectile.damageAmountBase;
		}
		BodyPartDamageInfo value = new BodyPartDamageInfo(null, BodyPartDepth.Outside);
		if (explosionInfo.dinfo.Def == DamageTypeDefOf.Bomb)
		{
			value = new BodyPartDamageInfo(null, null);
		}
		explosionInfo.dinfo = new DamageInfo(damType, amount, instigator, value);
		explosionInfo.explosionSound = explosionSound;
		explosionInfo.projectile = projectile;
		explosionInfo.Explode();
	}

	public static void DrawPredictedAreaOfEffect(IntVec3 loc, float radius)
	{
		ExplosionInfo explosionInfo = default(ExplosionInfo);
		explosionInfo.center = loc;
		explosionInfo.radius = radius;
		BodyPartDamageInfo value = new BodyPartDamageInfo(null, BodyPartDepth.Outside);
		explosionInfo.dinfo = new DamageInfo(DamageTypeDefOf.Bomb, 50, null, value);
		GenDraw.DrawFieldEdges(explosionInfo.CellsToHit().ToList());
	}
}
