using System;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public class Mineable : Building
{
	private int nonMiningDamageTaken;

	protected override void ApplyDamage(DamageInfo damage)
	{
		if (damage.Def.harmsHealth && damage.Def != DamageTypeDefOf.Mining)
		{
			int num = Math.Min(damage.Amount, health);
			nonMiningDamageTaken += num;
		}
		base.ApplyDamage(damage);
	}

	public override void Destroy(DestroyMode mode)
	{
		base.Destroy(mode);
		if (mode != DestroyMode.Kill)
		{
			return;
		}
		def.building.mineableSoundMined.PlayOneShot(base.Position);
		if (def.building.mineableThing != null && Rand.Value < def.building.mineableDropChance)
		{
			Thing thing = ThingMaker.MakeThing(def.building.mineableThing);
			if (thing.def.stackLimit == 1)
			{
				thing.stackCount = 1;
			}
			else
			{
				float num = def.building.mineableNonMinedEfficiency + (1f - def.building.mineableNonMinedEfficiency) * (1f - (float)nonMiningDamageTaken / (float)def.maxHealth);
				thing.stackCount = Mathf.CeilToInt((float)def.building.mineableYield * num);
			}
			GenSpawn.Spawn(thing, base.Position);
		}
	}
}
