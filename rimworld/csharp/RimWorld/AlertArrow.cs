using UnityEngine;
using Verse;

namespace RimWorld;

internal class AlertArrow
{
	private const float ArrowMoveTime = 1.5f;

	private const float ArrowMoveDist = 300f;

	private Alert alert;

	private float lastAlertStartTime = -9999f;

	private static readonly Texture2D ArrowText = ContentFinder<Texture2D>.Get("UI/Misc/AlertFlashArrow");

	private float ArrowSize => 21f;

	private float TimeSinceAppear => Time.time - lastAlertStartTime;

	public AlertArrow(Alert alert)
	{
		this.alert = alert;
	}

	public void DoAlertStartEffect()
	{
		if (Find.TickManager.tickCount < 100)
		{
			lastAlertStartTime = -999f;
		}
		else
		{
			lastAlertStartTime = Time.time;
		}
	}

	public void AlertArrowOnGUI(float attachX, float y)
	{
		if (alert.priority >= AlertPriority.Critical || !(TimeSinceAppear > 8f))
		{
			Color arrowColor = alert.ArrowColor;
			float left;
			if (TimeSinceAppear < 1.5f)
			{
				float num = (1f - (arrowColor.a = TimeSinceAppear / 1.5f)) * 300f;
				left = attachX - ArrowSize - num;
			}
			else
			{
				left = attachX - ArrowSize;
			}
			GUI.color = arrowColor;
			GUI.DrawTexture(new Rect(left, y, ArrowSize, ArrowSize), ArrowText);
			GUI.color = Color.white;
		}
	}
}
