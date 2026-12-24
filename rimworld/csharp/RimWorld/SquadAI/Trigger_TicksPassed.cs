using Verse;

namespace RimWorld.SquadAI;

public class Trigger_TicksPassed : Trigger
{
	public int tickLimit = 100;

	public Trigger_TicksPassed()
	{
	}

	public Trigger_TicksPassed(int tickLimit)
	{
		this.tickLimit = tickLimit;
	}

	public override bool ActivateOn(Brain brain, TriggerSignal signal)
	{
		if (signal.type == TriggerSignalType.Tick)
		{
			return brain.ticksInState > tickLimit;
		}
		return false;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref tickLimit, "tickLimit", 0);
	}
}
