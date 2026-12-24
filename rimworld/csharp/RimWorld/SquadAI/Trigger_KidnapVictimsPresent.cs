using Verse;

namespace RimWorld.SquadAI;

public class Trigger_KidnapVictimsPresent : Trigger
{
	private const int KidnapCheckInterval = 75;

	private int nextKidnapperCheckInd;

	public override bool ActivateOn(Brain brain, TriggerSignal signal)
	{
		if (signal.type == TriggerSignalType.Tick && Find.TickManager.tickCount % 75 == 0)
		{
			nextKidnapperCheckInd++;
			if (nextKidnapperCheckInd >= brain.ownedPawns.Count)
			{
				nextKidnapperCheckInd = 0;
			}
			return JobGiver_Kidnap.ClosestKidnapVictim(brain.ownedPawns[nextKidnapperCheckInd], 8f, wantHealthyVictim: true) != null;
		}
		return false;
	}
}
