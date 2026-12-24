using System.Collections.Generic;
using System.Linq;
using RimWorld.SquadAI;
using Verse;

namespace RimWorld;

public class IncidentWorker_AgentRevealed : IncidentWorker
{
	public override bool StorytellerCanUseNow()
	{
		return Find.ListerPawns.FreeColonistsCount > 7 && Find.ListerPawns.FreeColonists.Where((Pawn p) => CanBeAgent(p)).Count() > 6 && FindAgentFaction() != null;
	}

	private bool CanBeAgent(Pawn p)
	{
		return p.Faction == Faction.OfColony && !p.Incapacitated && !p.Sleeping() && (float)p.healthTracker.Health > (float)p.healthTracker.MaxHealth * 0.6f;
	}

	private Faction FindAgentFaction()
	{
		IEnumerable<Faction> source = Find.FactionManager.AllFactions.Where((Faction fac) => fac.def.humanoidFaction && fac.IsHostileToward(Faction.OfColony));
		if (!source.Any())
		{
			return null;
		}
		return source.RandomElement();
	}

	public override bool TryExecute(IncidentParms parms)
	{
		Faction faction = FindAgentFaction();
		if (faction == null)
		{
			return false;
		}
		IEnumerable<Pawn> source = Find.ListerPawns.FreeColonists.Where((Pawn p) => CanBeAgent(p));
		Pawn pawn = source.ElementAt(Rand.Range(3, source.Count() - 1));
		if (pawn == null)
		{
			return false;
		}
		pawn.ChangePawnFactionTo(faction);
		List<Pawn> list = new List<Pawn>();
		list.Add(pawn);
		State singleState = new State_ExitMapNearest();
		StateGraph stateGraph = GraphMaker.SingleStateGraph(singleState);
		BrainMaker.MakeNewBrain(faction, stateGraph, list);
		string text = "LetterAgentRevealed".Translate(pawn.Name, faction.GetLabel());
		Find.History.AddGameEvent(text, GameEventType.BadUrgent, sendLetter: true, pawn, string.Empty);
		return true;
	}
}
