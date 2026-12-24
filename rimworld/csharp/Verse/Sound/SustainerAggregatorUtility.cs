namespace Verse.Sound;

public static class SustainerAggregatorUtility
{
	private static float AggregateRadius = 12f;

	public static Sustainer AggregateOrSpawnSustainerFor(SizeReporter reporter, SoundDef def, SoundInfo info)
	{
		Sustainer sustainer = null;
		foreach (Sustainer allSustainer in Find.SustainerManager.AllSustainers)
		{
			if (allSustainer.def == def && allSustainer.info.Maker.Loc.WithinHorizontalDistanceOf(info.Maker.Loc, AggregateRadius))
			{
				sustainer = allSustainer;
				break;
			}
		}
		if (sustainer == null)
		{
			sustainer = def.TrySpawnSustainer(info);
		}
		if (sustainer.externalParams.sizeAggregator == null)
		{
			sustainer.externalParams.sizeAggregator = new SoundSizeAggregator();
		}
		sustainer.externalParams.sizeAggregator.RegisterReporter(reporter);
		return sustainer;
	}
}
