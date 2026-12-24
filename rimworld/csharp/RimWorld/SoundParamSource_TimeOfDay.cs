using Verse.Sound;

namespace RimWorld;

public class SoundParamSource_TimeOfDay : SoundParamSource
{
	public override string Label => "Time of day (hour)";

	public override float ValueFor(Sample samp)
	{
		return GenTime.HourFloat;
	}
}
