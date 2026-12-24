using System;
using System.Collections.Generic;
using System.Linq;

namespace Verse;

public class RangeSet_ByMax<T>
{
	private struct RangeSetEntry
	{
		public T item;

		public float maxValue;
	}

	private List<RangeSetEntry> list = new List<RangeSetEntry>();

	public void Add(T item, float maxValue)
	{
		RangeSetEntry item2 = default(RangeSetEntry);
		item2.item = item;
		item2.maxValue = maxValue;
		list.Add(item2);
		list = list.OrderBy((RangeSetEntry e) => e.maxValue).ToList();
	}

	public T GetCorrespondent(float value)
	{
		for (int i = 0; i < list.Count; i++)
		{
			if (value < list[i].maxValue)
			{
				return list[i].item;
			}
		}
		throw new InvalidOperationException("No item defined for value " + value);
	}
}
