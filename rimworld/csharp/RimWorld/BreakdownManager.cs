using Verse;

namespace RimWorld;

public class BreakdownManager
{
	private const float CheckInterval = 97f;

	private const float BreakdownChanceOverall = 0.02f;

	private const float RainFireRandomChancePerBuilding = 0.2f;

	public void BreakdownManagerTick()
	{
		if ((float)Find.TickManager.tickCount % 97f == 0f)
		{
			if (Rand.Value < 0.02f)
			{
				RollForRainFire();
			}
			RollForBloodWash();
		}
	}

	private void RollForBloodWash()
	{
		if (!(Find.WeatherManager.RainRate > 0.5f))
		{
			return;
		}
		int num = Find.Map.Size.x * Find.Map.Size.z / 500;
		for (int i = 0; i < num; i++)
		{
			IntVec3 intVec = GenCellFinder.RandomCell();
			if (Find.RoofGrid.Roofed(intVec) || !intVec.Walkable())
			{
				continue;
			}
			Filth filth = null;
			foreach (Thing item in intVec)
			{
				if (item.def == ThingDefOf.FilthBlood)
				{
					filth = (Filth)item;
					break;
				}
			}
			filth?.ThinFilth();
		}
	}

	private void RollForRainFire()
	{
		float num = 0.2f * (float)Find.ListerBuildings.allBuildingsColonistElecFire.Count * Find.WeatherManager.RainRate;
		if (Rand.Value > num)
		{
			return;
		}
		Building building = Find.ListerBuildings.allBuildingsColonistElecFire.RandomElement();
		if (!Find.RoofGrid.Roofed(building.Position))
		{
			ThingWithComponents thingWithComponents = building;
			if ((thingWithComponents.GetComp<CompPowerTrader>() != null && thingWithComponents.GetComp<CompPowerTrader>().PowerOn) || (thingWithComponents.GetComp<CompPowerBattery>() != null && thingWithComponents.GetComp<CompPowerBattery>().StoredEnergy > 100f))
			{
				GenExplosion.DoExplosion(GenAdj.CellsOccupiedBy(building).RandomElement(), 1.9f, DamageTypeDefOf.Flame, null);
				Find.History.AddGameEvent("ShortCircuitRain".Translate(building.Label.ToLower()), GameEventType.BadUrgent, sendLetter: true, building.Position, string.Empty);
			}
		}
	}
}
