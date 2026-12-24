using Verse;

namespace RimWorld.SquadAI;

public abstract class TransitionAction : Saveable
{
	public abstract void DoAction(Transition trans);

	public virtual void ExposeData()
	{
	}
}
