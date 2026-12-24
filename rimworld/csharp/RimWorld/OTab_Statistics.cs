using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class OTab_Statistics : OverviewTab
{
	public OTab_Statistics()
	{
		title = "StatisticsTab".Translate();
		order = 400;
		Find.StoryWatcher.watcherWealth.ForceRecount();
	}

	public override void PanelOnGUI(Rect fillRect)
	{
		Rect innerRect = fillRect.GetInnerRect(10f);
		GUI.BeginGroup(innerRect);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Storyteller".Translate() + ": " + Find.Storyteller.def.label);
		float challengeScale = Find.Storyteller.challengeScale;
		stringBuilder.AppendLine("ChallengeScale".Translate() + ": " + ChallengeScaleUtility.LabelOfScale(challengeScale) + " (" + challengeScale.ToStringPercent() + ")");
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("ColonyWealthTotal".Translate() + ": " + Find.StoryWatcher.watcherWealth.WealthTotal.ToString("#######0"));
		stringBuilder.AppendLine("ColonyWealthItems".Translate() + ": " + Find.StoryWatcher.watcherWealth.WealthItems.ToString("#######0"));
		stringBuilder.AppendLine("ColonyWealthBuildings".Translate() + ": " + Find.StoryWatcher.watcherWealth.WealthBuildings.ToString("#######0"));
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("NumBigThreats".Translate() + ": " + Find.StoryWatcher.statsRecord.numBigThreats);
		stringBuilder.AppendLine("NumEnemyRaids".Translate() + ": " + Find.StoryWatcher.statsRecord.numRaidsEnemy);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("DamageTaken".Translate() + ": " + Find.StoryWatcher.watcherDamage.DamageTakenEver);
		stringBuilder.AppendLine("ColonistsKilled".Translate() + ": " + Find.StoryWatcher.statsRecord.colonistsKilled);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("ColonistsLaunched".Translate() + ": " + Find.StoryWatcher.statsRecord.colonistsLaunched);
		Text.Font = GameFont.Small;
		Text.Alignment = TextAnchor.UpperLeft;
		Rect rect = new Rect(0f, 0f, 400f, 400f);
		Widgets.Label(rect, stringBuilder.ToString());
		GUI.EndGroup();
	}
}
