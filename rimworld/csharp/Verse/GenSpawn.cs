using System.Linq;

namespace Verse;

public static class GenSpawn
{
	public static Thing Spawn(ThingDef def, IntVec3 loc)
	{
		return Spawn(ThingMaker.MakeThing(def), loc);
	}

	public static Thing Spawn(Thing newThing, IntVec3 loc)
	{
		return Spawn(newThing, loc, IntRot.north);
	}

	public static Thing Spawn(Thing newThing, IntVec3 loc, IntRot rot)
	{
		OverwriteExistingThings(loc, rot, newThing.def, reclaimResources: false);
		if (newThing.def.randomizeRotationOnSpawn)
		{
			newThing.rotation = IntRot.random;
		}
		else
		{
			newThing.rotation = rot;
		}
		newThing.SetPositionDirect(IntVec3.Invalid);
		newThing.Position = loc;
		newThing.SpawnSetup();
		return newThing;
	}

	public static void OverwriteExistingThings(IntVec3 newThingPos, IntRot newThingRot, EntityDef newDef, bool reclaimResources)
	{
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(newThingPos, newThingRot, newDef.size))
		{
			foreach (Thing item2 in Find.ThingGrid.ThingsAt(item).ToList())
			{
				if (SpawningWipes(newDef, item2.def))
				{
					DestroyMode mode = (reclaimResources ? DestroyMode.Cancel : DestroyMode.Vanish);
					item2.Destroy(mode);
				}
			}
		}
	}

	public static EntityDef BuiltDefOf(ThingDef def)
	{
		return (def.entityDefToBuild == null) ? def : def.entityDefToBuild;
	}

	public static bool SpawningWipes(EntityDef newEntDef, EntityDef oldEntDef)
	{
		if (newEntDef.category == EntityCategory.Attachment || newEntDef.category == EntityCategory.Mote || newEntDef.category == EntityCategory.Filth || newEntDef.category == EntityCategory.Projectile)
		{
			return false;
		}
		ThingDef thingDef = newEntDef as ThingDef;
		ThingDef thingDef2 = oldEntDef as ThingDef;
		if (thingDef == null || thingDef2 == null)
		{
			return false;
		}
		if (!thingDef2.destroyable)
		{
			return false;
		}
		if (thingDef.category == EntityCategory.Plant)
		{
			return false;
		}
		if (thingDef2.category == EntityCategory.Filth && thingDef.passability != 0)
		{
			return true;
		}
		EntityDef entityDef = BuiltDefOf(thingDef);
		EntityDef entityDef2 = BuiltDefOf(thingDef2);
		if (entityDef == null || entityDef2 == null)
		{
			return false;
		}
		if (thingDef2.eType == EntityType.Blueprint)
		{
			if (thingDef.eType == EntityType.Blueprint)
			{
				if (thingDef.entityDefToBuild.eType == EntityType.Door && thingDef2.entityDefToBuild.eType == EntityType.Wall)
				{
					return true;
				}
				if (thingDef2.entityDefToBuild.category == EntityCategory.Terrain)
				{
					if (thingDef.entityDefToBuild is ThingDef && thingDef.ThingDefToBuild.coversFloor)
					{
						return true;
					}
					if (thingDef.entityDefToBuild.category == EntityCategory.Terrain)
					{
						return true;
					}
				}
			}
			if (thingDef2.entityDefToBuild.eType == EntityType.Building_PowerConduit && thingDef.entityDefToBuild is ThingDef && (thingDef.entityDefToBuild as ThingDef).EverTransmitsPower)
			{
				return true;
			}
			return false;
		}
		if ((thingDef2.eType == EntityType.Frame || thingDef2.eType == EntityType.Blueprint) && thingDef2.entityDefToBuild.category == EntityCategory.Terrain && entityDef is ThingDef thingDef3 && !thingDef3.CoexistsWithFloors)
		{
			return true;
		}
		if (thingDef2.eType == EntityType.DropPod)
		{
			return false;
		}
		if (thingDef.eType == EntityType.DropPod)
		{
			if (thingDef2.eType == EntityType.DropPod)
			{
				return false;
			}
			if (thingDef2.category == EntityCategory.Building && thingDef2.passability == Traversability.Impassable)
			{
				return true;
			}
			return false;
		}
		if (thingDef.category == EntityCategory.Building)
		{
			if (thingDef.passability != 0 && thingDef2.eType == EntityType.Chunk)
			{
				return true;
			}
			if (thingDef.BlockPlanting && thingDef2.category == EntityCategory.Plant)
			{
				return true;
			}
			if (entityDef.category != EntityCategory.Terrain && entityDef2.category == EntityCategory.Building)
			{
				return true;
			}
		}
		return false;
	}

	public static bool CanPlaceBlueprintOver(EntityDef newDef, ThingDef oldDef)
	{
		if (oldDef.eType == EntityType.Chunk)
		{
			return true;
		}
		if (newDef.eType == EntityType.Building_PowerPlantGeothermal && oldDef.eType == EntityType.SteamGeyser)
		{
			return true;
		}
		if (oldDef.eType == EntityType.Plant && oldDef.passability == Traversability.Impassable && newDef.category == EntityCategory.Building && !((ThingDef)newDef).building.canPlaceOverImpassablePlant)
		{
			return false;
		}
		if (oldDef.category == EntityCategory.Building || oldDef.eType == EntityType.Blueprint || oldDef.eType == EntityType.Frame)
		{
			EntityDef entityDef = oldDef.entityDefToBuild;
			if (entityDef == null)
			{
				entityDef = oldDef;
			}
			if (newDef.eType == EntityType.Door && entityDef.eType == EntityType.Wall)
			{
				return true;
			}
			if (newDef is ThingDef thingDef && thingDef.EverTransmitsPower && newDef.eType != EntityType.Building_PowerConduit && entityDef.eType == EntityType.Building_PowerConduit)
			{
				return true;
			}
			if (newDef.category == EntityCategory.Terrain && entityDef is ThingDef && ((ThingDef)entityDef).CoexistsWithFloors)
			{
				return true;
			}
			if (entityDef.category == EntityCategory.Terrain && newDef.category != EntityCategory.Terrain)
			{
				return true;
			}
			return false;
		}
		return true;
	}
}
