using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public class DialogButtons
{
	private class DialogButtonHook
	{
		public Type dialogType;

		private Action action;

		public string label;

		public string tipString;

		public string tutorHighlightTag;

		public DialogButtonHook(Type dialogType, string label, string tipString, string tutorHighlightTag = null)
		{
			this.dialogType = dialogType;
			this.label = label;
			this.tipString = tipString;
			this.tutorHighlightTag = tutorHighlightTag;
		}

		public DialogButtonHook(Action action, string label, string tipString, string tutorHighlightTag = null)
		{
			this.action = action;
			this.label = label;
			this.tipString = tipString;
			this.tutorHighlightTag = tutorHighlightTag;
		}

		public void Activated()
		{
			if (dialogType != null)
			{
				Find.LayerStack.Add((Layer)Activator.CreateInstance(dialogType));
			}
			if (action != null)
			{
				action();
			}
		}
	}

	private const float ButSpacing = 5f;

	private const float butMargin = 8f;

	private readonly List<DialogButtonHook> hooks;

	public DialogButtons()
	{
		hooks = new List<DialogButtonHook>();
		Action action = delegate
		{
			KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.WorkOverview, KnowledgeAmount.Total);
			Find.LayerStack.Add(new Dialog_Overview());
		};
		hooks.Add(new DialogButtonHook(action, "Overview".Translate(), "OverviewTip".Translate(), "ButtonOverview"));
		hooks.Add(new DialogButtonHook(typeof(Dialog_Research), "Research".Translate(), "ResearchTip".Translate()));
		Action action2 = delegate
		{
			KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.Wiki, KnowledgeAmount.Total);
			Application.OpenURL("http://rimworldwiki.com");
		};
		hooks.Add(new DialogButtonHook(action2, "Wiki".Translate(), "WikiTip".Translate(), "ButtonWiki"));
		hooks.Add(new DialogButtonHook(typeof(Page_MainMenu), "Menu".Translate(), "MenuTip".Translate()));
	}

	public void DialogButtonsOnGUI(Rect rect)
	{
		Widgets.DrawShadowAround(rect);
		Widgets.DrawMenuSection(rect);
		Rect innerRect = rect.GetInnerRect(8f);
		GUI.BeginGroup(innerRect);
		float num = (innerRect.height + 5f) / (float)hooks.Count;
		num -= 5f;
		float num2 = 0f;
		for (int i = 0; i < hooks.Count; i++)
		{
			DialogButtonHook dialogButtonHook = hooks[i];
			Rect rect2 = new Rect(0f, num2, innerRect.width, num);
			if (WidgetsSpecial.IconButton(barPercent: (dialogButtonHook.dialogType != typeof(Dialog_Research) || Find.ResearchManager.currentProj == null) ? 0f : Find.ResearchManager.currentProj.PercentComplete, butRect: rect2, label: dialogButtonHook.label, icon: null))
			{
				dialogButtonHook.Activated();
			}
			if (!dialogButtonHook.tutorHighlightTag.NullOrEmpty())
			{
				TutorUIHighlighter.HighlightOpportunity(dialogButtonHook.tutorHighlightTag, rect2);
			}
			TooltipHandler.TipRegion(rect2, dialogButtonHook.tipString);
			num2 += num + 5f;
		}
		GUI.EndGroup();
	}
}
