using Verse;

namespace RimWorld;

public static class IncidentMakerUtility
{
	private const float PointsPer1000Wealth = 26f;

	private const float WealthBase = 2000f;

	private const float PointsPerColonist = 30f;

	private const float MinMaxSquadCost = 50f;

	public static IncidentParms DefaultParmsNow(StorytellerDef tellerDef)
	{
		IncidentParms incidentParms = new IncidentParms();
		float num = Find.StoryWatcher.watcherWealth.WealthTotal - 2000f;
		float num2 = num / 1000f * 26f;
		float num3 = (float)Find.ListerPawns.FreeColonistsCount * 30f;
		incidentParms.threatPoints = num2 + num3;
		incidentParms.threatPoints *= Find.StoryWatcher.watcherRampUp.TotalThreatPointsFactor;
		incidentParms.threatPoints *= Find.Storyteller.challengeScale;
		switch (Find.StoryWatcher.statsRecord.numBigThreats)
		{
		case 0:
			incidentParms.threatPoints = 35f;
			incidentParms.raidForceOneIncap = true;
			incidentParms.raidNeverFleeIndividual = true;
			incidentParms.raidMaxSquadCost = 40f;
			break;
		case 1:
			incidentParms.threatPoints *= 0.5f;
			incidentParms.raidMaxSquadCost = 40f;
			break;
		case 2:
			incidentParms.threatPoints *= 0.7f;
			incidentParms.raidMaxSquadCost = 120f;
			break;
		case 3:
			incidentParms.threatPoints *= 0.8f;
			incidentParms.raidMaxSquadCost = 120f;
			break;
		case 4:
			incidentParms.threatPoints *= 0.9f;
			incidentParms.raidMaxSquadCost = 220f;
			break;
		default:
			incidentParms.threatPoints *= 1f;
			incidentParms.raidMaxSquadCost = incidentParms.threatPoints * 0.5f;
			break;
		}
		if (incidentParms.raidMaxSquadCost < 50f)
		{
			incidentParms.raidMaxSquadCost = 50f;
		}
		if (incidentParms.threatPoints < 0f)
		{
			incidentParms.threatPoints = 0f;
		}
		return incidentParms;
	}
}
