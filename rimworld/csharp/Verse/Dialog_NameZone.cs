using UnityEngine;

namespace Verse;

public class Dialog_NameZone : Layer
{
	private const int MaxNameLength = 28;

	private Zone zone;

	private string curName;

	public Dialog_NameZone(Zone zone)
	{
		this.zone = zone;
		curName = zone.zoneName;
		SetCentered(500f, 175f);
		category = LayerCategory.GameDialog;
		forcePause = true;
		absorbAllInput = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Small;
		string text = Widgets.TextField(new Rect(15f, 15f, inRect.width / 2f - 20f, 35f), curName);
		if (text.Length < 28)
		{
			curName = text;
		}
		if (Widgets.TextButton(new Rect(inRect.width / 2f + 20f, inRect.height - 35f, inRect.width / 2f - 20f, 35f), "OK") || (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Return))
		{
			if (curName.Length < 1)
			{
				Messages.Message("ZoneNameInvalid".Translate(), MessageSound.Reject);
				return;
			}
			zone.zoneName = curName;
			Find.UIRoot.layers.Remove(this);
			Messages.Message("ZoneGainsName".Translate(curName), MessageSound.Benefit);
		}
	}
}
