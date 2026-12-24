using Verse.Sound;

namespace Verse;

public class Pawn_CallTracker
{
	public Pawn pawn;

	private int ticksToNextCall = -1;

	private static readonly IntRange PsychoticCallDelayRange = new IntRange(0, 120);

	public Pawn_CallTracker(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public void CallTrackerTick()
	{
		if (ticksToNextCall < 0)
		{
			ResetTicksToNextCall();
		}
		ticksToNextCall--;
		if (ticksToNextCall <= 0)
		{
			TryDoCall();
			ResetTicksToNextCall();
		}
	}

	private void ResetTicksToNextCall()
	{
		ticksToNextCall = pawn.def.race.soundCallIntervalRange.RandomInRange;
		if (pawn.MindState.IsAggressive)
		{
			ticksToNextCall /= 2;
		}
	}

	public void Notify_BecamePsychotic()
	{
		ticksToNextCall = PsychoticCallDelayRange.RandomInRange;
	}

	private void TryDoCall()
	{
		if (Find.CameraMap.CurrentViewRect.ExpandedBy(10).Contains(pawn.Position))
		{
			SoundDef soundDef = ((!pawn.MindState.IsAggressive) ? pawn.def.race.soundCall : pawn.def.race.soundAngry);
			soundDef.PlayOneShot(pawn.Position);
		}
	}
}
