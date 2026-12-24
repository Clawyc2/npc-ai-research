using System;
using System.Collections.Generic;
using Verse;

namespace RimWorld;

public static class GenResourceTransfer
{
	public static void SendResources(ThingDef resDef, int debt, TradeShip trader)
	{
		while (debt > 0)
		{
			Thing thing = null;
			foreach (Building_OrbitalTradeBeacon item in Find.ListerBuildings.AllBuildingsColonistOfClass<Building_OrbitalTradeBeacon>())
			{
				foreach (IntVec3 tradeableCell in item.TradeableCells)
				{
					foreach (Thing item2 in Find.ThingGrid.ThingsAt(tradeableCell))
					{
						if (item2.def == resDef)
						{
							thing = item2;
							goto end_IL_00ae;
						}
					}
				}
				continue;
				end_IL_00ae:
				break;
			}
			if (thing == null)
			{
				Log.Error(string.Concat("Could not find any ", resDef, " to transfer to trader."));
				break;
			}
			int num = Math.Min(debt, thing.stackCount);
			thing.SplitOff(num);
			if (trader != null)
			{
				Dictionary<ThingDef, int> commodities;
				Dictionary<ThingDef, int> dictionary = (commodities = trader.commodities);
				ThingDef key;
				ThingDef key2 = (key = resDef);
				int num2 = commodities[key];
				dictionary[key2] = num2 + num;
			}
			debt -= num;
		}
	}
}
