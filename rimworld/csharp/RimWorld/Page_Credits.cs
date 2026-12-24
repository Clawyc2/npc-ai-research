using UnityEngine;
using Verse;

namespace RimWorld;

public class Page_Credits : Layer
{
	private Vector2 scrollPosition = Vector2.zero;

	public Page_Credits()
	{
		SetCentered(900f, 700f);
		category = LayerCategory.GameDialog;
		doCloseButton = true;
		doCloseX = true;
		closeOnEscapeKey = true;
		absorbAllInput = true;
		forcePause = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		Rect outRect = new Rect(inRect);
		outRect.height -= 50f;
		string text = "FullCredits".Translate();
		float width = outRect.width - 16f;
		float height = Text.CalcHeight(text, width) + 200f;
		Rect rect = new Rect(0f, 0f, width, height);
		scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, rect);
		Text.Font = GameFont.Small;
		Widgets.Label(rect.AtZero(), text);
		Widgets.EndScrollView();
	}
}
