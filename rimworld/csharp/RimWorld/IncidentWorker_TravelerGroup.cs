using System.Collections.Generic;
using RimWorld.SquadAI;
using Verse;

namespace RimWorld;

public class IncidentWorker_TravelerGroup : IncidentWorker_NeutralGroup
{
	public override bool TryExecute(IncidentParms parms)
	{
		if (!TryResolveParms(parms))
		{
			return false;
		}
		if (!RCellFinder.TryFindTravelDestFrom(parms.spawnCenter, out var travelDest))
		{
			Log.Warning(string.Concat("Failed to do traveler incident from ", parms.spawnCenter, ": couldn't find anywhere for the traveler to go."));
			return false;
		}
		List<Pawn> list = SpawnPawns(parms);
		string baseText;
		if (list.Count == 1)
		{
			baseText = "SingleTravelerPassing".Translate(list[0].story.adulthood.title.ToLower(), parms.faction.name, list[0].Name);
			baseText = GenText.TextAdjustedFor(list[0], baseText);
		}
		else
		{
			baseText = "GroupTravelersPassing".Translate(parms.faction.name);
		}
		Find.History.AddGameEvent(baseText, GameEventType.Good, sendLetter: true, list[0], string.Empty);
		StateGraph stateGraph = GraphMaker.TravelAndExitGraph(travelDest);
		BrainMaker.MakeNewBrain(parms.faction, stateGraph, list);
		return true;
	}
}
