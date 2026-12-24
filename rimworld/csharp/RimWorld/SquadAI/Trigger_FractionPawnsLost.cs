using Verse;

namespace RimWorld.SquadAI;

public class Trigger_FractionPawnsLost : Trigger
{
	public float fraction = 0.5f;

	public Trigger_FractionPawnsLost()
	{
	}

	public Trigger_FractionPawnsLost(float fraction)
	{
		this.fraction = fraction;
	}

	public override bool ActivateOn(Brain brain, TriggerSignal signal)
	{
		if (signal.type == TriggerSignalType.PawnLost)
		{
			return (float)brain.numPawnsLostViolently >= (float)brain.numPawnsEverGained * fraction;
		}
		return false;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref fraction, "fraction", 0f);
	}
}
