using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public class Dialog_BillConfig : Layer
{
	private Thing table;

	private Bill bill;

	private Vector2 scrollPosition;

	public Dialog_BillConfig(Bill bill, Thing table)
	{
		this.table = table;
		this.bill = bill;
		SetCentered(700f, 550f);
		category = LayerCategory.GameDialog;
		forcePause = true;
		absorbAllInput = true;
		doCloseX = true;
		closeOnEscapeKey = true;
		doCloseButton = true;
	}

	private void AdjustCount(int offset)
	{
		if (offset > 0)
		{
			SoundDef.Named("TickHigh").PlayOneShotOnCamera();
		}
		else
		{
			SoundDef.Named("TickLow").PlayOneShotOnCamera();
		}
		bill.repeatCount += offset;
		if (bill.repeatCount < 1)
		{
			bill.repeatCount = 1;
		}
	}

	public override void LayerUpdate()
	{
		bill.TryDrawIngredientSearchRadiusOnMap(table.Position);
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Medium;
		Rect rect = new Rect(0f, 0f, 400f, 50f);
		Widgets.Label(rect, bill.Label);
		Text.Font = GameFont.Small;
		Rect rect2 = new Rect(0f, 50f, 180f, inRect.height - 50f);
		Listing_Standard listing_Standard = new Listing_Standard(rect2);
		if (bill.suspended)
		{
			if (listing_Standard.DoButton("Suspended".Translate()))
			{
				bill.suspended = false;
			}
		}
		else if (listing_Standard.DoButton("NotSuspended".Translate()))
		{
			bill.suspended = true;
		}
		string label = "But";
		if (bill.repeatMode == BillRepeatMode.RepeatCount)
		{
			label = "DoXTimes".Translate();
		}
		if (bill.repeatMode == BillRepeatMode.TargetCount)
		{
			label = "DoUntilYouHaveX".Translate();
		}
		if (bill.repeatMode == BillRepeatMode.Forever)
		{
			label = "DoForever".Translate();
		}
		if (listing_Standard.DoButton(label))
		{
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			list.Add(new FloatMenuOption("DoXTimes".Translate(), delegate
			{
				bill.repeatMode = BillRepeatMode.RepeatCount;
			}));
			FloatMenuOption floatMenuOption = new FloatMenuOption("DoUntilYouHaveX".Translate(), null);
			if (!bill.recipe.CanUseTargetCount)
			{
				floatMenuOption.action = delegate
				{
					Messages.Message("RecipeCannotHaveTargetCount".Translate(), MessageSound.Reject);
				};
			}
			else
			{
				floatMenuOption.action = delegate
				{
					bill.repeatMode = BillRepeatMode.TargetCount;
				};
			}
			list.Add(floatMenuOption);
			list.Add(new FloatMenuOption("DoForever".Translate(), delegate
			{
				bill.repeatMode = BillRepeatMode.Forever;
			}));
			Find.LayerStack.Add(new Layer_FloatMenu(list));
		}
		string label2 = ("BillStoreMode_" + bill.storeMode).Translate();
		if (listing_Standard.DoButton(label2))
		{
			List<FloatMenuOption> list2 = new List<FloatMenuOption>();
			foreach (int value in Enum.GetValues(typeof(BillStoreMode)))
			{
				BillStoreMode smLocal = (BillStoreMode)value;
				list2.Add(new FloatMenuOption(("BillStoreMode_" + (BillStoreMode)value).Translate(), delegate
				{
					bill.storeMode = smLocal;
				}));
			}
			Find.LayerStack.Add(new Layer_FloatMenu(list2));
		}
		listing_Standard.DoGap();
		if (bill.repeatMode == BillRepeatMode.RepeatCount)
		{
			listing_Standard.DoLabel("RepeatCount".Translate(bill.RepeatInfoText));
			listing_Standard.DoIntSetter(ref bill.repeatCount, 1, "1", 42f);
			listing_Standard.DoIntAdjuster(ref bill.repeatCount, 1);
			listing_Standard.DoIntAdjuster(ref bill.repeatCount, 25);
		}
		else if (bill.repeatMode == BillRepeatMode.TargetCount)
		{
			listing_Standard.DoLabel("TargetCount".Translate((bill.targetCount >= 999999) ? "Infinite".Translate() : bill.targetCount.ToString()));
			listing_Standard.DoIntSetter(ref bill.targetCount, 1, "1", 42f);
			listing_Standard.DoIntAdjuster(ref bill.targetCount, 1, 1);
			listing_Standard.DoIntAdjuster(ref bill.targetCount, 25, 1);
			listing_Standard.DoIntAdjuster(ref bill.targetCount, 250, 1);
		}
		listing_Standard.DoGap();
		listing_Standard.DoLabel("IngredientSearchRadius".Translate());
		listing_Standard.DoLabel(bill.ingredientSearchRadius.ToString("#####0"));
		bill.ingredientSearchRadius = listing_Standard.DoSlider(bill.ingredientSearchRadius, 5f, 100f);
		if (listing_Standard.DoButton(9999.ToString()))
		{
			bill.ingredientSearchRadius = 9999f;
		}
		listing_Standard.End();
		Rect rect3 = new Rect(rect2.xMax + 6f, 50f, 280f, 30f);
		Widgets.Label(rect3, "PermittedIngredients".Translate());
		Rect rect4 = new Rect(rect3);
		rect4.y += 30f;
		float height = inRect.height;
		Vector2 closeButSize = CloseButSize;
		rect4.yMax = height - closeButSize.y - 6f;
		ThingFilterGui.DoThingFilterConfigWindow(rect4, ref scrollPosition, bill.ingredientFilter, bill.recipe.fixedIngredientFilter);
		Text.Font = GameFont.Small;
		Rect rect5 = new Rect(rect4);
		rect5.x = rect4.xMax + 6f;
		rect5.xMax = inRect.width;
		StringBuilder stringBuilder = new StringBuilder();
		if (bill.recipe.description != null)
		{
			stringBuilder.AppendLine(bill.recipe.description);
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine("MinimumSkills".Translate());
		stringBuilder.AppendLine(bill.recipe.MinSkillString);
		Widgets.Label(rect5, stringBuilder.ToString());
	}
}
