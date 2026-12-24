using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class DropPodInfo : Saveable
{
	public const int DefaultOpenDelay = 110;

	public List<Thing> containedThings = new List<Thing>();

	public int openDelay = 110;

	public bool leaveSlag;

	public Thing SingleContainedThing
	{
		get
		{
			if (containedThings.Count == 0)
			{
				return null;
			}
			if (containedThings.Count > 1)
			{
				Log.Error("ContainedThing used on a DropPodInfo holding > 1 thing.");
			}
			return containedThings[0];
		}
		set
		{
			containedThings.Clear();
			containedThings.Add(value);
		}
	}

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref containedThings, "containedThings", LookMode.Deep);
		Scribe_Values.LookValue(ref openDelay, "openDelay", 110);
		Scribe_Values.LookValue(ref leaveSlag, "leaveSlag", defaultValue: false);
	}
}
