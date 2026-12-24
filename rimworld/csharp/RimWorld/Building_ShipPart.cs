using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Building_ShipPart : Building
{
	public override IEnumerable<Command> GetCommands()
	{
		foreach (Command command in base.GetCommands())
		{
			yield return command;
		}
		yield return new Command_Action
		{
			action = ShowReport,
			defaultLabel = "CommandShipLaunchReport".Translate(),
			defaultDesc = "CommandShipLaunchReportDesc".Translate(),
			groupKey = 521927,
			hotKey = KeyCode.O,
			icon = ContentFinder<Texture2D>.Get("UI/Commands/LaunchReport")
		};
	}

	public void ShowReport()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!LaunchFailReasons().Any())
		{
			stringBuilder.AppendLine("ShipReportCanLaunch".Translate());
		}
		else
		{
			stringBuilder.AppendLine("ShipReportCannotLaunch".Translate());
			foreach (string item in LaunchFailReasons())
			{
				stringBuilder.AppendLine();
				stringBuilder.AppendLine(item);
			}
		}
		Dialog_Message newLayer = new Dialog_Message(stringBuilder.ToString());
		Find.LayerStack.Add(newLayer);
	}

	public IEnumerable<string> LaunchFailReasons()
	{
		List<Building> shipParts = ShipUtility.ShipBuildingsAttachedTo(this).ToList();
		foreach (ThingDef partDef in new List<ThingDef>
		{
			ThingDefOf.Ship_CryptosleepPod,
			ThingDefOf.Ship_ComputerCore,
			ThingDefOf.Ship_Reactor,
			ThingDefOf.Ship_Engine
		})
		{
			if (!shipParts.Any((Building pa) => pa.def == partDef))
			{
				yield return "ShipReportMissingPart".Translate() + ": " + partDef.label;
			}
		}
		bool fullPodFound = false;
		foreach (Building part in shipParts)
		{
			if (part.def == ThingDefOf.Ship_CryptosleepPod && part is Building_ShipCryptosleepPod pod && !pod.container.Empty)
			{
				fullPodFound = true;
				break;
			}
		}
		if (!fullPodFound)
		{
			yield return "ShipReportNoFullPods".Translate();
		}
	}
}
