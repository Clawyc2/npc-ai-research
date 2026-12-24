using Verse;

namespace RimWorld;

public static class MapConditionDefOf
{
	public static MapConditionDef SolarFlare;

	public static MapConditionDef Eclipse;

	public static MapConditionDef PsychicDrone;

	public static void RebindDefs()
	{
		DefOfHelper.BindDefsFor<MapConditionDef>(typeof(MapConditionDefOf));
	}
}
