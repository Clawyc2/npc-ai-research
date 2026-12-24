using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class ITab_Growing : ITab
{
	private const float TopAreaHeight = 35f;

	private static readonly Vector2 WinSize = new Vector2(300f, 200f);

	public ITab_Growing()
	{
		size = WinSize;
		labelKey = "TabGrowing";
	}

	protected override void FillTab()
	{
		Text.Font = GameFont.Small;
		PlantToGrowSettable grower = (PlantToGrowSettable)Find.Selector.Selected.First();
		Vector2 winSize = WinSize;
		float x = winSize.x;
		Vector2 winSize2 = WinSize;
		Rect innerRect = new Rect(0f, 0f, x, winSize2.y).GetInnerRect(10f);
		GUI.BeginGroup(innerRect);
		Rect rect = new Rect(0f, 0f, 150f, 29f);
		Widgets.Label(rect, "PlantVerb".Translate() + ": ");
		Rect rect2 = new Rect(100f, 0f, 130f, 29f);
		if (Widgets.TextButton(rect2, grower.GetPlantDefToGrow().label))
		{
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			foreach (ThingDef item in DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.category == EntityCategory.Plant))
			{
				if (Find.Selector.SelectedZone != null)
				{
					if (!item.plant.sowableGround)
					{
						continue;
					}
				}
				else if (!item.plant.sowableHydroponic)
				{
					continue;
				}
				ThingDef localPlantDef = item;
				list.Add(new FloatMenuOption(item.label, delegate
				{
					grower.SetPlantDefToGrow(localPlantDef);
				}));
			}
			Find.LayerStack.Add(new Layer_FloatMenu(list));
		}
		TutorUIHighlighter.HighlightOpportunity("GrowingZoneSetPlant", rect2);
		GUI.EndGroup();
	}
}
