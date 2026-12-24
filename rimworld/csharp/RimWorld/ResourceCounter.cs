using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class ResourceCounter
{
	protected Dictionary<ThingDef, int> countedAmounts = new Dictionary<ThingDef, int>();

	public int Silver => CountedAmount(ThingDefOf.Silver);

	public int Metal => CountedAmount(ThingDefOf.Metal);

	public float TotalNutrition
	{
		get
		{
			float num = 0f;
			foreach (KeyValuePair<ThingDef, int> countedAmount in countedAmounts)
			{
				if (countedAmount.Key.IsFood)
				{
					num += countedAmount.Key.food.nutrition * (float)countedAmount.Value;
				}
			}
			return num;
		}
	}

	public Dictionary<ThingDef, int> AllCountedAmounts => countedAmounts;

	public ResourceCounter()
	{
		ResetResourceCounts();
	}

	public void ResetResourceCounts()
	{
		countedAmounts.Clear();
		foreach (ThingDef item in from def in DefDatabase<ThingDef>.AllDefs
			where def.CountAsResource
			orderby def.resourceReadoutPriority descending
			select def)
		{
			countedAmounts.Add(item, 0);
		}
	}

	public int CountedAmount(ThingDef rDef)
	{
		if (rDef.resourceReadoutPriority == ResourceCountPriority.Uncounted)
		{
			return 0;
		}
		if (countedAmounts.TryGetValue(rDef, out var value))
		{
			return value;
		}
		Log.Error(string.Concat("Looked for nonexistent key ", rDef, " in counted resources."));
		countedAmounts.Add(rDef, 0);
		return 0;
	}

	public void ResourceCounterTick()
	{
		if (Find.TickManager.tickCount % 204 == 0)
		{
			UpdateResourceCounts();
		}
	}

	public void UpdateResourceCounts()
	{
		ResetResourceCounts();
		foreach (SlotGroup allGroup in Find.SlotGroupManager.AllGroups)
		{
			foreach (Thing heldThing in allGroup.HeldThings)
			{
				if (heldThing.def.CountAsResource)
				{
					Dictionary<ThingDef, int> dictionary;
					Dictionary<ThingDef, int> dictionary2 = (dictionary = countedAmounts);
					ThingDef def;
					ThingDef key = (def = heldThing.def);
					int num = dictionary[def];
					dictionary2[key] = num + heldThing.stackCount;
				}
			}
		}
	}
}
