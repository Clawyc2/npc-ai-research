using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class WaterSplash : Projectile
{
	protected override void Impact(Thing HitThing)
	{
		base.Impact(HitThing);
		List<Thing> list = new List<Thing>();
		foreach (Thing item in Find.ThingGrid.ThingsAt(base.Position))
		{
			if (item.def.eType == EntityType.Fire)
			{
				list.Add(item);
			}
		}
		foreach (Thing item2 in list)
		{
			item2.Destroy();
		}
	}
}
