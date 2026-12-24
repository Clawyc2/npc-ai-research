using System.Collections.Generic;
using Verse;

namespace RimWorld.SquadAI;

public class Transition : Saveable
{
	public State source;

	public State target;

	public List<Trigger> triggers = new List<Trigger>();

	public List<TransitionAction> preActions = new List<TransitionAction>();

	public Transition()
	{
	}

	public Transition(State source, State target)
	{
		this.source = source;
		this.target = target;
	}

	public void SourceStateBecameActive()
	{
		foreach (Trigger trigger in triggers)
		{
			trigger.SourceStateBecameActive();
		}
	}

	public void ExposeData()
	{
		Scribe_References.LookReference(ref source, "source");
		Scribe_References.LookReference(ref target, "target");
		Scribe_Collections.LookList(ref triggers, "triggers", LookMode.Deep);
		Scribe_Collections.LookList(ref preActions, "actions", LookMode.Deep);
	}

	public bool CheckSignal(Brain brain, TriggerSignal signal)
	{
		for (int i = 0; i < triggers.Count; i++)
		{
			if (triggers[i].ActivateOn(brain, signal))
			{
				Execute();
				return true;
			}
		}
		return false;
	}

	public void Execute()
	{
		foreach (TransitionAction preAction in preActions)
		{
			preAction.DoAction(this);
		}
		source.brain.GotoState(target);
	}
}
