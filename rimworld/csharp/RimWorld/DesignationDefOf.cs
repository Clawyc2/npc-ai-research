using Verse;

namespace RimWorld;

public static class DesignationDefOf
{
	public static DesignationDef Haul;

	public static DesignationDef Mine;

	public static DesignationDef Deconstruct;

	public static DesignationDef CutPlant;

	public static DesignationDef HarvestPlant;

	public static DesignationDef Hunt;

	public static DesignationDef Claim;

	public static void RebindDefs()
	{
		DefOfHelper.BindDefsFor<DesignationDef>(typeof(DesignationDefOf));
	}
}
