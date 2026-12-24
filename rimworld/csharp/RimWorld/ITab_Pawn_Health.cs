using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class ITab_Pawn_Health : ITab
{
	private const float topPadding = 20f;

	private const int HideBloodLossTicksThreshold = 60000;

	private const float ThoughtLevelHeight = 25f;

	private const float ThoughtLevelSpacing = 20f;

	private Vector2 scrollPosition = Vector2.zero;

	private float scrollViewHeight;

	private bool highlight = true;

	private static readonly Color separatorColor = new Color(0.341f, 0.341f, 0.341f);

	private static readonly Color highlightColor = new Color(0.5f, 0.5f, 0.5f, 1f);

	private static readonly Color staticHighlightColor = new Color(0.75f, 0.75f, 0.85f, 1f);

	private static readonly Color VeryPoorColor = new Color(0.4f, 0.4f, 0.4f);

	private static readonly Color PoorColor = new Color(0.55f, 0.55f, 0.55f);

	private static readonly Color WeakenedColor = new Color(0.7f, 0.7f, 0.7f);

	private static readonly Color MediumPainColor = new Color(0.9f, 0.9f, 0f);

	private static readonly Color SeverePainColor = new Color(0.9f, 0.5f, 0f);

	private static readonly Color OldInjuryColor = new Color(0.72f, 0.72f, 0.72f);

	private Pawn SelPawnForHealth
	{
		get
		{
			if (base.SelPawn != null)
			{
				return base.SelPawn;
			}
			if (base.SelThing is Corpse corpse)
			{
				return corpse.sourcePawn;
			}
			throw new InvalidOperationException("Health tab on non-pawn non-corpse " + base.SelThing);
		}
	}

	private Corpse SelCorpse => base.SelThing as Corpse;

	private bool HideBloodLoss => SelCorpse != null && SelCorpse.Age > 60000;

	public ITab_Pawn_Health()
	{
		size = new Vector2(600f, 430f);
		labelKey = "TabHealth";
	}

	protected override void FillTab()
	{
		Rect rect = new Rect(0f, 20f, size.x, size.y - 20f);
		Rect rect2 = new Rect(rect.x, rect.y, rect.width * 0.4f, rect.height);
		rect2 = rect2.GetInnerRect(10f);
		Rect rect3 = new Rect(rect.x + rect.width * 0.4f, rect.y, rect.width * 0.6f, rect.height);
		rect3 = rect3.GetInnerRect(10f);
		GUI.color = separatorColor;
		GenUI.DrawLineVertical(new Vector2((rect2.xMax + rect3.x) / 2f, rect.y - 20f), rect.height + 20f);
		rect2.y -= 15f;
		GUI.BeginGroup(rect2);
		float num = 0f;
		Text.Font = GameFont.Medium;
		GUI.color = Color.white;
		Text.Alignment = TextAnchor.UpperCenter;
		Widgets.Label(new Rect(0f, 0f, rect2.width, 50f), new GUIContent(HealthUtility.GetGeneralConditionLabel(SelPawnForHealth)));
		num += 43f;
		num = DrawNeeds(num, rect2);
		if (SelPawnForHealth.def.race.isFlesh)
		{
			Pair<string, Color> painLabel = GetPainLabel();
			string tipLabel = "PainLevel".Translate() + ": " + (SelPawnForHealth.healthTracker.bodyModel.Pain * 100f).ToString("F0") + "%";
			num = DrawLeftRow(rect2, num, "PainLevel".Translate(), painLabel.First, painLabel.Second, tipLabel);
		}
		if (!(base.SelThing is Corpse))
		{
			IEnumerable<PawnActivity> enumerable = ((!SelPawnForHealth.def.race.isFlesh) ? SelPawnForHealth.healthTracker.MechanoidActivities : ((IEnumerable<PawnActivity>)Enum.GetValues(typeof(PawnActivity))));
			foreach (PawnActivity item in enumerable)
			{
				Pair<string, Color> efficiencyLabel = GetEfficiencyLabel(item);
				string tipLabel2 = "Efficiency".Translate() + ": " + (SelPawnForHealth.healthTracker.GetEfficiency(item) * 100f).ToString("F0") + "%";
				num = DrawLeftRow(rect2, num, item.HumanName(SelPawnForHealth), efficiencyLabel.First, efficiencyLabel.Second, tipLabel2);
			}
		}
		GUI.EndGroup();
		GUI.BeginGroup(rect3);
		Rect outRect = new Rect(0f, 0f, rect3.width, rect3.height);
		Rect viewRect = new Rect(0f, 0f, rect3.width - 16f, scrollViewHeight);
		GUI.color = Color.white;
		scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, viewRect);
		float curY = 0f;
		highlight = true;
		IEnumerable<NonlocalInjury> enumerable2 = from x in SelPawnForHealth.healthTracker.bodyModel.GetNonlocalInjuries()
			where x.damage != 0 && (x.def != InjuryDefOf.BloodLoss || !HideBloodLoss)
			select x;
		bool flag = false;
		if (enumerable2.Any())
		{
			flag = true;
			curY = DrawNonlocalInjuryRow(rect3, curY, enumerable2);
		}
		foreach (MissingBodyPart missingPartsCommonAncestor in SelPawnForHealth.healthTracker.bodyModel.GetMissingPartsCommonAncestors())
		{
			flag = true;
			curY = DrawBodyPartRow(null, missingPartsCommonAncestor, rect3, curY);
		}
		foreach (BodyDefPart injuredPart in SelPawnForHealth.healthTracker.bodyModel.GetInjuredParts())
		{
			flag = true;
			curY = DrawBodyPartRow(injuredPart, null, rect3, curY);
		}
		if (!flag)
		{
			GUI.color = Color.gray;
			Text.Alignment = TextAnchor.UpperCenter;
			Widgets.Label(new Rect(0f, 0f, rect3.width, 30f), new GUIContent("NoInjuries".Translate()));
			Text.Alignment = TextAnchor.UpperLeft;
		}
		if (Event.current.type == EventType.Layout)
		{
			scrollViewHeight = curY;
		}
		Widgets.EndScrollView();
		GUI.EndGroup();
		GUI.color = Color.white;
	}

	private float DrawNeeds(float curY, Rect leftRect)
	{
		Text.Font = GameFont.Small;
		Text.Alignment = TextAnchor.UpperLeft;
		Rect rect = new Rect(0f, curY, leftRect.width, 25f);
		bool flag = false;
		if (base.SelPawn != null)
		{
			if (base.SelPawn.food != null)
			{
				flag = true;
				GenUI.DrawStatusLevel(base.SelPawn.food.Food, rect);
				rect.y += 45f;
			}
			if (base.SelPawn.rest != null)
			{
				flag = true;
				GenUI.DrawStatusLevel(base.SelPawn.rest.Rest, rect);
				rect.y += 45f;
			}
		}
		if (!flag)
		{
			rect.y += 10f;
		}
		return rect.y;
	}

	private float DrawLeftRow(Rect leftRect, float curY, string leftLabel, string rightLabel, Color rightLabelColor, string tipLabel)
	{
		Rect position = new Rect(0f, curY, leftRect.width, 20f);
		if (position.Contains(Event.current.mousePosition))
		{
			GUI.color = highlightColor;
			GUI.DrawTexture(position, GenUI.HighlightTex);
		}
		GUI.color = Color.white;
		Widgets.Label(new Rect(0f, curY, leftRect.width * 0.65f, 30f), new GUIContent(leftLabel));
		GUI.color = rightLabelColor;
		Widgets.Label(new Rect(leftRect.width * 0.65f, curY, leftRect.width * 0.35f, 30f), new GUIContent(rightLabel));
		TooltipHandler.TipRegion(new Rect(0f, curY, leftRect.width, 20f), new TipSignal(tipLabel));
		curY += 20f;
		return curY;
	}

	private float DrawBodyPartRow(BodyDefPart part, MissingBodyPart missingPart, Rect rightRect, float curY)
	{
		float num = rightRect.width / 2f;
		float a = 0f;
		if (part != null)
		{
			a = Text.CalcHeight(part.def.label, num);
		}
		else if (missingPart != null)
		{
			a = Text.CalcHeight(missingPart.Label, num);
		}
		float b = 0f;
		float num2 = curY;
		if (part != null)
		{
			float num3 = 0f;
			foreach (IGrouping<string, Injury> item in from x in SelPawnForHealth.healthTracker.bodyModel.GetInjuries(part)
				group x by x.Label)
			{
				int num4 = item.Count();
				string text = item.First().Label;
				if (num4 != 1)
				{
					text = text + " x" + num4;
				}
				num3 += Text.CalcHeight(text, num);
			}
			b = num3;
		}
		Rect rect = new Rect(0f, curY, rightRect.width, Mathf.Max(a, b));
		DoRightRowHighlight(rect);
		StringBuilder stringBuilder = new StringBuilder();
		if (part != null)
		{
			stringBuilder.Append(part.def.label);
		}
		else if (missingPart != null)
		{
			stringBuilder.Append(missingPart.Label);
		}
		stringBuilder.Append(": ");
		if (missingPart != null)
		{
			GUI.color = Color.gray;
			Widgets.Label(new Rect(0f, curY, num, 100f), new GUIContent(missingPart.Label));
			string first = HealthUtility.GetPartConditionLabel(SelPawnForHealth, missingPart.Part).First;
			Widgets.Label(new Rect(num, curY, num, 20f), new GUIContent(first));
			stringBuilder.Append(first);
		}
		else if (part != null)
		{
			Pair<string, Color> partConditionLabel = HealthUtility.GetPartConditionLabel(SelPawnForHealth, part);
			GUI.color = partConditionLabel.Second;
			Widgets.Label(new Rect(0f, curY, num, 100f), new GUIContent(part.def.label));
			stringBuilder.Append(partConditionLabel.First + " (" + SelPawnForHealth.healthTracker.bodyModel.GetHealth(part) + " / " + part.def.GetMaxHealth(SelPawnForHealth) + ")");
		}
		GUI.color = Color.white;
		if (part != null)
		{
			stringBuilder.AppendLine();
			foreach (IGrouping<string, Injury> item2 in from x in SelPawnForHealth.healthTracker.bodyModel.GetInjuries(part)
				group x by x.Label)
			{
				int num5 = 0;
				foreach (Injury item3 in item2)
				{
					num5++;
					stringBuilder.AppendLine();
					stringBuilder.Append(item3.Label);
					stringBuilder.Append(": -");
					stringBuilder.Append(item3.damage.ToString());
				}
				string text2 = item2.First().Label;
				if (num5 != 1)
				{
					text2 = text2 + " x" + num5;
				}
				Injury injury = item2.FirstOrDefault();
				if (injury != null && injury.isOld)
				{
					GUI.color = OldInjuryColor;
				}
				else
				{
					GUI.color = Color.white;
				}
				float num6 = Text.CalcHeight(text2, num);
				Widgets.Label(new Rect(num, curY, num, num6), new GUIContent(text2));
				curY += num6;
			}
		}
		GUI.color = Color.white;
		curY = num2 + Mathf.Max(a, b);
		TooltipHandler.TipRegion(rect, new TipSignal(stringBuilder.ToString()));
		return curY;
	}

	private float DrawNonlocalInjuryRow(Rect rightRect, float curY, IEnumerable<NonlocalInjury> injs)
	{
		float halfWidth = rightRect.width / 2f;
		float height = injs.Sum((NonlocalInjury x) => Text.CalcHeight(x.def.label, halfWidth));
		Rect rect = new Rect(0f, curY, rightRect.width, height);
		DoRightRowHighlight(rect);
		StringBuilder stringBuilder = new StringBuilder();
		GUI.color = HealthUtility.DarkRedColor;
		Widgets.Label(new Rect(0f, curY, halfWidth, 20f), new GUIContent("WholeBody".Translate()));
		bool flag = false;
		foreach (NonlocalInjury inj in injs)
		{
			float num = Mathf.Clamp((float)inj.damage / 30f, 0f, 1f);
			if (flag)
			{
				stringBuilder.AppendLine();
			}
			flag = true;
			stringBuilder.Append(inj.def.label);
			stringBuilder.Append(": ");
			stringBuilder.Append((num * 100f).ToString("F0"));
			stringBuilder.Append("%");
			GUI.color = Color.white;
			float num2 = Text.CalcHeight(inj.def.label, halfWidth);
			Widgets.Label(new Rect(halfWidth, curY, halfWidth, num2), new GUIContent(inj.def.label));
			curY += num2;
		}
		TooltipHandler.TipRegion(rect, new TipSignal(stringBuilder.ToString()));
		return curY;
	}

	private void DoRightRowHighlight(Rect rowRect)
	{
		if (highlight)
		{
			GUI.color = staticHighlightColor;
			GUI.DrawTexture(rowRect, GenUI.HighlightTex);
		}
		highlight = !highlight;
		if (rowRect.Contains(Event.current.mousePosition))
		{
			GUI.color = highlightColor;
			GUI.DrawTexture(rowRect, GenUI.HighlightTex);
		}
	}

	public Pair<string, Color> GetEfficiencyLabel(PawnActivity activity)
	{
		float efficiency = SelPawnForHealth.healthTracker.GetEfficiency(activity);
		string empty = string.Empty;
		Color white = Color.white;
		if (efficiency < 0.1f)
		{
			empty = "None".Translate();
			white = HealthUtility.DarkRedColor;
		}
		else if (efficiency < 0.4f)
		{
			empty = "VeryPoor".Translate();
			white = VeryPoorColor;
		}
		else if (efficiency < 0.7f)
		{
			empty = "Poor".Translate();
			white = PoorColor;
		}
		else if (efficiency < 0.9f)
		{
			empty = "Weakened".Translate();
			white = WeakenedColor;
		}
		else
		{
			empty = "GoodCondition".Translate();
			white = HealthUtility.GoodConditionColor;
		}
		return new Pair<string, Color>(empty, white);
	}

	public Pair<string, Color> GetPainLabel()
	{
		float pain = SelPawnForHealth.healthTracker.bodyModel.Pain;
		string empty = string.Empty;
		Color white = Color.white;
		if (Mathf.Approximately(pain, 0f))
		{
			empty = "NoPain".Translate();
			white = HealthUtility.GoodConditionColor;
		}
		else if (pain < 0.15f)
		{
			empty = "LittlePain".Translate();
			white = Color.gray;
		}
		else if (pain < 0.4f)
		{
			empty = "MediumPain".Translate();
			white = MediumPainColor;
		}
		else if (pain < 0.8f)
		{
			empty = "SeverePain".Translate();
			white = SeverePainColor;
		}
		else
		{
			empty = "ExtremePain".Translate();
			white = HealthUtility.DarkRedColor;
		}
		return new Pair<string, Color>(empty, white);
	}
}
