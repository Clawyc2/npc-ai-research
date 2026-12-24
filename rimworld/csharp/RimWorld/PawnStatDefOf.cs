namespace RimWorld;

public static class PawnStatDefOf
{
	public static PawnStatDef MoveSpeed;

	public static PawnStatDef PsychicSensitivity;

	public static PawnStatDef MentalBreakThreshold;

	public static PawnStatDef WorkSpeed;

	public static void RebindDefs()
	{
		DefOfHelper.BindDefsFor<PawnStatDef>(typeof(PawnStatDefOf));
	}
}
