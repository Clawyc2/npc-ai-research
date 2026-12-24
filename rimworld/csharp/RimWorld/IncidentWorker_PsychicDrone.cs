using System.Linq;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public class IncidentWorker_PsychicDrone : IncidentWorker
{
	public override bool StorytellerCanUseNow()
	{
		if (Find.MapConditionManager.ConditionIsActive(MapConditionDefOf.PsychicDrone))
		{
			return false;
		}
		if (Find.ListerThings.ThingsOfDef(ThingDefOf.CrashedShipPart).Any())
		{
			return false;
		}
		return true;
	}

	public override bool TryExecute(IncidentParms parms)
	{
		Gender gender = ((!(Rand.Value < 0.5f)) ? Gender.Male : Gender.Female);
		if (Find.ListerPawns.FreeColonists.Any((Pawn col) => col.gender == gender))
		{
			gender = ((gender != Gender.Male) ? Gender.Male : Gender.Female);
		}
		int duration = Mathf.RoundToInt(Rand.Range(1.5f, 2.5f) * 20000f);
		MapCondition_PsychicDrone cond = new MapCondition_PsychicDrone(gender, duration);
		Find.MapConditionManager.RegisterCondition(cond);
		string text = "LetterIncidentPsychicDrone".Translate(gender.ToString().Translate().ToLower());
		Find.History.AddGameEvent(text, GameEventType.BadNonUrgent, sendLetter: true, string.Empty);
		SoundDef.Named("PsychicPulseGlobal").PlayOneShotOnCamera();
		return true;
	}
}
