using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace RimWorld;

public class IncidentWorker_AnimalInsanity : IncidentWorker
{
	public override bool TryExecute(IncidentParms parms)
	{
		if (parms.threatPoints <= 0f)
		{
			Log.Error("AnimalInsanity running without points.");
			parms.threatPoints = (int)(Find.StoryWatcher.watcherStrength.StrengthRating * 50f);
		}
		float adjustedPoints = parms.threatPoints;
		if (adjustedPoints > 250f)
		{
			adjustedPoints -= 250f;
			adjustedPoints *= 0.5f;
			adjustedPoints += 250f;
		}
		List<PawnKindDef> list = DefDatabase<PawnKindDef>.AllDefs.Where((PawnKindDef def) => !def.race.race.humanoid && def.pointsCost <= adjustedPoints).ToList();
		list.RemoveAll((PawnKindDef d) => Find.ListerPawns.AllPawns.Where((Pawn p) => p.kindDef == d).Count() < 3);
		if (list.Count == 0)
		{
			return false;
		}
		PawnKindDef animalDef = list.RandomListElement();
		List<Pawn> source = Find.ListerPawns.AllPawns.Where((Pawn p) => p.kindDef == animalDef).ToList();
		float pointsCost = animalDef.pointsCost;
		float num = 0f;
		int num2 = 0;
		Pawn pawn = null;
		foreach (Pawn item in source.InRandomOrder())
		{
			if (num + pointsCost > adjustedPoints)
			{
				break;
			}
			PsychologyUtility.TryDoMentalBreak(item, SanityState.Psychotic);
			num += pointsCost;
			num2++;
			pawn = item;
		}
		if (num == 0f)
		{
			return false;
		}
		string text = ((num2 != 1) ? "AnimalInsanityMultiple".Translate(animalDef.label.ToLower()) : "AnimalInsanitySingle".Translate(animalDef.label.ToLower()));
		Find.History.AddGameEvent(text, GameEventType.BadUrgent, sendLetter: true, pawn, string.Empty);
		SoundDef.Named("PsychicPulseGlobal").PlayOneShotOnCamera();
		Find.CameraMap.shaker.DoShake(1f);
		return true;
	}
}
