using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public class Dialog_DefCard : Layer
{
	private Def def;

	private PawnKindDef pawnKindDef;

	private Vector2 scrollPosition = Vector2.zero;

	private float scrollViewHeight;

	public Dialog_DefCard(Def def)
		: this(def, null)
	{
	}

	public Dialog_DefCard(Def def, PawnKindDef pawnKindDef)
	{
		this.def = def;
		this.pawnKindDef = pawnKindDef;
		SetCentered(600f, 400f);
		category = LayerCategory.GameDialog;
		closeOnEscapeKey = true;
		doCloseButton = true;
		doCloseX = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		Rect rect = new Rect(0f, 0f, inRect.width, 40f);
		Text.Font = GameFont.Medium;
		Widgets.Label(rect, def.label);
		Text.Font = GameFont.Small;
		float num = Text.CalcHeight(def.description, inRect.width);
		Rect rect2 = new Rect(0f, 40f, inRect.width, num);
		Widgets.Label(rect2, def.description);
		num += 28f;
		DrawProperties(new Rect(inRect.x, inRect.y + 40f + num, inRect.width, inRect.height - num - 80f));
		GUI.color = new Color(1f, 1f, 1f);
	}

	private void DrawProperties(Rect rect)
	{
		Color color = new Color(1f, 1f, 1f);
		Color color2 = new Color(0.75f, 0.75f, 0.85f);
		float num = 220f;
		Rect outRect = new Rect(0f, 0f, rect.width, rect.height);
		Rect viewRect = new Rect(0f, 0f, rect.width - 16f, scrollViewHeight);
		GUI.color = Color.white;
		float num2 = 0f;
		GUI.BeginGroup(rect);
		scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, viewRect);
		foreach (Tuple<string, string> stat in GetStats())
		{
			GUI.color = color;
			Rect rect2 = new Rect(0f, num2, viewRect.width, 20f);
			Widgets.Label(rect2, stat.First);
			GUI.color = color2;
			float num3 = Text.CalcHeight(stat.Second, viewRect.width - num);
			Rect rect3 = new Rect(num, num2, viewRect.width - num, num3);
			Widgets.Label(rect3, stat.Second);
			num2 += num3 - 4f;
		}
		if (Event.current.type == EventType.Layout)
		{
			scrollViewHeight = num2;
		}
		Widgets.EndScrollView();
		GUI.EndGroup();
	}

	private IEnumerable<Tuple<string, string>> GetStats()
	{
		foreach (Tuple<string, string> defCardStat in def.DefCardStats)
		{
			yield return defCardStat;
		}
		if (pawnKindDef != null && def is ThingDef thingDef && thingDef.race != null && thingDef.race.humanoid)
		{
			float recruitDifficulty = pawnKindDef.recruitDifficulty;
			yield return new Tuple<string, string>("RecruitDifficulty".Translate(), recruitDifficulty.ToString("0.##"));
		}
	}
}
