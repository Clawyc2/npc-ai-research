using System.Collections.Generic;
using System.Linq;

namespace Verse;

public static class DebugThingPlaceDirectHelper
{
	public static List<DebugMenuOption> TryPlaceOptionsForStackCount(int stackCount, bool direct)
	{
		IEnumerable<ThingDef> enumerable = DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => (def.category == EntityCategory.Filth || def.category == EntityCategory.Item || def.category == EntityCategory.Plant || (def.category == EntityCategory.Ethereal && def.eType != EntityType.Corpse && def.eType != EntityType.Blueprint && def.eType != EntityType.Frame)) && def.stackLimit >= stackCount);
		List<DebugMenuOption> list = new List<DebugMenuOption>();
		foreach (ThingDef item in enumerable)
		{
			ThingDef localThingDef = item;
			list.Add(new DebugMenuOption(localThingDef.label, DebugMenuOptionMode.Tool, delegate
			{
				Thing thing = ThingMaker.MakeThing(localThingDef);
				thing.stackCount = stackCount;
				if (direct)
				{
					GenPlace.TryPlaceDirect(thing, Gen.MouseWorldCell());
				}
				else
				{
					GenPlace.TryPlaceThing(thing, Gen.MouseWorldCell(), ThingPlaceMode.Near);
				}
			}));
		}
		return list;
	}
}
