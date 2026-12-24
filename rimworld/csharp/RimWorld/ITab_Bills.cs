using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public class ITab_Bills : ITab
{
	private const float TopAreaHeight = 35f;

	private const float ExtraViewHeight = 60f;

	private const float BillInterfaceHeight = 55f;

	private const float ButSize = 24f;

	private float viewHeight = 1000f;

	private Vector2 scrollPosition = default(Vector2);

	private Bill mouseoverBill;

	private static readonly Vector2 WinSize = new Vector2(300f, 480f);

	protected Building_WorkTable SelTable => (Building_WorkTable)base.SelThing;

	public ITab_Bills()
	{
		size = WinSize;
		labelKey = "TabBills";
		tutorHighlightTag = "TabBills";
	}

	protected override void FillTab()
	{
		KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.BillsTab, KnowledgeAmount.GuiFrame);
		Vector2 winSize = WinSize;
		float x = winSize.x;
		Vector2 winSize2 = WinSize;
		Rect innerRect = new Rect(0f, 0f, x, winSize2.y).GetInnerRect(10f);
		GUI.BeginGroup(innerRect);
		if (SelTable.billStack.Count < 10)
		{
			Text.Font = GameFont.Small;
			Rect butRect = new Rect(0f, 0f, 150f, 29f);
			if (Widgets.TextButton(butRect, "AddBill".Translate()))
			{
				List<FloatMenuOption> list = new List<FloatMenuOption>();
				foreach (RecipeDef recipe in SelTable.def.recipes)
				{
					RecipeDef localRecipe = recipe;
					list.Add(new FloatMenuOption(localRecipe.label.ToString(), delegate
					{
						if (!Find.ListerPawns.FreeColonists.Any((Pawn col) => localRecipe.PawnSatisfiesSkillRequirements(col)))
						{
							CreateNoPawnsWithSkillDialog(localRecipe);
						}
						SelTable.billStack.AddBill(localRecipe);
					}));
				}
				Find.LayerStack.Add(new Layer_FloatMenu(list));
			}
		}
		Rect outRect = new Rect(0f, 35f, innerRect.width, innerRect.height - 35f);
		Rect viewRect = new Rect(0f, 0f, outRect.width - 16f, viewHeight);
		scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, viewRect);
		float num = 0f;
		for (int i = 0; i < SelTable.billStack.Count; i++)
		{
			Bill bill = SelTable.billStack[i];
			Rect rect = new Rect(2f, num, viewRect.width - 4f, 55f);
			DrawBillInterface(rect, bill);
			num += 58f;
		}
		if (Event.current.type == EventType.Layout)
		{
			viewHeight = num + 60f;
		}
		Widgets.EndScrollView();
		GUI.EndGroup();
	}

	private void CreateNoPawnsWithSkillDialog(RecipeDef recipe)
	{
		string text = "RecipeRequiresSkills".Translate(recipe.label);
		text += "\n\n";
		text += recipe.MinSkillString;
		Find.LayerStack.Add(Dialog_NodeTree.SimpleNotifyDialog(text));
	}

	public override void TabUpdate()
	{
		if (mouseoverBill != null)
		{
			mouseoverBill.TryDrawIngredientSearchRadiusOnMap(SelTable.Position);
			mouseoverBill = null;
		}
	}

	private void DrawBillInterface(Rect rect, Bill bill)
	{
		if (rect.Contains(Event.current.mousePosition))
		{
			mouseoverBill = bill;
		}
		Color color = Color.white;
		if (!bill.ShouldDoNow())
		{
			color = new Color(1f, 0.7f, 0.7f, 0.7f);
		}
		GUI.color = color;
		Widgets.DrawMenuSection(rect);
		Rect innerRect = rect.GetInnerRect(3f);
		GUI.BeginGroup(innerRect);
		Rect butRect = new Rect(0f, 0f, 24f, 24f);
		if (SelTable.billStack.IndexOf(bill) > 0 && Widgets.ImageButton(butRect, ButtonTex.ReorderUp, color))
		{
			SelTable.billStack.Reorder(bill, -1);
			SoundDef.Named("TickHigh").PlayOneShotOnCamera();
		}
		if (SelTable.billStack.IndexOf(bill) < SelTable.billStack.Count - 1)
		{
			Rect butRect2 = new Rect(0f, 24f, 24f, 24f);
			if (Widgets.ImageButton(butRect2, ButtonTex.ReorderDown, color))
			{
				SelTable.billStack.Reorder(bill, 1);
				SoundDef.Named("TickLow").PlayOneShotOnCamera();
			}
		}
		Rect rect2 = new Rect(28f, 0f, 99999f, 25f);
		Widgets.Label(rect2, bill.recipe.label);
		Rect rect3 = new Rect(28f, 25f, 99999f, 30f);
		GUI.color = new Color(1f, 1f, 1f, 0.65f);
		Widgets.Label(rect3, bill.RepeatInfoText);
		GUI.color = color;
		Rect rect4 = new Rect(innerRect.width - 24f, 0f, 24f, 24f);
		if (Widgets.ImageButton(rect4, ButtonTex.DeleteX, color))
		{
			SelTable.billStack.Delete(bill);
		}
		Rect butRect3 = new Rect(rect4);
		butRect3.x -= butRect3.width + 4f;
		if (Widgets.ImageButton(butRect3, ButtonTex.Suspend, color))
		{
			bill.suspended = !bill.suspended;
		}
		Rect rect5 = new Rect(innerRect.width - 100f, innerRect.height - 24f, 100f, 24f);
		if (Widgets.TextButton(rect5, "BillConfig".Translate(), drawBackground: true, doMouseoverSound: false, color))
		{
			Find.LayerStack.Add(new Dialog_BillConfig(bill, SelTable));
		}
		WidgetRow widgetRow = new WidgetRow(rect5.x, rect5.y, UIDirection.Left);
		if (widgetRow.DoIconButton(ButtonTex.Infinity))
		{
			bill.repeatMode = BillRepeatMode.Forever;
			SoundDef.Named("TickHigh").PlayOneShotOnCamera();
		}
		if (widgetRow.DoIconButton(ButtonTex.Plus))
		{
			if (bill.repeatMode == BillRepeatMode.Forever)
			{
				bill.repeatMode = BillRepeatMode.RepeatCount;
				bill.repeatCount = 1;
			}
			if (bill.repeatMode == BillRepeatMode.TargetCount)
			{
				bill.targetCount++;
			}
			if (bill.repeatMode == BillRepeatMode.RepeatCount)
			{
				bill.repeatCount++;
			}
			SoundDef.Named("TickHigh").PlayOneShotOnCamera();
		}
		if (widgetRow.DoIconButton(ButtonTex.Minus))
		{
			if (bill.repeatMode == BillRepeatMode.Forever)
			{
				bill.repeatMode = BillRepeatMode.RepeatCount;
				bill.repeatCount = 1;
			}
			if (bill.repeatMode == BillRepeatMode.TargetCount)
			{
				bill.targetCount = Mathf.Max(1, bill.targetCount - 1);
			}
			if (bill.repeatMode == BillRepeatMode.RepeatCount)
			{
				bill.repeatCount = Mathf.Max(1, bill.repeatCount - 1);
			}
			SoundDef.Named("TickLow").PlayOneShotOnCamera();
		}
		GUI.EndGroup();
		if (bill.suspended)
		{
			Text.Font = GameFont.Medium;
			Text.Alignment = TextAnchor.MiddleCenter;
			Rect rect6 = new Rect(rect.x + rect.width / 2f - 70f, rect.y + rect.height / 2f - 20f, 140f, 40f);
			GUI.DrawTexture(rect6, GenUI.GrayTextBG);
			Widgets.Label(rect6, "SuspendedCaps".Translate());
			Text.Alignment = TextAnchor.UpperLeft;
			Text.Font = GameFont.Small;
		}
	}
}
