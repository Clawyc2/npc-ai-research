using Verse;

namespace RimWorld;

public class IncidentWorker_SolarFlare : IncidentWorker
{
	public override bool StorytellerCanUseNow()
	{
		return !Find.MapConditionManager.ConditionIsActive(MapConditionDefOf.SolarFlare);
	}

	public override bool TryExecute(IncidentParms parms)
	{
		if (Find.MapConditionManager.ConditionIsActive(MapConditionDefOf.SolarFlare))
		{
			return false;
		}
		int ticksToExpire = Rand.Range(12000, 28000);
		Find.MapConditionManager.RegisterCondition(new MapCondition(MapConditionDefOf.SolarFlare, ticksToExpire));
		Find.History.AddGameEvent("LetterSolarFlare".Translate(), GameEventType.BadNonUrgent, sendLetter: true, string.Empty);
		return true;
	}
}
