using System;
using Verse.Sound;

namespace Verse.AI;

public static class ToilEffects
{
	public static Toil WithEffect(this Toil toil, string effectDefName, TargetIndex ind)
	{
		return toil.WithEffect(DefDatabase<EffecterDef>.GetNamed(effectDefName), ind);
	}

	public static Toil WithEffect(this Toil toil, EffecterDef effectDef, TargetIndex ind)
	{
		return toil.WithEffect(() => effectDef, ind);
	}

	public static Toil WithEffect(this Toil toil, Func<EffecterDef> effecterDefGetter, TargetIndex effectTargetInd)
	{
		Effecter effecter = null;
		toil.AddPreTickAction(delegate
		{
			if (effecter == null)
			{
				EffecterDef effecterDef = effecterDefGetter();
				if (effecterDef != null)
				{
					effecter = effecterDef.Spawn();
				}
			}
			else
			{
				effecter.EffectTick(toil.actor, toil.actor.CurJob.GetTarget(effectTargetInd).Thing);
			}
		});
		toil.AddFinishAction(delegate
		{
			if (effecter != null)
			{
				effecter.Cleanup();
			}
		});
		return toil;
	}

	public static Toil WithSustainer(this Toil toil, Func<SoundDef> soundDefGetter)
	{
		Sustainer sustainer = null;
		toil.AddPreTickAction(delegate
		{
			if (sustainer == null)
			{
				SoundDef soundDef = soundDefGetter();
				if (soundDef != null)
				{
					SoundInfo info = SoundInfo.InWorld(toil.actor, MaintenanceType.PerTick);
					sustainer = soundDef.TrySpawnSustainer(info);
				}
			}
			else
			{
				sustainer.Maintain();
			}
		});
		return toil;
	}
}
