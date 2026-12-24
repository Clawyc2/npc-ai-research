namespace RimWorld.SquadAI;

public class Trigger_BecameColonyAlly : Trigger
{
	public override bool ActivateOn(Brain brain, TriggerSignal signal)
	{
		if (signal.type == TriggerSignalType.Tick)
		{
			return !brain.faction.IsHostileToward(Faction.OfColony);
		}
		return false;
	}
}
