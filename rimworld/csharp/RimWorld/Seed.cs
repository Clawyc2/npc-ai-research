using UnityEngine;
using Verse;

namespace RimWorld;

public class Seed : Projectile
{
	protected override void Impact(Thing hitThing)
	{
		if (def.seed_PlantDefToMake.CanPlantAt(base.Position))
		{
			float to = Find.FertilityGrid.FertilityAt(base.Position);
			float num = Mathf.Lerp(1f, to, def.seed_PlantDefToMake.plant.fertilityFactorPlantChance);
			if (Rand.Value < num)
			{
				GenSpawn.Spawn(def.seed_PlantDefToMake, base.Position);
			}
		}
		Destroy();
	}
}
