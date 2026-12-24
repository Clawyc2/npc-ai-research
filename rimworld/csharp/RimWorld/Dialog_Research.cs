using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.Sound;
using VerseBase;

namespace RimWorld;

public class Dialog_Research : Layer
{
	private const float LeftAreaWidth = 230f;

	private const int ModeSelectButHeight = 40;

	private const float ProjectTitleHeight = 50f;

	private const float ProjectTitleLeftMargin = 20f;

	private const int ProjectIntervalY = 34;

	protected ResearchProjectDef selectedProject;

	private bool showResearchedProjects;

	private Vector2 projectListScrollPosition = default(Vector2);

	private bool noBenchWarned;

	private static readonly Texture2D BarFillTex = MaterialMaker.NewSolidColorTexture(new Color(0.2f, 0.8f, 0.85f));

	private static readonly Texture2D BarBGTex = MaterialMaker.NewSolidColorTexture(new Color(0.1f, 0.1f, 0.1f));

	public Dialog_Research()
	{
		selectedProject = Find.ResearchManager.currentProj;
		SetCentered(800f, 700f);
		category = LayerCategory.GameDialog;
		doCloseX = true;
		closeOnEscapeKey = true;
		absorbAllInput = true;
		clearNonEditDialogs = true;
		forcePause = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		if (!noBenchWarned)
		{
			if (!Find.ListerBuildings.ColonistsHaveBuilding(EntityType.Building_ResearchBench))
			{
				Find.LayerStack.Add(new Dialog_Message("ResearchMenuWithoutBench".Translate()));
			}
			noBenchWarned = true;
		}
		Text.Font = GameFont.Medium;
		Text.Alignment = TextAnchor.UpperCenter;
		Widgets.Label(new Rect(0f, 0f, inRect.width, 300f), "Research".Translate());
		Text.Alignment = TextAnchor.UpperLeft;
		Text.Font = GameFont.Small;
		Rect rect = new Rect(0f, 75f, 230f, inRect.height - 75f);
		Widgets.DrawMenuSection(rect, drawTop: false);
		Rect innerRect = rect.GetInnerRect(10f);
		IEnumerable<ResearchProjectDef> enumerable = ((!showResearchedProjects) ? DefDatabase<ResearchProjectDef>.AllDefs.Where((ResearchProjectDef proj) => !proj.IsFinished && proj.PrereqsFulfilled) : DefDatabase<ResearchProjectDef>.AllDefs.Where((ResearchProjectDef proj) => proj.IsFinished && proj.PrereqsFulfilled));
		float height = 34 * enumerable.Count();
		Rect rect2 = new Rect(0f, 0f, innerRect.width - 16f, height);
		projectListScrollPosition = Widgets.BeginScrollView(innerRect, projectListScrollPosition, rect2);
		Rect innerRect2 = rect2.GetInnerRect(10f);
		innerRect2.height += 20f;
		GUI.BeginGroup(innerRect2);
		int num = 0;
		foreach (ResearchProjectDef item3 in enumerable)
		{
			Rect rect3 = new Rect(0f, num, innerRect2.width, 28f);
			if (selectedProject == item3)
			{
				GUI.DrawTexture(rect3, GenUI.HighlightTex);
			}
			Rect rect4 = new Rect(rect3);
			rect4.x += 6f;
			rect4.width -= 6f;
			if (Widgets.TextButton(rect4, item3.label, doMouseoverSound: true))
			{
				SoundDefOf.Click.PlayOneShotOnCamera();
				selectedProject = item3;
			}
			num += 34;
		}
		GUI.EndGroup();
		Widgets.EndScrollView();
		List<TabRecord> list = new List<TabRecord>();
		TabRecord item = new TabRecord("Researched".Translate(), delegate
		{
			showResearchedProjects = true;
		}, showResearchedProjects);
		list.Add(item);
		TabRecord item2 = new TabRecord("Unresearched".Translate(), delegate
		{
			showResearchedProjects = false;
		}, !showResearchedProjects);
		list.Add(item2);
		TabDrawer.DrawTabs(rect, list);
		Rect rect5 = new Rect(rect.x + rect.width + 10f, 45f, inRect.width - rect.width - 30f, inRect.height - 45f);
		Widgets.DrawMenuSection(rect5);
		Rect innerRect3 = rect5.GetInnerRect(20f);
		GUI.BeginGroup(innerRect3);
		if (selectedProject != null)
		{
			Text.Font = GameFont.Medium;
			GenUI.SetLabelAlign(TextAnchor.MiddleLeft);
			Rect rect6 = new Rect(20f, 0f, innerRect3.width - 20f, 50f);
			Widgets.Label(rect6, selectedProject.label);
			GenUI.ResetLabelAlign();
			Text.Font = GameFont.Small;
			Rect rect7 = new Rect(0f, 50f, innerRect3.width, innerRect3.height - 50f);
			Widgets.Label(rect7, selectedProject.description);
			Rect rect8 = new Rect(innerRect3.width / 2f - 50f, 300f, 100f, 50f);
			if (selectedProject.IsFinished)
			{
				Widgets.DrawMenuSection(rect8);
				Text.Alignment = TextAnchor.MiddleCenter;
				Widgets.Label(rect8, "Finished".Translate());
				Text.Alignment = TextAnchor.UpperLeft;
			}
			else if (selectedProject == Find.ResearchManager.currentProj)
			{
				Widgets.DrawMenuSection(rect8);
				Text.Alignment = TextAnchor.MiddleCenter;
				Widgets.Label(rect8, "InProgress".Translate());
				Text.Alignment = TextAnchor.UpperLeft;
			}
			else if (Widgets.TextButton(rect8, "Research".Translate()))
			{
				SoundDef.Named("ResearchStart").PlayOneShotOnCamera();
				Find.ResearchManager.currentProj = selectedProject;
			}
			Rect rect9 = new Rect(15f, 450f, innerRect3.width - 30f, 35f);
			Widgets.FillableBar(rect9, selectedProject.PercentComplete, BarFillTex, doBlackBorder: true, BarBGTex);
			Text.Alignment = TextAnchor.MiddleCenter;
			Widgets.Label(rect9, selectedProject.ProgressNumbersString);
			Text.Alignment = TextAnchor.UpperLeft;
		}
		GUI.EndGroup();
	}
}
