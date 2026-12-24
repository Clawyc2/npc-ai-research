using System.Collections.Generic;
using Verse;

namespace RimWorld.SquadAI;

public static class BrainMaker
{
	public static Brain MakeNewBrain(Faction faction, StateGraph stateGraph, IEnumerable<Pawn> startingPawns = null)
	{
		stateGraph.ErrorCheck();
		Brain brain = new Brain();
		brain.loadID = Rand.Range(1, int.MaxValue);
		brain.faction = faction;
		brain.graph = stateGraph;
		if (faction.def.canFlee)
		{
			State_PanicFlee state_PanicFlee = new State_PanicFlee();
			foreach (State state in brain.graph.states)
			{
				Transition transition = new Transition(state, state_PanicFlee);
				transition.preActions.Add(new TransitionAction_Message("MessageFightersFleeing".Translate(brain.faction.def.pawnsPlural.CapitalizeFirst(), brain.faction.name)));
				transition.triggers.Add(new Trigger_FractionPawnsLost(0.5f));
				brain.graph.transitions.Add(transition);
			}
			brain.graph.states.Add(state_PanicFlee);
		}
		foreach (State state2 in brain.graph.states)
		{
			state2.MakeLoadId();
			state2.brain = brain;
		}
		brain.GotoState(stateGraph.StartingState);
		if (startingPawns != null)
		{
			foreach (Pawn startingPawn in startingPawns)
			{
				brain.AddPawn(startingPawn);
			}
		}
		return brain;
	}
}
