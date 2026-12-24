using Verse;

namespace RimWorld;

public class Building_PowerPlant : Building
{
	protected CompPowerTrader powerComp;

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		powerComp = GetComp<CompPowerTrader>();
		powerComp.PowerOn = true;
	}
}
