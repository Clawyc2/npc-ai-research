using Verse.Sound;

namespace Verse;

public class SubEffecter_Sustainer : SubEffecter
{
	private int age;

	private Sustainer sustainer;

	public SubEffecter_Sustainer(SubEffecterDef def)
		: base(def)
	{
	}

	public override void SubEffectTick(Thing A, Thing B)
	{
		age++;
		if (age > def.ticksBeforeSustainerStart)
		{
			if (sustainer == null)
			{
				SoundInfo info = SoundInfo.InWorld(A, MaintenanceType.PerTick);
				sustainer = def.soundDef.TrySpawnSustainer(info);
			}
			else
			{
				sustainer.Maintain();
			}
		}
	}
}
