using UnityEngine;
using Verse;

namespace RimWorld;

public class IncidentWorker_Eclipse : IncidentWorker
{
	public override bool StorytellerCanUseNow()
	{
		return !Find.MapConditionManager.ConditionIsActive(MapConditionDefOf.Eclipse);
	}

	public override bool TryExecute(IncidentParms parms)
	{
		if (Find.MapConditionManager.ConditionIsActive(MapConditionDefOf.Eclipse))
		{
			return false;
		}
		int ticksToExpire = Mathf.RoundToInt(Rand.Range(1.5f, 2.5f) * 20000f);
		Find.MapConditionManager.RegisterCondition(new MapCondition_Eclipse(ticksToExpire));
		string text = "EclipseIncident".Translate();
		Find.History.AddGameEvent(text, GameEventType.BadNonUrgent, sendLetter: true, string.Empty);
		return true;
	}
}
