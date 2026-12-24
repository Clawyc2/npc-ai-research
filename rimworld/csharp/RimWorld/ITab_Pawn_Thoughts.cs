using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class ITab_Pawn_Thoughts : ITab
{
	private const float TopAreaHeight = 70f;

	private const float MainBarsHeight = 15f;

	private const float InTitleAreaHeight = 75f;

	private const float InTitleLabelHeight = 28f;

	private const float ThoughtHeight = 20f;

	private const float ThoughtSpacing = 4f;

	private const float ThoughtIntervalY = 24f;

	private const float MoodX = 235f;

	private const float ThoughtEffectNumberSize = 32f;

	private const float BarAverageMarkerSize = 16f;

	private Vector2 thoughtScrollPosition = default(Vector2);

	private static readonly Vector2 MoodBarSize = new Vector2(240f, 25f);

	private static readonly Texture2D MoodThresholdMarkerTex = ContentFinder<Texture2D>.Get("UI/Misc/MoodThresholdMarker");

	private static readonly Texture2D BarAverageMarkerTex = ContentFinder<Texture2D>.Get("UI/Misc/BarAverageMarker");

	private static readonly Color MoodColor = new Color(0.1f, 1f, 0.1f);

	private static readonly Color MoodColorNegative = new Color(0f, 0.8f, 0f);

	private static readonly Color NoEffectColor = new Color(0.5f, 0.5f, 0.5f, 0.75f);

	public override bool IsVisible => base.SelPawn.psychology != null;

	public ITab_Pawn_Thoughts()
	{
		size = new Vector2(400f, 440f);
		labelKey = "TabThoughts";
	}

	public override void Opening()
	{
		thoughtScrollPosition = default(Vector2);
	}

	protected override void FillTab()
	{
		Text.Font = GameFont.Small;
		Text.Alignment = TextAnchor.MiddleCenter;
		Rect rect = new Rect(0f, 0f, size.x, 40f);
		Widgets.Label(rect, "Mood".Translate());
		float num = size.x / 2f;
		Vector2 moodBarSize = MoodBarSize;
		float left = num - moodBarSize.x / 2f;
		Vector2 moodBarSize2 = MoodBarSize;
		float x = moodBarSize2.x;
		Vector2 moodBarSize3 = MoodBarSize;
		Rect rect2 = new Rect(left, 40f, x, moodBarSize3.y);
		Widgets.FillableBar(rect2, base.SelPawn.psychology.mood.PercentFull);
		Widgets.FillableBarChangeArrows(rect2, base.SelPawn.psychology.mood.RateOfChange);
		float num2 = base.SelPawn.psychology.MentalBreakThreshold / 100f;
		Rect position = new Rect(rect2.x - 2f + rect2.width * num2, rect2.y - 4f, 4f, rect2.height + 8f);
		GUI.DrawTexture(position, MoodThresholdMarkerTex);
		DrawBarAverageMarkerAt(new Vector2(rect2.x + rect2.width * base.SelPawn.psychology.mood.ThoughtsTotal / 100f, rect2.y + rect2.height));
		Rect rect3 = new Rect(0f, 0f, size.x, 70f);
		TooltipHandler.TipRegion(rect3, base.SelPawn.psychology.mood.GetTooltip());
		Rect rect4 = new Rect(0f, 85f, size.x, size.y - 70f - 15f - 10f);
		rect4 = rect4.GetInnerRect(10f);
		DrawThoughtListing(rect4);
		Text.Alignment = TextAnchor.UpperLeft;
	}

	private void DrawThoughtListing(Rect listingRect)
	{
		List<ThoughtDef> list = base.SelPawn.psychology.thoughts.DistinctThoughtDefs.OrderByDescending((ThoughtDef th) => base.SelPawn.psychology.thoughts.EffectOfThoughtGroup(th, ThoughtEffectType.Mood) - 0.009f * base.SelPawn.psychology.thoughts.EffectOfThoughtGroup(th, ThoughtEffectType.Fear)).ToList();
		float height = (float)list.Count * 24f;
		thoughtScrollPosition = Widgets.BeginScrollView(listingRect, thoughtScrollPosition, new Rect(0f, 0f, listingRect.width - 16f, height));
		Text.Alignment = TextAnchor.MiddleLeft;
		float num = 0f;
		foreach (ThoughtDef item in list)
		{
			Rect rect = new Rect(0f, num, listingRect.width - 16f, 20f);
			DrawThoughtGroup(rect, item);
			num += 24f;
		}
		Widgets.EndScrollView();
	}

	private void DrawThoughtGroup(Rect rect, ThoughtDef def)
	{
		List<Thought> list = base.SelPawn.psychology.thoughts.ThoughtsOfDef(def).ToList();
		if (rect.Contains(Event.current.mousePosition))
		{
			GUI.DrawTexture(rect, GenUI.HighlightTex);
		}
		if (def.duration > 5)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(list[0].def.description);
			stringBuilder.AppendLine();
			stringBuilder.AppendLine();
			if (list.Count == 1)
			{
				stringBuilder.Append("ThoughtExpiresIn".Translate((def.duration - list[0].age).TickstoDaysString()));
			}
			else
			{
				stringBuilder.Append("ThoughtStartsExpiringIn".Translate((def.duration - list[0].age).TickstoDaysString()));
				stringBuilder.AppendLine();
				stringBuilder.Append("ThoughtFinishesExpiringIn".Translate((def.duration - list[list.Count - 1].age).TickstoDaysString()));
			}
			TooltipHandler.TipRegion(rect, new TipSignal(stringBuilder.ToString(), 7291));
		}
		else
		{
			TooltipHandler.TipRegion(rect, new TipSignal(list[0].def.description, 7141));
		}
		GUI.BeginGroup(rect);
		Text.Alignment = TextAnchor.MiddleLeft;
		Rect rect2 = new Rect(10f, 0f, 400f, 28f);
		string text = def.label;
		int num = Mathf.Min(list.Count, def.stackLimit);
		if (list.Count > 1)
		{
			text = text + " x" + num;
		}
		Widgets.Label(rect2, text);
		Text.Alignment = TextAnchor.MiddleCenter;
		float num2 = base.SelPawn.psychology.thoughts.EffectOfThoughtGroup(def, ThoughtEffectType.Mood);
		if (num2 == 0f)
		{
			GUI.color = NoEffectColor;
		}
		else if (num2 > 0f)
		{
			GUI.color = MoodColor;
		}
		else
		{
			GUI.color = MoodColorNegative;
		}
		Rect rect3 = new Rect(235f, 0f, 32f, 32f);
		Widgets.Label(rect3, num2.ToString("##0"));
		Text.Alignment = TextAnchor.UpperLeft;
		GUI.color = Color.white;
		GUI.EndGroup();
	}

	private void DrawBarAverageMarkerAt(Vector2 PointLoc)
	{
		Rect position = new Rect(PointLoc.x - 8f, PointLoc.y, 16f, 16f);
		GUI.DrawTexture(position, BarAverageMarkerTex);
	}
}
