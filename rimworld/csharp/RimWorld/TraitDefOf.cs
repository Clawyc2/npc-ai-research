namespace RimWorld;

public static class TraitDefOf
{
	public static TraitDef Nudist;

	public static void RebindDefs()
	{
		DefOfHelper.BindDefsFor<TraitDef>(typeof(TraitDefOf));
	}
}
