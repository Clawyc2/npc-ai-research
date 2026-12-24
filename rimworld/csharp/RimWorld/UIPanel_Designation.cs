using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class UIPanel_Designation : UIPanel
{
	public const float InfoRectHeight = 230f;

	public DesignationCategoryDef def;

	public Designator selectedDesignator;

	public DesignationDragger dragger = new DesignationDragger();

	public static Rect InfoRect => new Rect(0f, (float)(Screen.height - 35) - TabArchitect.winHeight - 230f, 200f, 230f);

	public UIPanel_Designation(DesignationCategoryDef def)
	{
		this.def = def;
	}

	public override void PanelClosing()
	{
		DeselectDesignator();
	}

	private void DeselectDesignator()
	{
		if (selectedDesignator != null)
		{
			selectedDesignator = null;
		}
	}

	private void SelectDesignator(Designator des)
	{
		DeselectDesignator();
		selectedDesignator = des;
	}

	public void DesignationPanelOnGUI()
	{
		if (selectedDesignator != null)
		{
			selectedDesignator.DesOptionOnGUI();
		}
		float startX = 210f;
		CommandGridDrawer.DrawCommandGrid(def.resolvedDesignators.Cast<Command>(), startX, out var mouseoverCom, out var clickedCom);
		if (clickedCom != null)
		{
			clickedCom.Activate();
			SelectDesignator((Designator)clickedCom);
		}
		if (mouseoverCom == null && selectedDesignator != null)
		{
			mouseoverCom = selectedDesignator;
		}
		DoInfoBox(InfoRect, (Designator)mouseoverCom);
		dragger.DraggerOnGUI();
	}

	public override void PanelUpdate()
	{
		dragger.DraggerUpdate();
		if (selectedDesignator != null)
		{
			selectedDesignator.DesignatorUpdate();
		}
	}

	protected void DoInfoBox(Rect infoRect, Designator designator)
	{
		Widgets.DrawWindow(infoRect);
		if (designator != null)
		{
			Rect innerRect = infoRect.GetInnerRect(7f);
			GUI.BeginGroup(innerRect);
			Rect rect = new Rect(10f, 10f, 999f, 999f);
			Text.Font = GameFont.Small;
			Widgets.Label(rect, designator.Label);
			float num = 33f;
			if (designator is Designator_Place designator_Place)
			{
				Text.Font = GameFont.Tiny;
				foreach (ThingAmount cost in designator_Place.entDefToPlace.costList)
				{
					GUI.DrawTexture(new Rect(0f, num, 20f, 20f), cost.thingDef.uiIcon);
					if (cost.thingDef.resourceReadoutPriority != 0 && Find.ResourceCounter.CountedAmount(cost.thingDef) < cost.count)
					{
						GUI.color = Color.red;
					}
					Widgets.Label(new Rect(26f, num + 2f, 50f, 100f), cost.count.ToString());
					GUI.color = Color.white;
					float width = innerRect.width - 60f;
					float num2 = Text.CalcHeight(cost.thingDef.label, width);
					Widgets.Label(new Rect(60f, num + 2f, width, num2), cost.thingDef.label);
					num += num2;
				}
				num += 6f;
				Widgets.InfoButton(0f, num, designator_Place.entDefToPlace);
				num += 24f;
				num += 6f;
			}
			Text.Font = GameFont.Small;
			Rect rect2 = new Rect(0f, num, innerRect.width, 999f);
			Widgets.Label(rect2, designator.Desc);
			GUI.EndGroup();
		}
		GenUI.AbsorbClicksInRect(infoRect.GetInnerRect(-8f));
	}
}
