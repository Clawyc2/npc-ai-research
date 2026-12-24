using Verse;

namespace RimWorld;

public static class InjuryDefOf
{
	public static InjuryDef Misc;

	public static InjuryDef Burn;

	public static InjuryDef Cut;

	public static InjuryDef Stab;

	public static InjuryDef Gunshot;

	public static InjuryDef Shredded;

	public static InjuryDef Bruise;

	public static InjuryDef Starvation;

	public static InjuryDef BloodLoss;

	public static void RebindDefs()
	{
		DefOfHelper.BindDefsFor<InjuryDef>(typeof(InjuryDefOf));
	}
}
