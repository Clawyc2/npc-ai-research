using Verse;

namespace RimWorld.SquadAI;

public abstract class Trigger : Saveable
{
	public abstract bool ActivateOn(Brain brain, TriggerSignal signal);

	public virtual void ExposeData()
	{
	}

	public virtual void SourceStateBecameActive()
	{
	}

	public override string ToString()
	{
		return GetType().ToString();
	}
}
