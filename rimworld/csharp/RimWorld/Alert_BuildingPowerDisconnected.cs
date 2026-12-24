using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verse;

namespace RimWorld;

public class Alert_BuildingPowerDisconnected : Alert
{
	private IEnumerable<Building> BuildingsPowerDisconnected
	{
		get
		{
			foreach (Building b in Find.ListerBuildings.allBuildingsColonist)
			{
				if ((!b.TransmitsPower && !b.def.ConnectToPower) || b.def.eType == EntityType.Building_PowerConduit || b.def.eType == EntityType.Wall || (b.def.building != null && b.def.building.ignoreNeedsPower) || (b.PowerComp != null && b.PowerComp is CompPowerTrader tr && tr.powerOutput > 0f))
				{
					continue;
				}
				CompPower bpc = b.PowerComp;
				if (bpc.PowerNet == null || !bpc.PowerNet.hasPowerSource)
				{
					Frame frame = b as Frame;
					if (frame == null)
					{
						yield return b;
					}
				}
			}
		}
	}

	public override string FullLabel
	{
		get
		{
			if (BuildingsPowerDisconnected.Count() == 1)
			{
				return "BuildingNeedsPower".Translate();
			}
			return "BuildingsNeedPower".Translate();
		}
	}

	public override string FullExplanation
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (Building item in BuildingsPowerDisconnected)
			{
				if (num < 5)
				{
					stringBuilder.Append("    " + item.Label);
					num++;
					stringBuilder.AppendLine();
					continue;
				}
				stringBuilder.AppendLine("    (" + "AndMore".Translate() + ")");
				break;
			}
			return string.Format("BuildingsNeedPowerDesc".Translate(), stringBuilder.ToString());
		}
	}

	public override AlertReport Report => AlertReport.CulpritIs(BuildingsPowerDisconnected.FirstOrDefault());

	public Alert_BuildingPowerDisconnected()
	{
		priority = AlertPriority.Medium;
	}
}
