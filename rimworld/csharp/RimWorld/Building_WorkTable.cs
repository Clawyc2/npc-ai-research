using Verse;

namespace RimWorld;

public class Building_WorkTable : Building
{
	public BillStack billStack = new BillStack();

	private CompPowerTrader powerComp;

	public virtual bool UsableNow
	{
		get
		{
			if (powerComp != null && !powerComp.PowerOn)
			{
				return false;
			}
			return true;
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Deep.LookDeep(ref billStack, "billStack");
	}

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		powerComp = GetComp<CompPowerTrader>();
	}
}
