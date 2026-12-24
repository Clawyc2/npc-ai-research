using System;

namespace Verse;

public static class ThingMaker
{
	public static Thing MakeThing(ThingDef def)
	{
		Thing thing = (Thing)Activator.CreateInstance(def.thingClass);
		thing.def = def;
		thing.PostMake();
		return thing;
	}
}
