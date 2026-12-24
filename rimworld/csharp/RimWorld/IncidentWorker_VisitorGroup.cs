using System.Collections.Generic;
using RimWorld.SquadAI;
using Verse;

namespace RimWorld;

public class IncidentWorker_VisitorGroup : IncidentWorker_NeutralGroup
{
	public override bool TryExecute(IncidentParms parms)
	{
		if (!TryResolveParms(parms))
		{
			return false;
		}
		List<Pawn> list = SpawnPawns(parms);
		string baseText;
		if (list.Count == 1)
		{
			baseText = "SingleVisitorArrives".Translate(list[0].story.adulthood.title.ToLower(), parms.faction.name, list[0].Name);
			baseText = GenText.TextAdjustedFor(list[0], baseText);
		}
		else
		{
			baseText = "GroupVisitorsArrive".Translate(parms.faction.name);
		}
		Find.History.AddGameEvent(baseText, GameEventType.Good, sendLetter: true, list[0], string.Empty);
		IntVec3 chillSpot = RCellFinder.RandomChillNearColonySpot(list[0].Position);
		StateGraph stateGraph = GraphMaker.VisitColonyGraph(parms.faction, chillSpot);
		BrainMaker.MakeNewBrain(parms.faction, stateGraph, list);
		return true;
	}
}
