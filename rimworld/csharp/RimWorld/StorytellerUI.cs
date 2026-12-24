using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public static class StorytellerUI
{
	private const float TitleAreaHeight = 50f;

	private static Vector2 scrollPosition = default(Vector2);

	private static readonly Texture2D StorytellerHighlightTex = ContentFinder<Texture2D>.Get("UI/HeroArt/Storytellers/Highlight");

	internal static void DrawStorytellerSelectionInterface(Rect inRect, ref StorytellerDef chosenStoryteller, ref float challengeScale)
	{
		Text.Font = GameFont.Medium;
		Widgets.Label(new Rect(0f, 0f, 300f, 300f), "ChooseAIStoryteller".Translate());
		float num = 50f;
		Rect position = new Rect(0f, num, inRect.width, inRect.height - num - 50f);
		GUI.BeginGroup(position);
		float height = position.height;
		Vector2 portraitSizeLarge = Storyteller.PortraitSizeLarge;
		float top = height - portraitSizeLarge.y - 1f;
		Vector2 portraitSizeLarge2 = Storyteller.PortraitSizeLarge;
		float x = portraitSizeLarge2.x;
		Vector2 portraitSizeLarge3 = Storyteller.PortraitSizeLarge;
		Rect position2 = new Rect(390f, top, x, portraitSizeLarge3.y);
		GUI.DrawTexture(position2, chosenStoryteller.portraitLarge);
		GenUI.DrawLineHorizontal(new Vector2(0f, position.height), position.width);
		Vector2 portraitSizeTiny = Storyteller.PortraitSizeTiny;
		Rect outRect = new Rect(0f, 0f, portraitSizeTiny.x + 16f, position.height);
		Vector2 portraitSizeTiny2 = Storyteller.PortraitSizeTiny;
		float x2 = portraitSizeTiny2.x;
		float num2 = DefDatabase<StorytellerDef>.AllDefs.Count();
		Vector2 portraitSizeTiny3 = Storyteller.PortraitSizeTiny;
		Rect viewRect = new Rect(0f, 0f, x2, num2 * (portraitSizeTiny3.y + 10f));
		scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, viewRect);
		Vector2 portraitSizeTiny4 = Storyteller.PortraitSizeTiny;
		float x3 = portraitSizeTiny4.x;
		Vector2 portraitSizeTiny5 = Storyteller.PortraitSizeTiny;
		Rect rect = new Rect(0f, 0f, x3, portraitSizeTiny5.y);
		foreach (StorytellerDef item in DefDatabase<StorytellerDef>.AllDefs.OrderBy((StorytellerDef tel) => tel.listOrder))
		{
			if (Widgets.ImageButton(rect, item.portraitTiny))
			{
				chosenStoryteller = item;
			}
			if (chosenStoryteller == item)
			{
				GUI.DrawTexture(rect, StorytellerHighlightTex);
			}
			rect.y += rect.height + 8f;
		}
		Widgets.EndScrollView();
		Text.Font = GameFont.Small;
		Rect rect2 = new Rect(outRect.xMax + 8f, 0f, 240f, 999f);
		Widgets.Label(rect2, "HowStorytellersWork".Translate());
		Rect rect3 = new Rect(outRect.xMax + 8f, outRect.yMin + 200f, 300f, position.height - 300f);
		Text.Font = GameFont.Medium;
		Rect rect4 = new Rect(rect3.x + 15f, rect3.y - 40f, 9999f, 40f);
		Widgets.Label(rect4, chosenStoryteller.label);
		Rect innerRect = rect3.GetInnerRect(0f);
		GUI.BeginGroup(innerRect);
		Text.Alignment = TextAnchor.UpperLeft;
		Text.Font = GameFont.Small;
		Rect rect5 = new Rect(0f, 0f, innerRect.width, 120f);
		Widgets.Label(rect5, chosenStoryteller.description);
		float num3 = rect5.yMax + 6f;
		foreach (Tuple<string, float> item2 in ChallengeScaleUtility.ChallengeScaleOptions())
		{
			Rect rect6 = new Rect(0f, num3, innerRect.width, 30f);
			if (rect6.Contains(Event.current.mousePosition))
			{
				Widgets.DrawHighlight(rect6);
			}
			TooltipHandler.TipRegion(rect6, "ChallengeScaleTip".Translate(item2.Second.ToStringPercent()));
			if (Widgets.LabelRadioButton(rect6, item2.First, challengeScale == item2.Second))
			{
				challengeScale = item2.Second;
			}
			num3 += 30f;
		}
		GUI.EndGroup();
		GUI.EndGroup();
	}
}
