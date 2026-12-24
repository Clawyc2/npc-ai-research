using UnityEngine;

namespace Verse;

public abstract class FeedbackItem
{
	protected Vector2 FloatPerSecond = new Vector2(20f, -20f);

	public float TimeLeft = 2f;

	protected Vector2 CurScreenPos;

	public FeedbackItem(Vector2 ScreenPos)
	{
		CurScreenPos = ScreenPos;
		CurScreenPos.y -= 15f;
	}

	public void Update()
	{
		TimeLeft -= Time.deltaTime;
		CurScreenPos += FloatPerSecond * Time.deltaTime;
	}

	public abstract void FeedbackOnGUI();

	protected void DrawFloatingText(string str, Color TextColor)
	{
		Text.Alignment = TextAnchor.UpperCenter;
		Text.Font = GameFont.Small;
		float x = Text.CalcSize(str).x;
		Rect rect = new Rect(CurScreenPos.x - x / 2f, CurScreenPos.y, x, 14f);
		GUI.DrawTexture(rect, GenUI.GrayTextBG);
		rect.y -= 2f;
		rect.height += 100f;
		GUI.color = TextColor;
		Widgets.Label(rect, str);
		GUI.color = Color.white;
		Text.Alignment = TextAnchor.UpperLeft;
	}
}
