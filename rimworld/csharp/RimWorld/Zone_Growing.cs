using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class Zone_Growing : Zone, PlantToGrowSettable
{
	private ThingDef plantDefToGrow = DefDatabase<ThingDef>.GetNamed("PlantPotato");

	private static readonly ITab GrowTab = new ITab_Growing();

	public Zone_Growing()
		: base("GrowingZone".Translate())
	{
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Defs.LookDef(ref plantDefToGrow, "plantDefToGrow");
	}

	public override IEnumerable<ITab> GetInspectionTabs()
	{
		yield return GrowTab;
	}

	public ThingDef GetPlantDefToGrow()
	{
		return plantDefToGrow;
	}

	public void SetPlantDefToGrow(ThingDef plantDef)
	{
		plantDefToGrow = plantDef;
	}

	public bool ShouldSowNow()
	{
		return true;
	}
}
