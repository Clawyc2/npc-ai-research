using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public class IncidentWorker_AnimalInsanitySingle : IncidentWorker
{
	private const int FixedPoints = 30;

	public override bool TryExecute(IncidentParms parms)
	{
		int maxPoints = 150;
		if (GenDate.DaysPassed < 14)
		{
			maxPoints = 40;
		}
		List<Pawn> list = Find.ListerPawns.AllPawns.Where((Pawn p) => !p.RaceProps.humanoid && p.kindDef.pointsCost <= (float)maxPoints).ToList();
		if (list.Count == 0)
		{
			return false;
		}
		Pawn pawn = list.RandomListElement();
		PsychologyUtility.TryDoMentalBreak(pawn, SanityState.Psychotic);
		string text = "AnimalInsanitySingle".Translate(pawn.Label.ToLower());
		Find.History.AddGameEvent(text, GameEventType.BadUrgent, sendLetter: true, pawn, string.Empty);
		return true;
	}
}
