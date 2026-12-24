using UnityEngine;
using Verse;

namespace RimWorld;

public class Dialog_NameColony : Layer
{
	private Pawn suggestingPawn;

	private string curName = DefDatabase<NameMakerDef>.GetNamed("NamerColony").GetRandomName();

	public Dialog_NameColony()
	{
		suggestingPawn = Find.ListerPawns.FreeColonists.RandomElement();
		SetCentered(500f, 200f);
		category = LayerCategory.GameDialog;
		forcePause = true;
		absorbAllInput = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Small;
		Widgets.Label(new Rect(0f, 0f, inRect.width, inRect.height), "NameColonyMessage".Translate(suggestingPawn.Nickname));
		curName = Widgets.TextField(new Rect(0f, inRect.height - 35f, inRect.width / 2f - 20f, 35f), curName);
		if ((Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return) || Widgets.TextButton(new Rect(inRect.width / 2f + 20f, inRect.height - 35f, inRect.width / 2f - 20f, 35f), "OK".Translate()))
		{
			if (IsValidColonyName(curName))
			{
				Find.Map.info.fileName = curName;
				Find.ColonyInfo.ColonyName = curName;
				Find.UIRoot.layers.Remove(this);
				Messages.Message("ColonyGainsName".Translate(curName), MessageSound.Benefit);
			}
			else
			{
				Messages.Message("ColonyNameIsInvalid".Translate(), MessageSound.Reject);
			}
			Event.current.Use();
		}
	}

	private bool IsValidColonyName(string s)
	{
		if (s.Length == 0)
		{
			return false;
		}
		if (!GenText.IsValidFilename(s))
		{
			return false;
		}
		return true;
	}
}
