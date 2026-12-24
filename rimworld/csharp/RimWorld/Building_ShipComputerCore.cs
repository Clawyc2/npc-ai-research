using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

internal class Building_ShipComputerCore : Building_ShipPart
{
	private bool CanLaunchNow => !LaunchFailReasons().Any();

	public override IEnumerable<Command> GetCommands()
	{
		foreach (Command command in base.GetCommands())
		{
			yield return command;
		}
		Command_Action launch = new Command_Action
		{
			action = TryLaunch,
			defaultLabel = "CommandShipLaunch".Translate(),
			defaultDesc = "CommandShipLaunchDesc".Translate()
		};
		if (!CanLaunchNow)
		{
			launch.Disable(LaunchFailReasons().First());
		}
		launch.groupKey = 591827;
		launch.hotKey = KeyCode.L;
		launch.icon = ContentFinder<Texture2D>.Get("UI/Commands/LaunchShip");
		yield return launch;
	}

	private void TryLaunch()
	{
		if (!CanLaunchNow)
		{
			return;
		}
		SoundDef.Named("ShipTakeoff").PlayOneShotOnCamera();
		List<Building> list = ShipUtility.ShipBuildingsAttachedTo(this).ToList();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Building item in list)
		{
			if (item is Building_ShipCryptosleepPod building_ShipCryptosleepPod && !building_ShipCryptosleepPod.container.Empty)
			{
				stringBuilder.AppendLine("   " + building_ShipCryptosleepPod.container.Contents.First().Label);
				Find.StoryWatcher.statsRecord.colonistsLaunched++;
			}
			item.Destroy();
		}
		StringBuilder stringBuilder2 = new StringBuilder();
		foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
		{
			if (freeColonist.SpawnedInWorld)
			{
				stringBuilder2.AppendLine("   " + freeColonist.Label);
			}
		}
		if (stringBuilder2.Length == 0)
		{
			stringBuilder2.AppendLine("Nobody".Translate().ToLower());
		}
		GenGameEnd.EndGameWithMessage("GameOverShipLaunched".Translate(stringBuilder.ToString(), stringBuilder2.ToString()));
	}
}
