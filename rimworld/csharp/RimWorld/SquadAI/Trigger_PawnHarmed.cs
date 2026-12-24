namespace RimWorld.SquadAI;

public class Trigger_PawnHarmed : Trigger
{
	public override bool ActivateOn(Brain brain, TriggerSignal signal)
	{
		if (signal.type == TriggerSignalType.PawnDamaged)
		{
			return signal.dinfo.Def.externalViolence;
		}
		if (signal.type == TriggerSignalType.PawnLost)
		{
			return signal.condition == PawnLostCondition.TakenPrisoner || signal.condition == PawnLostCondition.IncappedOrKilled;
		}
		return false;
	}
}
