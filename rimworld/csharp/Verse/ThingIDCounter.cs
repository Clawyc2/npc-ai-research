namespace Verse;

public static class ThingIDCounter
{
	public static int maxThingIDIndex;

	public static void Clear()
	{
		maxThingIDIndex = 0;
	}

	public static void GiveIDTo(Thing t)
	{
		if (t.def.HasThingIDNumber)
		{
			if (t.thingIDNumber != -1)
			{
				Log.Error(string.Concat("Giving ID to ", t, " which already has id ", t.thingIDNumber));
			}
			maxThingIDIndex++;
			t.thingIDNumber = maxThingIDIndex;
		}
	}
}
