using Verse;

namespace RimWorld;

public class StoryWatcher_Wealth
{
	private const int MinCountInterval = 5000;

	private const float BuildingPriceWealthFactor = 0.6f;

	private float wealthItems;

	private float wealthBuildings;

	private int totalHealth;

	private float lastCountTick = -99999f;

	public int HealthTotal
	{
		get
		{
			RecountIfNeeded();
			return totalHealth;
		}
	}

	public float WealthTotal
	{
		get
		{
			RecountIfNeeded();
			return wealthItems + wealthBuildings;
		}
	}

	public float WealthItems
	{
		get
		{
			RecountIfNeeded();
			return wealthItems;
		}
	}

	public float WealthBuildings
	{
		get
		{
			RecountIfNeeded();
			return wealthBuildings;
		}
	}

	private void RecountIfNeeded()
	{
		if ((float)Find.TickManager.tickCount - lastCountTick > 5000f)
		{
			ForceRecount();
		}
	}

	public void ForceRecount()
	{
		wealthItems = 0f;
		wealthBuildings = 0f;
		totalHealth = 0;
		foreach (Thing item in Find.ListerThings.ThingsInGroup(ThingRequestGroup.HaulableAlways))
		{
			Zone zone = Find.ZoneManager.ZoneAt(item.Position);
			if ((zone != null && zone is Zone_Stockpile) || zone is Zone_Growing || Find.HomeRegionGrid.Get(item.Position))
			{
				wealthItems += (float)item.stackCount * item.def.basePrice;
			}
		}
		foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
		{
			foreach (Equipment item2 in freeColonist.equipment.AllEquipment)
			{
				wealthItems += (float)item2.stackCount * item2.def.basePrice;
			}
			foreach (Thing item3 in freeColonist.apparel.WornApparel)
			{
				wealthItems += (float)item3.stackCount * item3.def.basePrice;
			}
		}
		foreach (Thing item4 in Find.ListerThings.ThingsInGroup(ThingRequestGroup.BuildingArtificial))
		{
			if (item4.Faction == Faction.OfColony)
			{
				for (int i = 0; i < item4.def.costList.Count; i++)
				{
					wealthBuildings += (float)item4.def.costList[i].count * item4.def.costList[i].thingDef.basePrice * 0.6f;
				}
				totalHealth += item4.health;
			}
		}
		foreach (Pawn freeColonist2 in Find.ListerPawns.FreeColonists)
		{
			totalHealth += freeColonist2.healthTracker.Health;
		}
	}
}
