using Verse;

namespace RimWorld.SquadAI;

public class Trigger_Memo : Trigger
{
	private string memo;

	public Trigger_Memo()
	{
	}

	public Trigger_Memo(string memo)
	{
		this.memo = memo;
	}

	public override bool ActivateOn(Brain brain, TriggerSignal signal)
	{
		if (signal.type == TriggerSignalType.Memo)
		{
			return signal.memo == memo;
		}
		return false;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref memo, "memo");
	}
}
