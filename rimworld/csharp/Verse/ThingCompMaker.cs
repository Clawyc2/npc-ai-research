using System;

namespace Verse;

public static class ThingCompMaker
{
	public static ThingComp MakeThingComp(CompProperties def)
	{
		ThingComp thingComp = (ThingComp)Activator.CreateInstance(def.compClass);
		thingComp.def = def;
		return thingComp;
	}
}
