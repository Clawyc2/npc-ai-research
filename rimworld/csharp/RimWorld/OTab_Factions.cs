using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class OTab_Factions : OverviewTab
{
	private const float RowMinHeight = 80f;

	private const float LabelRowHeight = 50f;

	private const float TypeColumnWidth = 100f;

	private const float NameColumnWidth = 220f;

	private const float RelationsColumnWidth = 100f;

	private const float NameLeftMargin = 15f;

	private Vector2 scrollPosition = Vector2.zero;

	private float scrollViewHeight;

	public OTab_Factions()
	{
		title = "FactionsTab".Translate();
		order = 800;
	}

	public override void PanelOnGUI(Rect fillRect)
	{
		Rect innerRect = fillRect.GetInnerRect(10f);
		GUI.BeginGroup(innerRect);
		Rect position = new Rect(0f, 0f, innerRect.width, innerRect.height);
		GUI.BeginGroup(position);
		Text.Font = GameFont.Small;
		GUI.color = Color.white;
		Rect outRect = new Rect(0f, 50f, position.width, position.height - 50f);
		Rect rect = new Rect(0f, 0f, position.width - 16f, scrollViewHeight);
		scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, rect);
		float num = 0f;
		foreach (Faction item in Find.FactionManager.AllFactionsInViewOrder)
		{
			if (item != Faction.OfColony)
			{
				GUI.color = new Color(1f, 1f, 1f, 0.2f);
				GenUI.DrawLineHorizontal(new Vector2(0f, num), rect.width);
				GUI.color = Color.white;
				num += DrawFactionRow(item, num, rect);
			}
		}
		if (Event.current.type == EventType.Layout)
		{
			scrollViewHeight = num;
		}
		Widgets.EndScrollView();
		GUI.EndGroup();
		GUI.EndGroup();
	}

	private float DrawFactionRow(Faction faction, float rowY, Rect fillRect)
	{
		Rect rect = new Rect(0f, rowY, 220f, 80f);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Faction item in Find.FactionManager.AllFactionsVisible)
		{
			if (item != faction && faction.IsHostileToward(item))
			{
				stringBuilder.AppendLine("HostileTo".Translate(item.name));
			}
		}
		string text = stringBuilder.ToString();
		float width = fillRect.width - rect.xMax;
		float num = Text.CalcHeight(text, width);
		float num2 = Mathf.Max(80f, num);
		Rect position = new Rect(0f, rowY, fillRect.width, num2);
		if (position.Contains(Event.current.mousePosition))
		{
			GUI.DrawTexture(position, GenUI.HighlightTex);
		}
		Text.Font = GameFont.Small;
		Text.Alignment = TextAnchor.UpperLeft;
		string label = faction.name + "\n" + faction.def.label;
		Widgets.Label(rect, label);
		Rect rect2 = new Rect(rect.xMax, rowY, 60f, 80f);
		Widgets.InfoButton(rect2.x, rect2.y, faction.def);
		Rect rect3 = new Rect(rect2.xMax, rowY, 220f, 80f);
		string text2 = GenString.NumberString(Mathf.RoundToInt(faction.GoodwillWith(Faction.OfColony)));
		if (Faction.OfColony.IsHostileToward(faction))
		{
			text2 = text2 + "\n" + "Hostile".Translate();
		}
		if (faction.ColonyGoodwill < 0f)
		{
			GUI.color = Color.red;
		}
		else if (faction.ColonyGoodwill == 0f)
		{
			GUI.color = Color.yellow;
		}
		else
		{
			GUI.color = Color.green;
		}
		Widgets.Label(rect3, text2);
		GUI.color = Color.white;
		TooltipHandler.TipRegion(rect3, "CurrentGoodwill".Translate());
		Rect rect4 = new Rect(rect3.xMax, rowY, width, num);
		Widgets.Label(rect4, text);
		Text.Alignment = TextAnchor.UpperLeft;
		return num2;
	}
}
