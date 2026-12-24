using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld.SquadAI;

public class StateGraph : Saveable
{
	public List<State> states = new List<State>();

	public List<Transition> transitions = new List<Transition>();

	private static HashSet<State> checkedStates;

	public State StartingState
	{
		get
		{
			return states[0];
		}
		set
		{
			if (states.Contains(value))
			{
				states.Remove(value);
			}
			states.Insert(0, value);
		}
	}

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref states, "states", LookMode.Deep);
		Scribe_Collections.LookList(ref transitions, "transitions", LookMode.Deep);
	}

	public State AttachSubgraph(StateGraph subGraph)
	{
		foreach (State state in subGraph.states)
		{
			states.Add(state);
		}
		foreach (Transition transition in subGraph.transitions)
		{
			transitions.Add(transition);
		}
		return subGraph.StartingState;
	}

	public void ErrorCheck()
	{
		State state;
		foreach (State item in states.Distinct())
		{
			state = item;
			int num = states.Where((State s) => s == state).Count();
			if (num != 1)
			{
				Log.Error(string.Concat("Graph has state ", state, " registered ", num, " times."));
			}
		}
		Transition trans;
		foreach (Transition transition in transitions)
		{
			trans = transition;
			int num2 = transitions.Where((Transition t) => t == trans).Count();
			if (num2 != 1)
			{
				Log.Error(string.Concat("Graph has transition ", trans, " registered ", num2, " times."));
			}
		}
		checkedStates = new HashSet<State>();
		CheckForUnregisteredLinkedStatesRecursive(StartingState);
		checkedStates = null;
	}

	private void CheckForUnregisteredLinkedStatesRecursive(State state)
	{
		if (!states.Contains(state))
		{
			Log.Error("Unregistered linked state: " + state);
		}
		checkedStates.Add(state);
		foreach (Transition transition in transitions)
		{
			if (transition.source == state && !checkedStates.Contains(state))
			{
				CheckForUnregisteredLinkedStatesRecursive(transition.target);
			}
		}
	}
}
