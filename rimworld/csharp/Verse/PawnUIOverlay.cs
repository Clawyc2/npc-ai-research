using UnityEngine;
using VerseBase;

namespace Verse;

public class PawnUIOverlay
{
	private const float PawnLabelOffsetY = -0.6f;

	private const int PawnStatBarWidth = 32;

	private const float ActivityIconSize = 13f;

	private const float ActivityIconOffsetY = 12f;

	private const float NameUnderlineDist = 11f;

	private const float MinNameWidth = 20f;

	private Pawn pawn;

	public static readonly Texture2D HealthTex = MaterialMaker.NewSolidColorTexture(new Color(1f, 0f, 0f, 0.25f));

	public PawnUIOverlay(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public void DrawPawnGUIOverlay()
	{
		if (!pawn.SpawnedInWorld || Find.FogGrid.IsFogged(pawn.Position) || !pawn.RaceProps.hasStory)
		{
			return;
		}
		Vector3 vector = GenWorldUI.LabelDrawPosFor(pawn, -0.6f);
		float y = vector.y;
		if (ShouldDrawOverlayOnMap(pawn))
		{
			Text.Font = GameFont.Tiny;
			float num = Text.CalcSize(pawn.Nickname).x;
			if (num < 20f)
			{
				num = 20f;
			}
			Rect rect = new Rect(vector.x - num / 2f - 4f, vector.y, num + 8f, 12f);
			GUI.DrawTexture(rect, GenUI.GrayTextBG);
			if (pawn.healthTracker.Health < pawn.healthTracker.MaxHealth)
			{
				Rect innerRect = rect.GetInnerRect(1f);
				Widgets.FillableBar(innerRect, (float)pawn.healthTracker.Health / (float)pawn.healthTracker.MaxHealth, HealthTex, doBlackBorder: false, BaseContent.ClearTex);
			}
			GUI.color = PawnNameColorUtility.PawnNameColorOf(pawn);
			Text.Alignment = TextAnchor.UpperCenter;
			Widgets.Label(new Rect(vector.x - num / 2f, vector.y - 2f, num, 999f), pawn.Nickname);
			if (pawn.playerController != null && pawn.playerController.Drafted)
			{
				GenUI.DrawLineHorizontal(new Vector2(vector.x - num / 2f, vector.y + 11f), num);
			}
			GUI.color = Color.white;
			Text.Alignment = TextAnchor.UpperLeft;
			y += 12f;
		}
	}

	private static bool ShouldDrawOverlayOnMap(Pawn p)
	{
		return true;
	}
}
