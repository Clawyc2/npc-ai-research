using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class OTab_Work : OverviewTab
{
	private const float TopAreaHeight = 40f;

	private const float LabelRowHeight = 50f;

	private const float PawnRowHeight = 30f;

	private const float NameColumnWidth = 175f;

	private const float NameLeftMargin = 15f;

	private const float StrikethroughY = 15f;

	private Vector2 scrollPosition = Vector2.zero;

	private float workColumnSpacing = -1f;

	public OTab_Work()
	{
		title = "WorkTab".Translate();
		order = 1000;
	}

	public override void PanelOnGUI(Rect fillRect)
	{
		Rect innerRect = fillRect.GetInnerRect(10f);
		GUI.BeginGroup(innerRect);
		Rect position = new Rect(0f, 0f, innerRect.width, 40f);
		GUI.BeginGroup(position);
		Text.Font = GameFont.Small;
		GUI.color = Color.white;
		Text.Alignment = TextAnchor.UpperLeft;
		Rect rect = new Rect(5f, 5f, 140f, 30f);
		Widgets.LabelCheckbox(rect, "ManualPriorities".Translate(), ref Find.Map.playSettings.useWorkPriorities);
		float num = position.width / 3f;
		float num2 = position.width * 2f / 3f;
		Rect rect2 = new Rect(num - 50f, 5f, 160f, 30f);
		Rect rect3 = new Rect(num2 - 50f, 5f, 160f, 30f);
		GUI.color = new Color(1f, 1f, 1f, 0.5f);
		Text.Alignment = TextAnchor.UpperCenter;
		Widgets.Label(rect2, "<-- " + "HigherPriority".Translate());
		Widgets.Label(rect3, "LowerPriority".Translate() + " -->");
		Text.Alignment = TextAnchor.UpperLeft;
		GUI.EndGroup();
		Rect position2 = new Rect(0f, 40f, innerRect.width, innerRect.height - 40f);
		GUI.BeginGroup(position2);
		Text.Font = GameFont.Small;
		GUI.color = Color.white;
		float height = (float)Find.ListerPawns.FreeColonistsCount * 30f;
		Rect outRect = new Rect(0f, 50f, position2.width, position2.height - 50f);
		Rect rect4 = new Rect(0f, 0f, position2.width - 16f, height);
		workColumnSpacing = (rect4.width - 175f) / (float)DefDatabase<WorkTypeDef>.AllDefs.Count();
		float num3 = 175f;
		int num4 = 0;
		foreach (WorkTypeDef item in WorkTypeDefsUtility.WorkTypeDefsInPriorityOrder)
		{
			float num5 = num3 + 15f;
			Rect rect5 = new Rect(num5 - 100f, 0f, 200f, 30f);
			if (num4 % 2 == 1)
			{
				rect5.y += 20f;
			}
			Text.Alignment = TextAnchor.MiddleCenter;
			Widgets.Label(rect5, item.gerundLabel);
			GUI.color = new Color(1f, 1f, 1f, 0.3f);
			GenUI.DrawLineVertical(new Vector2(num5, rect5.yMax - 7f), 50f - rect5.yMax + 7f);
			GenUI.DrawLineVertical(new Vector2(num5 + 1f, rect5.yMax - 7f), 50f - rect5.yMax + 7f);
			GUI.color = Color.white;
			num3 += workColumnSpacing;
			num4++;
		}
		scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, rect4);
		float num6 = 0f;
		foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
		{
			GUI.color = new Color(1f, 1f, 1f, 0.2f);
			GenUI.DrawLineHorizontal(new Vector2(0f, num6), rect4.width);
			GUI.color = Color.white;
			DrawPawnRow(freeColonist, num6, rect4);
			num6 += 30f;
		}
		Widgets.EndScrollView();
		GUI.EndGroup();
		GUI.EndGroup();
	}

	private void DrawPawnRow(Pawn p, float rowY, Rect fillRect)
	{
		Rect position = new Rect(0f, rowY, fillRect.width, 30f);
		if (position.Contains(Event.current.mousePosition))
		{
			GUI.DrawTexture(position, GenUI.HighlightTex);
		}
		Rect rect = new Rect(0f, rowY, 175f, 30f);
		Rect innerRect = rect.GetInnerRect(3f);
		if (p.healthTracker.Health < p.healthTracker.MaxHealth - 1)
		{
			Rect screenRect = new Rect(rect);
			screenRect.xMin -= 4f;
			screenRect.yMin += 4f;
			screenRect.yMax -= 6f;
			Widgets.FillableBar(screenRect, (float)p.healthTracker.Health / (float)p.healthTracker.MaxHealth, PawnUIOverlay.HealthTex, doBlackBorder: false, BaseContent.ClearTex);
		}
		if (rect.Contains(Event.current.mousePosition))
		{
			GUI.DrawTexture(innerRect, GenUI.HighlightTex);
		}
		Text.Font = GameFont.Small;
		Text.Alignment = TextAnchor.MiddleLeft;
		Rect rect2 = new Rect(rect);
		rect2.xMin += 15f;
		Widgets.Label(rect2, p.Label);
		if (Widgets.InvisibleButton(rect))
		{
			Find.LayerStack.FirstLayerOfType<Dialog_Overview>().Close();
			Find.CameraMap.JumpTo(p.Position);
			return;
		}
		TipSignal tooltip = p.GetTooltip();
		tooltip.text = "ClickToJumpTo".Translate() + "\n\n" + tooltip.text;
		TooltipHandler.TipRegion(rect, tooltip);
		float num = 175f;
		Text.Font = GameFont.Medium;
		foreach (WorkTypeDef item in WorkTypeDefsUtility.WorkTypeDefsInPriorityOrder)
		{
			Vector2 topLeft = new Vector2(num, rowY + 2.5f);
			WidgetsWork.DrawWorkBoxFor(topLeft, p, item);
			Rect rect3 = new Rect(topLeft.x, topLeft.y, 25f, 25f);
			TooltipHandler.TipRegion(rect3, WidgetsWork.TipForPawnWorker(p, item));
			num += workColumnSpacing;
		}
		if (p.Incapacitated)
		{
			GUI.color = Color.red;
			GenUI.DrawLineHorizontal(new Vector2(175f, rowY + 15f), num - 175f - 17f);
			GUI.color = Color.white;
		}
	}
}
