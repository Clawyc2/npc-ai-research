using UnityEngine;

namespace Verse;

public class TextMote : MoteThrown
{
	public string text;

	public Color textColor = Color.white;

	public override void Draw()
	{
	}

	public override void DrawGUIOverlay()
	{
		float a = 1f - (base.MoteAge - (float)def.mote.ticksBeforeStartFadeout) / (float)def.mote.fadeoutDuration;
		GenWorldUI.DrawText(textColor: new Color(textColor.r, textColor.g, textColor.b, a), worldPos: new Vector2(exactPosition.x, exactPosition.z), text: text);
	}
}
