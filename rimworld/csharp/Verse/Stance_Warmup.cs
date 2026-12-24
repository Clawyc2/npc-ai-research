using System;

namespace Verse;

public class Stance_Warmup : Stance_Busy
{
	private bool targetStartedIncapped;

	public Stance_Warmup(int ticks, TargetPack focusTarg, Action finishCallback)
		: base(ticks, focusTarg, finishCallback)
	{
		if (focusTarg.HasThing && focusTarg.Thing is Pawn)
		{
			targetStartedIncapped = ((Pawn)focusTarg.Thing).Incapacitated;
		}
	}

	public override void StanceDraw()
	{
		if (Find.Selector.IsSelected(stanceTracker.pawn))
		{
			GenDraw.DrawAimPie(stanceTracker.pawn, focusTarg, (int)((float)stanceTicksLeft * pieSizeMultiplier), 0.2f);
		}
	}

	public override void StanceTick()
	{
		if (!targetStartedIncapped && focusTarg.HasThing && focusTarg.Thing is Pawn && ((Pawn)focusTarg.Thing).Incapacitated)
		{
			stanceTracker.SetStance(new Stance_Mobile());
		}
		else
		{
			base.StanceTick();
		}
	}
}
