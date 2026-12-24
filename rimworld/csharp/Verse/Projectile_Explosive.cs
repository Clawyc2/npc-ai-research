namespace Verse;

public class Projectile_Explosive : Projectile
{
	private int ticksToDetonation;

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref ticksToDetonation, "ticksToDetonation", 0);
	}

	public override void Tick()
	{
		base.Tick();
		if (ticksToDetonation > 0)
		{
			ticksToDetonation--;
			if (ticksToDetonation <= 0)
			{
				Explode();
			}
		}
	}

	protected override void Impact(Thing hitThing)
	{
		if (def.projectile.explosionDelay == 0)
		{
			Explode();
			return;
		}
		landed = true;
		ticksToDetonation = def.projectile.explosionDelay;
	}

	protected virtual void Explode()
	{
		Destroy();
		BodyPartDamageInfo value = new BodyPartDamageInfo(null, BodyPartDepth.Outside);
		ExplosionInfo explosionInfo = default(ExplosionInfo);
		explosionInfo.center = base.Position;
		explosionInfo.radius = def.projectile.explosionRadius;
		explosionInfo.dinfo = new DamageInfo(def.projectile.damageDef, 999, launcher, value);
		explosionInfo.preExplosionSpawnThingDef = def.projectile.preExplosionSpawnThingDef;
		explosionInfo.postExplosionSpawnThingDef = def.projectile.postExplosionSpawnThingDef;
		explosionInfo.explosionSpawnChance = def.projectile.explosionSpawnChance;
		explosionInfo.explosionSound = def.projectile.soundExplode;
		explosionInfo.projectile = def;
		explosionInfo.Explode();
	}
}
