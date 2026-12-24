namespace Verse;

public class SubEffecter
{
	public SubEffecterDef def;

	public SubEffecter(SubEffecterDef subDef)
	{
		def = subDef;
	}

	public virtual void SubEffectTick(Thing A, Thing B)
	{
	}

	public virtual void SubTrigger(Thing A, Thing B)
	{
	}

	public virtual void SubCleanup()
	{
	}
}
