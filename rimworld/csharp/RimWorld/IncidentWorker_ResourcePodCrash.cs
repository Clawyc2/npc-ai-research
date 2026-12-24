using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class IncidentWorker_ResourcePodCrash : IncidentWorker
{
	private const int MaxStacks = 8;

	public override bool TryExecute(IncidentParms parms)
	{
		ThingDef thingDef = DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.category == EntityCategory.Item && def.tradersCarry && def.equipmentType == EquipmentType.None && def.basePrice >= 1f && def.basePrice < 30f).RandomElementByWeight((ThingDef def) => 33f - def.basePrice);
		List<Thing> list = new List<Thing>();
		float num = Rand.Range(150, 900);
		do
		{
			Thing thing = ThingMaker.MakeThing(thingDef);
			int num2 = Rand.Range(20, 40);
			if (num2 > thing.def.stackLimit)
			{
				num2 = thing.def.stackLimit;
			}
			if ((float)num2 * thing.def.basePrice > num)
			{
				num2 = Mathf.FloorToInt(num / thing.def.basePrice);
			}
			if (num2 == 0)
			{
				num2 = 1;
			}
			thing.stackCount = num2;
			list.Add(thing);
			num -= (float)num2 * thingDef.basePrice;
		}
		while (list.Count < 8 && !(num <= thingDef.basePrice));
		IntVec3 intVec = RCellFinder.RandomDropSpot();
		DropPodUtility.DropThingsNear(intVec, list, 110, canInstaDropDuringInit: true, leaveSlag: true);
		Find.History.AddGameEvent("CargoPodCrash".Translate(), GameEventType.Good, sendLetter: true, intVec, string.Empty);
		return true;
	}
}
