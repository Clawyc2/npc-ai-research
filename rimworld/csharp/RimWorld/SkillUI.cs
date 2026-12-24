using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld;

public static class SkillUI
{
	public enum SkillDrawMode
	{
		Gameplay,
		Menu
	}

	private const float SkillWidth = 240f;

	private const float SkillHeight = 24f;

	private const float SkillYSpacing = 3f;

	private const float LeftEdgeMargin = 6f;

	private const float IncButX = 205f;

	private const float IncButSpacing = 10f;

	private static float levelLabelWidth = -1f;

	private static readonly Color DisabledSkillColor = new Color(1f, 1f, 1f, 0.5f);

	private static Texture2D PassionMinorIcon = ContentFinder<Texture2D>.Get("UI/Icons/PassionMinor");

	private static Texture2D PassionMajorIcon = ContentFinder<Texture2D>.Get("UI/Icons/PassionMajor");

	private static Texture2D SkillBarFillTex = MaterialMaker.NewSolidColorTexture(new Color(1f, 1f, 1f, 0.1f));

	public static void DrawSkillsOf(Pawn p, Vector2 Offset, SkillDrawMode DrawMode)
	{
		Text.Font = GameFont.Small;
		foreach (SkillDef allDef in DefDatabase<SkillDef>.AllDefs)
		{
			float x = Text.CalcSize(allDef.skillLabel).x;
			if (x > levelLabelWidth)
			{
				levelLabelWidth = x;
			}
		}
		int num = 0;
		foreach (SkillRecord skill in p.skills.skills)
		{
			float y = (float)num * 27f + Offset.y;
			DrawSkill(skill, new Vector2(Offset.x, y), DrawMode);
			num++;
		}
	}

	private static void DrawSkill(SkillRecord skill, Vector2 topLeft, SkillDrawMode drawMode)
	{
		Rect rect = new Rect(topLeft.x, topLeft.y, 240f, 24f);
		if (rect.Contains(Event.current.mousePosition))
		{
			GUI.DrawTexture(rect, GenUI.HighlightTex);
		}
		GUI.BeginGroup(rect);
		Text.Alignment = TextAnchor.MiddleLeft;
		Rect rect2 = new Rect(6f, 0f, levelLabelWidth + 6f, rect.height);
		rect2.yMin += 3f;
		Widgets.Label(rect2, skill.def.skillLabel);
		Rect position = new Rect(rect2.xMax, 0f, 24f, 24f);
		if (skill.passion > Passion.None)
		{
			Texture2D image = ((skill.passion != Passion.Major) ? PassionMinorIcon : PassionMajorIcon);
			GUI.DrawTexture(position, image);
		}
		if (!skill.TotallyDisabled)
		{
			Rect screenRect = new Rect(position.xMax, 0f, rect.width - position.xMax, rect.height);
			Widgets.FillableBar(screenRect, (float)skill.level / 20f, SkillBarFillTex, doBlackBorder: false, null);
		}
		Rect rect3 = new Rect(position.xMax + 4f, 0f, 999f, rect.height);
		rect3.yMin += 3f;
		string label;
		if (skill.TotallyDisabled)
		{
			GUI.color = DisabledSkillColor;
			label = "-";
		}
		else
		{
			label = GenString.NumberString(skill.level);
		}
		Text.Alignment = TextAnchor.MiddleLeft;
		Widgets.Label(rect3, label);
		GUI.color = Color.white;
		GUI.EndGroup();
		TooltipHandler.TipRegion(rect, skill.GetTooltip());
	}
}
