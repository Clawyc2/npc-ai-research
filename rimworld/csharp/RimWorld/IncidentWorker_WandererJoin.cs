using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class IncidentWorker_WandererJoin : IncidentWorker
{
	public override bool TryExecute(IncidentParms parms)
	{
		IntVec3 loc = GenCellFinder.RandomEdgeCellWith((IntVec3 sq) => sq.CanReachColony());
		List<string> list = new List<string>();
		list.Add("Villager");
		string text = list.RandomListElement();
		Pawn pawn = PawnGenerator.GeneratePawn(text, Faction.OfColony);
		GenSpawn.Spawn(pawn, loc);
		string baseText = "WandererJoin".Translate(text.ToLower(), pawn.story.adulthood.title.ToLower());
		baseText = GenText.TextAdjustedFor(pawn, baseText);
		Find.History.AddGameEvent(baseText, GameEventType.Good, sendLetter: true, pawn, string.Empty);
		Find.Storyteller.intenderPopulation.Notify_PopulationGainIncident();
		return true;
	}
}
