using System.Collections.Generic;

namespace Verse.Sound;

public class SoundSizeAggregator
{
	private List<SizeReporter> reporters = new List<SizeReporter>();

	private float testSize;

	public float AggregateSize
	{
		get
		{
			if (reporters.Count == 0)
			{
				return testSize;
			}
			float num = 0f;
			foreach (SizeReporter reporter in reporters)
			{
				num += reporter.CurrentSize();
			}
			return num;
		}
	}

	public SoundSizeAggregator()
	{
		testSize = Rand.Value * 3f;
		testSize *= testSize;
	}

	public void RegisterReporter(SizeReporter newRep)
	{
		reporters.Add(newRep);
	}

	public void RemoveReporter(SizeReporter oldRep)
	{
		reporters.Remove(oldRep);
	}
}
