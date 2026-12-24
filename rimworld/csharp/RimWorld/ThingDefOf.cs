using Verse;

namespace RimWorld;

public static class ThingDefOf
{
	public static ThingDef Silver;

	public static ThingDef Metal;

	public static ThingDef WoodLog;

	public static ThingDef DoorKey;

	public static ThingDef MealSurvivalPack;

	public static ThingDef NutrientPasteDispenser;

	public static ThingDef CookStove;

	public static ThingDef Rock;

	public static ThingDef Grave;

	public static ThingDef Fire;

	public static ThingDef DropPod;

	public static ThingDef CommsConsole;

	public static ThingDef PlantPotato;

	public static ThingDef FilthBlood;

	public static ThingDef EquipmentRack;

	public static ThingDef Medicine;

	public static ThingDef Sandbags;

	public static ThingDef CrashedShipPart;

	public static ThingDef Ship_Beam;

	public static ThingDef Ship_Reactor;

	public static ThingDef Ship_CryptosleepPod;

	public static ThingDef Ship_ComputerCore;

	public static ThingDef Ship_Engine;

	public static void RebindDefs()
	{
		DefOfHelper.BindDefsFor<ThingDef>(typeof(ThingDefOf));
	}
}
