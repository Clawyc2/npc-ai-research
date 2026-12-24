using UnityEngine;
using Verse;

namespace RimWorld;

public class StunHandler
{
	public Thing baseThing;

	private int stunTicksLeft;

	private Mote moteStun;

	private int EMPAdaptationTicksDuration;

	private int ticksToEMPAdaptationWearOff;

	public bool Stunned => stunTicksLeft > 0;

	public StunHandler(Thing Base, int EMPAdaptationTicksDuration)
	{
		baseThing = Base;
		this.EMPAdaptationTicksDuration = EMPAdaptationTicksDuration;
	}

	public void StunHandlerTick()
	{
		if (ticksToEMPAdaptationWearOff > 0)
		{
			ticksToEMPAdaptationWearOff--;
		}
		if (stunTicksLeft > 0)
		{
			stunTicksLeft--;
			if (baseThing is Pawn pawn && pawn.Incapacitated)
			{
				stunTicksLeft = 0;
			}
			if (moteStun != null)
			{
				moteStun.Maintain();
			}
		}
	}

	public void Notify_DamageApplied(DamageInfo dinfo, bool affectedByEMP)
	{
		if (dinfo.Def == DamageTypeDefOf.Stun)
		{
			StunFor(dinfo.Amount * 11);
		}
		else if (dinfo.Def == DamageTypeDefOf.EMP && affectedByEMP)
		{
			if (ticksToEMPAdaptationWearOff <= 0)
			{
				ticksToEMPAdaptationWearOff = EMPAdaptationTicksDuration;
				StunFor(dinfo.Amount * 11);
			}
			else
			{
				Vector3 spawnLoc = new Vector3((float)baseThing.Position.x + 1f, baseThing.Position.y, (float)baseThing.Position.z + 1f);
				MoteMaker.ThrowText(spawnLoc, "Adapted".Translate(), Color.white);
			}
		}
	}

	protected void StunFor(int NumTicks)
	{
		stunTicksLeft = NumTicks;
		moteStun = MoteMaker.MakeStunOverlay(baseThing);
	}
}
