using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class IncidentDefUtility
{
	public static IEnumerable<IncidentDef> CurrentlyUsableIncidents => DefDatabase<IncidentDef>.AllDefs.Where((IncidentDef def) => def.Worker.StorytellerCanUseNow());

	public static IncidentDef RandomBigThreat()
	{
		return DefDatabase<IncidentDef>.AllDefs.Where((IncidentDef def) => def.threatLevel >= IncidentThreatLevel.BigThreat).ToList().RandomElementByWeight((IncidentDef def) => def.chance);
	}

	public static IncidentDef RandomSmallThreat()
	{
		return DefDatabase<IncidentDef>.AllDefs.Where((IncidentDef def) => def.threatLevel == IncidentThreatLevel.SmallThreat).ToList().RandomElementByWeight((IncidentDef def) => def.chance);
	}
}
