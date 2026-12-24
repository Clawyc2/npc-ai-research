using System;
using UnityEngine;
using Verse;

namespace RimWorld;

public class ITab_Pawn_Prisoner : ITab
{
	private const float CheckboxInterval = 30f;

	private const float CheckboxMargin = 50f;

	public override bool IsVisible => base.SelPawn.IsPrisonerOfColony;

	public ITab_Pawn_Prisoner()
	{
		size = new Vector2(300f, 450f);
		labelKey = "TabPrisoner";
		tutorHighlightTag = "TabPrisoner";
	}

	protected override void FillTab()
	{
		KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.PrisonerTab, KnowledgeAmount.GuiFrame);
		Text.Font = GameFont.Small;
		Rect rect = new Rect(0f, 0f, size.x, size.y);
		Rect innerRect = rect.GetInnerRect(10f);
		GUI.BeginGroup(innerRect);
		Rect rect2 = new Rect(0f, 0f, innerRect.width, 35f);
		Widgets.Label(rect2, "RecruitmentDifficulty".Translate() + ": " + base.SelPawn.kindDef.recruitDifficulty.ToString("##0"));
		Rect rect3 = new Rect(50f, rect2.yMax, innerRect.width - 100f, 30f);
		Widgets.LabelCheckbox(rect3, "PrisonerGetsFood".Translate(), ref base.SelPawn.prisoner.getsFood);
		rect3.y += 30f;
		Widgets.LabelCheckbox(rect3, "ShouldTryToRecruit".Translate(), ref base.SelPawn.prisoner.tryRecruit);
		rect3.y += 30f;
		Widgets.LabelCheckbox(rect3, "DoctorsCare".Translate(), ref base.SelPawn.prisoner.doctorsCare);
		if (!base.SelPawn.prisoner.doctorsCare)
		{
			base.SelPawn.prisoner.getsMedicine = false;
		}
		rect3.y += 30f;
		Widgets.LabelCheckbox(rect3, "PrisonerGetsMedicine".Translate(), ref base.SelPawn.prisoner.getsMedicine, !base.SelPawn.prisoner.doctorsCare);
		float num = rect3.y + 30f;
		Rect rect4 = new Rect(0f, num, innerRect.width, innerRect.height - num);
		Widgets.DrawMenuSection(rect4);
		Rect innerRect2 = rect4.GetInnerRect(10f);
		GUI.BeginGroup(innerRect2);
		Rect screenRect = new Rect(0f, 0f, innerRect2.width, 30f);
		foreach (int value in Enum.GetValues(typeof(PrisonerInteractionMode)))
		{
			if (Widgets.LabelRadioButton(screenRect, LabelOf((PrisonerInteractionMode)value), base.SelPawn.prisoner.interactionMode == (PrisonerInteractionMode)value))
			{
				base.SelPawn.prisoner.interactionMode = (PrisonerInteractionMode)value;
			}
			screenRect.y += 28f;
		}
		GUI.EndGroup();
		GUI.EndGroup();
	}

	private string LabelOf(PrisonerInteractionMode mode)
	{
		return mode switch
		{
			PrisonerInteractionMode.NoInteraction => "PrisonerNoInteraction".Translate(), 
			PrisonerInteractionMode.FriendlyChat => "PrisonerFriendlyChat".Translate(), 
			PrisonerInteractionMode.Execution => "PrisonerExecution".Translate(), 
			_ => "Mode needs label", 
		};
	}
}
