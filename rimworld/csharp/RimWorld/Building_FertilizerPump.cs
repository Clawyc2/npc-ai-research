using Verse;

namespace RimWorld;

public class Building_FertilizerPump : Building
{
	private int ticksSinceExpand;

	private int timesExpanded;

	private CompPowerTrader powerComp;

	private TerrainDef soilDef;

	private int TicksPerCell = 5000;

	private int MaxCellsToAffect = 25;

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		powerComp = GetComp<CompPowerTrader>();
		soilDef = DefDatabase<TerrainDef>.GetNamed("Soil");
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref ticksSinceExpand, "ticksSinceExpand", 0);
		Scribe_Values.LookValue(ref timesExpanded, "timesExpanded", 0);
	}

	public override void TickRare()
	{
		if (powerComp.PowerOn)
		{
			ticksSinceExpand += 250;
			if (ticksSinceExpand >= TicksPerCell)
			{
				ExpandFertilizerField();
				ticksSinceExpand = 0;
			}
		}
	}

	private void ExpandFertilizerField()
	{
		timesExpanded++;
		if (timesExpanded > MaxCellsToAffect)
		{
			return;
		}
		for (int i = 0; i < timesExpanded; i++)
		{
			IntVec3 intVec = base.Position + GenRadial.RadialPattern[i];
			if (intVec.InBounds())
			{
				TerrainDef terrain = intVec.GetTerrain();
				if (terrain.fertility < soilDef.fertility && terrain.changeable)
				{
					Find.TerrainGrid.SetTerrain(intVec, soilDef);
				}
			}
		}
	}
}
