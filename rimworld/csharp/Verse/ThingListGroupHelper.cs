using System;

namespace Verse;

public static class ThingListGroupHelper
{
	public static readonly ThingRequestGroup[] AllGroups;

	static ThingListGroupHelper()
	{
		int length = Enum.GetValues(typeof(ThingRequestGroup)).Length;
		AllGroups = new ThingRequestGroup[length];
		int num = 0;
		foreach (object value in Enum.GetValues(typeof(ThingRequestGroup)))
		{
			AllGroups[num] = (ThingRequestGroup)(int)value;
			num++;
		}
	}

	public static bool Includes(this ThingRequestGroup group, ThingDef def)
	{
		switch (group)
		{
		case ThingRequestGroup.Undefined:
			return false;
		case ThingRequestGroup.Nothing:
			return false;
		case ThingRequestGroup.Everything:
			return true;
		case ThingRequestGroup.HaulableEver:
			return def.EverHaulable;
		case ThingRequestGroup.HaulableAlways:
			return def.alwaysHaulable;
		case ThingRequestGroup.CultivatedPlant:
			return def.category == EntityCategory.Plant && Find.Map.Biome.CommonalityOfPlant(def) == 0f;
		case ThingRequestGroup.Edible:
			return def.IsFood;
		case ThingRequestGroup.EdibleNotPlant:
			return def.IsFood && def.category != EntityCategory.Plant;
		case ThingRequestGroup.HasGUIOverlay:
			return def.drawGUIOverlay;
		case ThingRequestGroup.Corpse:
			return def.eType == EntityType.Corpse;
		case ThingRequestGroup.Filth:
			return def.category == EntityCategory.Filth;
		case ThingRequestGroup.Blueprint:
			return def.eType == EntityType.Blueprint;
		case ThingRequestGroup.Building:
			return def.category == EntityCategory.Building;
		case ThingRequestGroup.Construction:
			return def.eType == EntityType.Blueprint || def.eType == EntityType.Frame;
		case ThingRequestGroup.BuildingArtificial:
			return (def.category == EntityCategory.Building || def.eType == EntityType.Frame) && (def.building == null || !def.building.naturalBuilding);
		case ThingRequestGroup.BuildingFrames:
			return def.eType == EntityType.Frame;
		case ThingRequestGroup.Pawn:
			return def.category == EntityCategory.Pawn;
		default:
			Log.Error("Not implemented group: " + group);
			return false;
		}
	}
}
