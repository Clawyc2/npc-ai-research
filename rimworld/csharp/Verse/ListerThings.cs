using System;
using System.Collections.Generic;

namespace Verse;

public class ListerThings
{
	private Dictionary<ThingDef, List<Thing>> listsByDef = new Dictionary<ThingDef, List<Thing>>(ThingDefComparer.Instance);

	private Dictionary<ThingRequestGroup, List<Thing>> listsByGroup = new Dictionary<ThingRequestGroup, List<Thing>>(ThingRequestGroupComparer.Instance);

	public IEnumerable<Thing> AllThings
	{
		get
		{
			if (!listsByGroup.TryGetValue(ThingRequestGroup.Everything, out var setOfAll))
			{
				yield break;
			}
			foreach (Thing item in setOfAll)
			{
				yield return item;
			}
		}
	}

	public IEnumerable<Thing> ThingsInGroup(ThingRequestGroup group)
	{
		return ThingsMatching(ThingRequest.ForGroup(group));
	}

	public IEnumerable<Thing> ThingsOfDef(ThingDef def)
	{
		return ThingsMatching(ThingRequest.ForDef(def));
	}

	public IEnumerable<Thing> ThingsMatching(ThingRequest req)
	{
		if (req.singleDef != null)
		{
			if (!listsByDef.TryGetValue(req.singleDef, out var ofDef))
			{
				yield break;
			}
			{
				foreach (Thing item in ofDef)
				{
					yield return item;
				}
				yield break;
			}
		}
		if (req.group == ThingRequestGroup.Undefined || !listsByGroup.TryGetValue(req.group, out var groupSet))
		{
			yield break;
		}
		foreach (Thing item2 in groupSet)
		{
			yield return item2;
		}
	}

	public List<Thing> ThingsListMatching(ThingRequest req)
	{
		if (req.singleDef != null)
		{
			if (listsByDef.TryGetValue(req.singleDef, out var value))
			{
				return value;
			}
			return null;
		}
		if (req.group != 0)
		{
			if (listsByGroup.TryGetValue(req.group, out var value2))
			{
				return value2;
			}
			return null;
		}
		throw new InvalidOperationException("Invalid ThingRequest");
	}

	public bool Contains(Thing t)
	{
		if (!listsByGroup.TryGetValue(ThingRequestGroup.Everything, out var value))
		{
			return false;
		}
		return value.Contains(t);
	}

	public void Add(Thing t)
	{
		if (!ShouldEverList(t.def))
		{
			return;
		}
		if (!listsByDef.TryGetValue(t.def, out var value))
		{
			value = new List<Thing>();
			listsByDef[t.def] = value;
		}
		value.Add(t);
		for (int i = 0; i < ThingListGroupHelper.AllGroups.Length; i++)
		{
			ThingRequestGroup thingRequestGroup = ThingListGroupHelper.AllGroups[i];
			if (thingRequestGroup.Includes(t.def))
			{
				if (!listsByGroup.TryGetValue(thingRequestGroup, out var value2))
				{
					value2 = new List<Thing>();
					listsByGroup.Add(thingRequestGroup, value2);
				}
				value2.Add(t);
			}
		}
	}

	public void Remove(Thing t)
	{
		if (!ShouldEverList(t.def))
		{
			return;
		}
		listsByDef[t.def].Remove(t);
		for (int i = 0; i < ThingListGroupHelper.AllGroups.Length; i++)
		{
			if (ThingListGroupHelper.AllGroups[i].Includes(t.def))
			{
				listsByGroup[ThingListGroupHelper.AllGroups[i]].Remove(t);
			}
		}
	}

	public static bool ShouldEverList(ThingDef def)
	{
		if ((def.category == EntityCategory.Mote && !def.drawGUIOverlay) || def.category == EntityCategory.Projectile)
		{
			return false;
		}
		return true;
	}
}
