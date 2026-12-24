using System;
using Verse;
using Verse.Sound;

namespace RimWorld;

public class CompExplosive : ThingComp
{
	public bool wickStarted;

	protected int wickTicksLeft;

	protected Sustainer wickSoundSustainer;

	private static readonly SoundDef WickStartSound = SoundDef.Named("MetalHitImportant");

	private static readonly SoundDef WickLoopSound = SoundDef.Named("HissSmall");

	private bool detonated;

	protected int StartWickThreshold => (int)Math.Round(def.startWickHealthPercent * (float)parent.def.maxHealth);

	public override void CompExposeData()
	{
		base.CompExposeData();
		Scribe_Values.LookValue(ref wickStarted, "wickStarted", defaultValue: false);
		Scribe_Values.LookValue(ref wickTicksLeft, "wickTicksLeft", 0);
	}

	public override void CompTick()
	{
		if (wickStarted)
		{
			if (wickSoundSustainer == null)
			{
				StartWickSustainer();
			}
			else
			{
				wickSoundSustainer.Maintain();
			}
			wickTicksLeft--;
			if (wickTicksLeft <= 0)
			{
				Detonate();
			}
		}
	}

	private void StartWickSustainer()
	{
		WickStartSound.PlayOneShot(parent.Position);
		SoundInfo info = SoundInfo.InWorld(parent, MaintenanceType.PerTick);
		wickSoundSustainer = WickLoopSound.TrySpawnSustainer(info);
	}

	public override void CompDraw()
	{
		if (wickStarted)
		{
			OverlayDrawer.DrawOverlay(parent, OverlayTypes.BurningWick);
		}
	}

	public override void CompApplyDamage(DamageInfo dinfo)
	{
		if (parent.health <= 0)
		{
			Detonate();
		}
		else if (wickStarted && dinfo.Def == DamageTypeDefOf.Stun)
		{
			StopWick();
		}
		else if (!wickStarted && parent.health <= StartWickThreshold)
		{
			StartWick();
		}
	}

	public override void CompDestroy(DestroyMode mode)
	{
		if (mode == DestroyMode.Kill)
		{
			Detonate();
		}
	}

	public void StartWick()
	{
		if (wickStarted)
		{
			Log.Warning("Started wick twice on " + parent);
			return;
		}
		wickStarted = true;
		wickTicksLeft = def.wickTicks.RandomInRange;
		StartWickSustainer();
	}

	public void StopWick()
	{
		wickStarted = false;
	}

	protected void Detonate()
	{
		if (!detonated)
		{
			detonated = true;
			if (!parent.Destroyed)
			{
				parent.Destroy(DestroyMode.Kill);
			}
			GenExplosion.DoExplosion(parent.Position, def.explosiveRadius, def.explosiveDamageType, parent);
		}
	}
}
