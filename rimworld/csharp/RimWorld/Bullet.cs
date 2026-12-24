using Verse;
using Verse.Sound;

namespace RimWorld;

public class Bullet : Projectile
{
	private const float StunChance = 0.1f;

	private static readonly SoundDef HitGroundSound = SoundDef.Named("BulletImpactGround");

	protected override void Impact(Thing hitThing)
	{
		base.Impact(hitThing);
		if (hitThing != null)
		{
			int damageAmountBase = def.projectile.damageAmountBase;
			BodyPartDamageInfo value = new BodyPartDamageInfo(null, null);
			DamageInfo dinfo = new DamageInfo(def.projectile.damageDef, damageAmountBase, launcher, ExactRotation.eulerAngles.y, value, equipment);
			hitThing.TakeDamage(dinfo);
			hitThing.def.soundBulletHit.PlayOneShot(base.Position);
			if (hitThing is Pawn pawn && !pawn.Incapacitated && Rand.Value < 0.1f)
			{
				hitThing.TakeDamage(new DamageInfo(DamageTypeDefOf.Stun, 10, launcher));
			}
		}
		else
		{
			HitGroundSound.PlayOneShot(base.Position);
			MoteMaker.MakeShotHitDirt(ExactPosition);
		}
	}
}
