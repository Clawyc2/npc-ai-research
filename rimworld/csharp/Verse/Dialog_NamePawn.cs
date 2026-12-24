using UnityEngine;

namespace Verse;

public class Dialog_NamePawn : Layer
{
	private const int MaxNameLength = 16;

	private Pawn pawn;

	private string curName;

	private string previousName;

	public Dialog_NamePawn(Pawn pawn)
	{
		this.pawn = pawn;
		curName = pawn.Name.nick;
		previousName = curName;
		SetCentered(500f, 175f);
		category = LayerCategory.GameDialog;
		forcePause = true;
		absorbAllInput = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Medium;
		pawn.Name.nick = curName;
		Widgets.Label(new Rect(15f, 15f, 500f, 50f), pawn.Name.ToString());
		pawn.Name.nick = previousName;
		Text.Font = GameFont.Small;
		string text = Widgets.TextField(new Rect(15f, 50f, inRect.width / 2f - 20f, 35f), curName);
		if (text.Length < 16)
		{
			curName = text;
		}
		if (Widgets.TextButton(new Rect(inRect.width / 2f + 20f, inRect.height - 35f, inRect.width / 2f - 20f, 35f), "OK") || (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return))
		{
			if (curName.Length < 1)
			{
				curName = pawn.Name.first;
			}
			pawn.Name.nick = curName;
			Find.UIRoot.layers.Remove(this);
			Messages.Message("PawnGainsName".Translate(curName), MessageSound.Benefit);
		}
	}
}
