namespace Verse;

public static class PawnActivityUtility
{
	public static string HumanName(this PawnActivity activity, Pawn pawn)
	{
		switch (activity)
		{
		case PawnActivity.Consciousness:
			if (!pawn.def.race.isFlesh)
			{
				return "DataProcessing".Translate();
			}
			return "Consciousness".Translate();
		case PawnActivity.Sight:
			return "Sight".Translate();
		case PawnActivity.Hearing:
			return "Hearing".Translate();
		case PawnActivity.Moving:
			return "Moving".Translate();
		case PawnActivity.Working:
			return "Working".Translate();
		case PawnActivity.Talking:
			if (pawn.def.race.humanoid)
			{
				return "Talking".Translate();
			}
			return "Communication".Translate();
		case PawnActivity.Eating:
			return "Eating".Translate();
		case PawnActivity.Breathing:
			return "Breathing".Translate();
		case PawnActivity.BloodFiltration:
			return "BloodFiltration".Translate();
		case PawnActivity.BloodPumping:
			return "BloodPumping".Translate();
		case PawnActivity.Metabolism:
			return "Metabolism".Translate();
		default:
			return "Error";
		}
	}
}
