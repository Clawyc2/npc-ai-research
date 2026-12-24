using UnityEngine;
using Verse;

namespace RimWorld;

public class Dialog_AssignBedOwner : Layer
{
	private const float EntryHeight = 35f;

	private Building_Bed bed;

	private Vector2 scrollPosition;

	public Dialog_AssignBedOwner(Building_Bed bed)
	{
		this.bed = bed;
		SetCentered(620f, 500f);
		category = LayerCategory.GameDialog;
		closeOnEscapeKey = true;
		doCloseButton = true;
		doCloseX = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Small;
		Rect outRect = new Rect(inRect);
		outRect.yMin += 20f;
		outRect.yMax -= 40f;
		Rect viewRect = new Rect(0f, 0f, inRect.width - 16f, (float)Find.ListerPawns.FreeColonistsCount * 35f + 100f);
		scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, viewRect);
		float num = 0f;
		foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
		{
			Rect rect = new Rect(0f, num, viewRect.width * 0.6f, 32f);
			Widgets.Label(rect, freeColonist.Label);
			rect.x = rect.xMax;
			rect.width = viewRect.width * 0.4f;
			if (Widgets.TextButton(rect, "BedAssign".Translate()))
			{
				freeColonist.ownership.UnclaimBed();
				freeColonist.ownership.ClaimBed(bed);
				Close();
				return;
			}
			num += 35f;
		}
		Widgets.EndScrollView();
	}
}
