using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class ITab_Storage : ITab
{
	private const float TopAreaHeight = 35f;

	private Vector2 scrollPosition = default(Vector2);

	private static readonly Vector2 WinSize = new Vector2(300f, 480f);

	public ITab_Storage()
	{
		size = WinSize;
		labelKey = "TabStorage";
		tutorHighlightTag = "TabStorage";
	}

	protected override void FillTab()
	{
		KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.StorageTab, KnowledgeAmount.GuiFrame);
		Find.ConceptTracker.TeachOpportunity(ConceptDefOf.StorageTabCategories, OpportunityType.GuiFrame);
		Find.ConceptTracker.TeachOpportunity(ConceptDefOf.StoragePriority, OpportunityType.GuiFrame);
		StorageSettings settings = ((SlotGroupParent)Find.Selector.Selected.First()).GetStoreSettings();
		Vector2 winSize = WinSize;
		float x = winSize.x;
		Vector2 winSize2 = WinSize;
		Rect innerRect = new Rect(0f, 0f, x, winSize2.y).GetInnerRect(10f);
		GUI.BeginGroup(innerRect);
		Text.Font = GameFont.Small;
		Rect rect = new Rect(0f, 0f, 150f, 29f);
		Widgets.Label(rect, "Priority".Translate() + ": ");
		Rect rect2 = new Rect(100f, 0f, 130f, 29f);
		if (Widgets.TextButton(rect2, settings.priority.Label()))
		{
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			foreach (int value in Enum.GetValues(typeof(StoragePriority)))
			{
				if (value != 0)
				{
					StoragePriority localPr = (StoragePriority)value;
					list.Add(new FloatMenuOption(localPr.Label(), delegate
					{
						settings.priority = localPr;
						KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.StoragePriority, KnowledgeAmount.Total);
					}));
				}
			}
			Find.LayerStack.Add(new Layer_FloatMenu(list));
		}
		TutorUIHighlighter.HighlightOpportunity("StoragePriority", rect2);
		ThingFilter parentAllowances = null;
		if (settings.owner.GetParentStoreSettings() != null)
		{
			parentAllowances = settings.owner.GetParentStoreSettings().allowances;
		}
		Rect rect3 = new Rect(0f, 35f, innerRect.width, innerRect.height - 35f);
		ThingFilterGui.DoThingFilterConfigWindow(rect3, ref scrollPosition, settings.allowances, parentAllowances);
		GUI.EndGroup();
	}
}
