namespace Verse;

public class NonlocalInjury : Saveable
{
	public InjuryDef def;

	public int damage;

	public int ticksToNextHeal;

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref def, "def");
		Scribe_Values.LookValue(ref damage, "damage", 0);
		Scribe_Values.LookValue(ref ticksToNextHeal, "ticksToNextHeal", 0);
	}
}
