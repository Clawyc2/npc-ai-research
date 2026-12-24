using Verse;

namespace RimWorld.SquadAI;

public class Trigger_ThingDamageTaken : Trigger
{
	private float damageFraction = 0.5f;

	private Thing thing;

	public Trigger_ThingDamageTaken()
	{
	}

	public Trigger_ThingDamageTaken(Thing thing, float damageFraction)
	{
		this.thing = thing;
		this.damageFraction = damageFraction;
	}

	public override bool ActivateOn(Brain brain, TriggerSignal signal)
	{
		if (signal.type == TriggerSignalType.Tick)
		{
			return thing.Destroyed || (float)thing.health < (1f - damageFraction) * (float)thing.def.maxHealth;
		}
		return false;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref damageFraction, "damageFraction", 0f);
		if (thing != null && thing.Destroyed)
		{
			thing = null;
		}
		Scribe_References.LookReference(ref thing, "thing");
	}
}
