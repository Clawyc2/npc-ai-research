using System;
using System.Collections.Generic;

namespace Verse;

public class TickList
{
	private TickerType tickType;

	private List<List<Thing>> thingLists = new List<List<Thing>>();

	private List<Thing> thingsToRegister = new List<Thing>();

	private List<Thing> thingsToDeregister = new List<Thing>();

	private int Interval => tickType switch
	{
		TickerType.Normal => 1, 
		TickerType.Rare => 250, 
		_ => -1, 
	};

	public TickList(TickerType tickType)
	{
		this.tickType = tickType;
		for (int i = 0; i < Interval; i++)
		{
			thingLists.Add(new List<Thing>());
		}
	}

	public void RegisterThing(Thing t)
	{
		thingsToRegister.Add(t);
	}

	public void DeregisterThing(Thing t)
	{
		thingsToDeregister.Add(t);
	}

	public void SingleTick()
	{
		for (int i = 0; i < thingsToRegister.Count; i++)
		{
			BucketOf(thingsToRegister[i]).Add(thingsToRegister[i]);
		}
		thingsToRegister.Clear();
		for (int j = 0; j < thingsToDeregister.Count; j++)
		{
			BucketOf(thingsToDeregister[j]).Remove(thingsToDeregister[j]);
		}
		thingsToDeregister.Clear();
		if (DebugSettings.fastEcology)
		{
			for (int k = 0; k < thingLists.Count; k++)
			{
				List<Thing> list = thingLists[k];
				for (int l = 0; l < list.Count; l++)
				{
					if (list[l].def.category == EntityCategory.Plant)
					{
						list[l].TickRare();
					}
				}
			}
		}
		List<Thing> list2 = thingLists[Find.TickManager.tickCount % Interval];
		int count = list2.Count;
		for (int m = 0; m < count; m++)
		{
			if (list2[m].Destroyed)
			{
				continue;
			}
			try
			{
				if (tickType == TickerType.Normal)
				{
					list2[m].Tick();
				}
				else
				{
					list2[m].TickRare();
				}
			}
			catch (Exception ex)
			{
				if (Prefs.DevMode)
				{
					Log.Error("Exception ticking " + list2[m].ToString() + ": " + ex.ToString());
				}
			}
		}
	}

	private List<Thing> BucketOf(Thing t)
	{
		int num = t.GetHashCode();
		if (num < 0)
		{
			num *= -1;
		}
		int index = num % Interval;
		return thingLists[index];
	}
}
