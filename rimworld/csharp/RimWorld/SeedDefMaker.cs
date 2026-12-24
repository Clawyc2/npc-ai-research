using System.Collections.Generic;
using System.Linq;
using Verse;
using VerseBase;

namespace RimWorld;

public static class SeedDefMaker
{
	public static IEnumerable<ThingDef> ImpliedSeedDefs()
	{
		foreach (ThingDef plantDef in DefDatabase<ThingDef>.AllDefs.ToList())
		{
			if (plantDef.category == EntityCategory.Plant && plantDef.plant.shootsSeeds)
			{
				ThingDef seedDef = new ThingDef();
				seedDef.category = EntityCategory.Projectile;
				seedDef.eType = EntityType.Projectile;
				seedDef.tickerType = TickerType.Normal;
				seedDef.label = "Unspecified seed";
				seedDef.description = "Seed lacks desc.";
				seedDef.thingClass = typeof(Seed);
				seedDef.texturePath = "Things/Plant/Seed_Default";
				seedDef.altitudeLayer = AltitudeLayer.Projectile;
				seedDef.baseMaterial = MatBases.Transparent;
				seedDef.neverMultiSelect = true;
				seedDef.selectable = true;
				seedDef.useStandardHealth = true;
				seedDef.maxHealth = 20;
				seedDef.projectile = new ProjectileProperties();
				seedDef.projectile.speed = 1f;
				seedDef.defName = plantDef.defName + "_Seed";
				seedDef.label = plantDef.label + " seed";
				seedDef.seed_PlantDefToMake = plantDef;
				plantDef.plant.seedDef = seedDef;
				yield return seedDef;
			}
		}
	}
}
