using UnityEngine;
using Verse;

namespace RimWorld;

public class Dialog_PawnCard : Layer
{
	private Pawn pawn;

	public Dialog_PawnCard(Pawn pawn)
	{
		this.pawn = pawn;
		Vector2 centered = PawnCardUtility.PawnCardSize + new Vector2(17f, 17f) * 2f + new Vector2(0f, 60f);
		SetCentered(centered);
		category = LayerCategory.GameDialog;
		closeOnEscapeKey = true;
		doCloseButton = true;
		doCloseX = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		PawnCardUtility.DrawPawnCard(pawn);
	}
}
