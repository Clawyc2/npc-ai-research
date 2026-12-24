namespace Verse;

public class MapConditionDef : Def
{
	public static MapConditionDef Named(string defName)
	{
		return DefDatabase<MapConditionDef>.GetNamed(defName);
	}
}
