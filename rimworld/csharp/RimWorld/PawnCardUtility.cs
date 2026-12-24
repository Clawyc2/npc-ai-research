using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public static class PawnCardUtility
{
	private const int MainRectsY = 100;

	private const float MainRectsHeight = 450f;

	private const int ConfigRectTitlesHeight = 40;

	public static Vector2 PawnCardSize = new Vector2(570f, 470f);

	public static void DrawPawnCard(Pawn pawn)
	{
		DrawPawnCard(pawn, null);
	}

	public static void DrawPawnCard(Pawn curPawn, Action randomizeCallback)
	{
		bool flag = randomizeCallback != null;
		Rect rect = new Rect(0f, 0f, 300f, 30f);
		if (flag)
		{
			Rect rect2 = new Rect(rect);
			rect2.width *= 0.333f;
			Rect rect3 = new Rect(rect);
			rect3.width *= 0.333f;
			rect3.x += rect3.width;
			Rect rect4 = new Rect(rect);
			rect4.width *= 0.333f;
			rect4.x += rect3.width * 2f;
			DoNameInputRect(rect2, ref curPawn.story.name.first, 12);
			if (curPawn.story.name.nick == curPawn.story.name.first || curPawn.story.name.nick == curPawn.story.name.last)
			{
				GUI.color = new Color(1f, 1f, 1f, 0.5f);
			}
			DoNameInputRect(rect3, ref curPawn.story.name.nick, 9);
			GUI.color = Color.white;
			DoNameInputRect(rect4, ref curPawn.story.name.last, 12);
			TooltipHandler.TipRegion(rect2, "FirstNameDesc".Translate());
			TooltipHandler.TipRegion(rect3, "ShortIdentifierDesc".Translate());
			TooltipHandler.TipRegion(rect4, "LastNameDesc".Translate());
		}
		else
		{
			rect.width = 999f;
			Text.Font = GameFont.Medium;
			Widgets.Label(rect, curPawn.Name.ToString());
			Text.Font = GameFont.Small;
			if (curPawn.IsColonist)
			{
				Rect rect5 = new Rect(PawnCardSize.x - 85f, rect.y, 30f, 30f);
				TooltipHandler.TipRegion(rect5, new TipSignal("RenameColonist".Translate()));
				if (Widgets.ImageButton(rect5, ButtonTex.Rename))
				{
					Find.LayerStack.Add(new Dialog_NamePawn(curPawn));
				}
			}
		}
		if (randomizeCallback != null)
		{
			Rect butRect = new Rect(320f, 0f, 175f, 40f);
			if (Widgets.TextButton(butRect, "Randomize".Translate()))
			{
				SoundDefOf.TickTiny.PlayOneShotOnCamera();
				randomizeCallback();
			}
		}
		Rect rect6 = new Rect(0f, 45f, 300f, 30f);
		string text = ((curPawn.gender != Gender.Male) ? "Female".Translate() : "Male".Translate());
		Widgets.Label(rect6, text + " " + curPawn.def.label + " " + curPawn.KindLabel + ", " + "AgeIndicator".Translate(curPawn.age));
		Rect position = new Rect(0f, 100f, 250f, 450f);
		Rect position2 = new Rect(position.xMax, 100f, 258f, 450f);
		GUI.BeginGroup(position);
		float num = 0f;
		Text.Font = GameFont.Medium;
		Widgets.Label(new Rect(0f, 0f, 200f, 30f), "Backstory".Translate());
		num += 30f;
		Text.Font = GameFont.Small;
		foreach (int value in Enum.GetValues(typeof(BackstorySlot)))
		{
			Rect rect7 = new Rect(0f, num, position.width, 24f);
			if (rect7.Contains(Event.current.mousePosition))
			{
				Widgets.DrawHighlight(rect7);
			}
			TooltipHandler.TipRegion(rect7, curPawn.story.GetBackstory((BackstorySlot)value).FullDescriptionFor(curPawn));
			Text.Alignment = TextAnchor.MiddleLeft;
			string text2 = ((value != 1) ? "Childhood".Translate() : "Adulthood".Translate());
			Widgets.Label(rect7, text2 + ":");
			Text.Alignment = TextAnchor.UpperLeft;
			Rect rect8 = new Rect(rect7);
			rect8.x += 90f;
			rect8.width -= 90f;
			string title = curPawn.story.GetBackstory((BackstorySlot)value).title;
			Widgets.Label(rect8, title);
			num += rect7.height + 2f;
		}
		num += 25f;
		Text.Font = GameFont.Medium;
		Widgets.Label(new Rect(0f, num, 200f, 30f), "IncapableOf".Translate());
		num += 30f;
		Text.Font = GameFont.Small;
		StringBuilder stringBuilder = new StringBuilder();
		List<WorkTags> list = curPawn.story.DisabledWorkTags.ToList();
		if (list.Count == 0)
		{
			stringBuilder.Append("(" + "NoneLower".Translate() + "), ");
		}
		else
		{
			foreach (WorkTags item in list)
			{
				stringBuilder.Append(item.LabelTranslated());
				stringBuilder.Append(", ");
			}
		}
		string text3 = stringBuilder.ToString();
		text3 = text3.Substring(0, text3.Length - 2);
		Rect rect9 = new Rect(0f, num, position.width, 999f);
		Widgets.Label(rect9, text3);
		num += 100f;
		Text.Font = GameFont.Medium;
		Widgets.Label(new Rect(0f, num, 200f, 30f), "Traits".Translate());
		num += 30f;
		Text.Font = GameFont.Small;
		foreach (Trait allTrait in curPawn.story.traits.allTraits)
		{
			Rect rect10 = new Rect(0f, num, position.width, 24f);
			if (rect10.Contains(Event.current.mousePosition))
			{
				Widgets.DrawHighlight(rect10);
			}
			Widgets.Label(rect10, allTrait.Label);
			num += rect10.height + 2f;
			Trait trLocal = allTrait;
			TooltipHandler.TipRegion(tip: new TipSignal(() => trLocal.TipString(curPawn), (int)num * 37), rect: rect10);
		}
		GUI.EndGroup();
		GUI.BeginGroup(position2);
		Text.Font = GameFont.Medium;
		Widgets.Label(new Rect(0f, 0f, 200f, 30f), "Skills".Translate());
		SkillUI.DrawSkillsOf(DrawMode: (Game.Mode != GameMode.OnMap) ? SkillUI.SkillDrawMode.Menu : SkillUI.SkillDrawMode.Gameplay, p: curPawn, Offset: new Vector2(0f, 35f));
		GUI.EndGroup();
	}

	public static void DoNameInputRect(Rect rect, ref string name, int maxLength)
	{
		string text = Widgets.TextField(rect, name);
		Regex regex = new Regex("^[a-zA-Z '\\-]*$");
		if (text.Length <= maxLength && regex.IsMatch(text))
		{
			name = text;
		}
	}
}
