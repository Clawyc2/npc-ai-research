using Verse;

namespace RimWorld.SquadAI;

public class Trigger_ColonyDamageTaken : Trigger
{
	private float startColonyDamage;

	public float desiredColonyDamage = -1f;

	public Trigger_ColonyDamageTaken()
	{
	}

	public Trigger_ColonyDamageTaken(float desiredDamageAmount)
	{
		desiredColonyDamage = desiredDamageAmount;
	}

	public override void SourceStateBecameActive()
	{
		startColonyDamage = Find.StoryWatcher.watcherDamage.DamageTakenEver;
	}

	public override bool ActivateOn(Brain brain, TriggerSignal signal)
	{
		if (signal.type == TriggerSignalType.Tick)
		{
			return Find.StoryWatcher.watcherDamage.DamageTakenEver > startColonyDamage + desiredColonyDamage;
		}
		return false;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref startColonyDamage, "startColonyDamage", 0f);
		Scribe_Values.LookValue(ref desiredColonyDamage, "desiredColonyDamage", 0f);
	}
}
