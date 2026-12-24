using RimWorld.SquadAI;
using Verse;
using Verse.AI;

namespace RimWorld;

public static class PsychologyUtility
{
	public static void TryDoMentalBreak(Pawn pawn)
	{
		if (pawn.thinker.mindState.Sanity == SanityState.Normal)
		{
			int num = Rand.Range(0, 3);
			if (pawn.JailerFaction != null)
			{
				num = 0;
			}
			switch (num)
			{
			case 0:
				TryDoMentalBreak(pawn, SanityState.Psychotic);
				break;
			case 1:
				TryDoMentalBreak(pawn, SanityState.GiveUpExit);
				break;
			case 2:
				TryDoMentalBreak(pawn, SanityState.DazedWander);
				break;
			}
		}
	}

	public static void TryDoMentalBreak(Pawn pawn, SanityState state)
	{
		if (pawn.holder != null)
		{
			return;
		}
		if (pawn.IsColonist || pawn.IsPrisonerOfColony)
		{
			string text = string.Empty;
			switch (state)
			{
			case SanityState.Psychotic:
				text = "MentalBreakRampage".Translate(pawn);
				break;
			case SanityState.GiveUpExit:
				text = "MentalBreakLeave".Translate(pawn);
				break;
			case SanityState.DazedWander:
				text = "MentalBreakDaze".Translate(pawn);
				break;
			}
			if (text != string.Empty)
			{
				Find.History.AddGameEvent(text, GameEventType.BadUrgent, sendLetter: true, pawn, string.Empty);
			}
		}
		if (pawn.playerController != null && pawn.playerController.Drafted)
		{
			pawn.playerController.Drafted = false;
		}
		pawn.MindState.Sanity = state;
		pawn.jobs.EndCurrentJob(JobCondition.ForcedInterrupt);
		pawn.GetSquadBrain()?.Notify_PawnLost(pawn, PawnLostCondition.MentalBreak);
	}
}
