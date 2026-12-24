namespace Verse;

public class SubEffecter_SprayerContinuous : SubEffecter_Sprayer
{
	private int ticksUntilMote;

	public SubEffecter_SprayerContinuous(SubEffecterDef def)
		: base(def)
	{
	}

	public override void SubEffectTick(Thing A, Thing B)
	{
		ticksUntilMote--;
		if (ticksUntilMote <= 0)
		{
			MakeMote(A, B);
			ticksUntilMote = def.ticksBetweenMotes;
		}
	}
}
