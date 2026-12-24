using System;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public static class TradeSliders
{
	private const int DragTimeGrowMinimumOffset = 300;

	public static ThingDef dragDef;

	public static int dragBaseAmount;

	public static bool dragLimitWarningGiven = false;

	private static Sustainer dragSustainer;

	private static float lastDragRealTime = -10000f;

	private static readonly SoundDef DragStartSound = SoundDefOf.TickHigh;

	private static readonly SoundDef DragProgressClip = SoundDef.Named("Drag_TradeSlider");

	private static readonly SoundDef DragEndSound = SoundDefOf.TickLow;

	public static void TradeSliderDraggingUpdate(float mouseOffX)
	{
		int num = dragBaseAmount;
		if (Math.Abs(mouseOffX) > 300f)
		{
			if (mouseOffX > 0f)
			{
				dragBaseAmount--;
			}
			else
			{
				dragBaseAmount++;
			}
		}
		int num2 = dragBaseAmount - (int)(mouseOffX / 4f);
		int num3 = TradeSession.curDeal.AmountPlayerBuying(dragDef);
		AcceptanceReport acceptanceReport = null;
		while (num3 != num2)
		{
			if (num2 > num3)
			{
				acceptanceReport = TradeSession.curDeal.TryIncrementAmount(dragDef);
			}
			if (num2 < num3)
			{
				acceptanceReport = TradeSession.curDeal.TryDecrementAmount(dragDef);
			}
			if (!acceptanceReport.accepted)
			{
				if (!dragLimitWarningGiven)
				{
					Messages.Message(acceptanceReport.reasonText, MessageSound.Reject);
					dragLimitWarningGiven = true;
				}
				dragBaseAmount = num;
				break;
			}
			num3 = ((num2 <= num3) ? (num3 - 1) : (num3 + 1));
			dragLimitWarningGiven = false;
		}
		if (acceptanceReport.accepted)
		{
			if (dragSustainer == null)
			{
				DragStartSound.PlayOneShotOnCamera();
				SoundInfo info = SoundInfo.OnCamera(MaintenanceType.PerFrame);
				dragSustainer = DragProgressClip.TrySpawnSustainer(info);
			}
			else
			{
				float num4 = 0f - mouseOffX;
				if (num4 > 300f)
				{
					num4 = 300f;
				}
				if (num4 < -300f)
				{
					num4 = -300f;
				}
				dragSustainer.externalParams["DragX"] = num4;
			}
			lastDragRealTime = Time.realtimeSinceStartup;
		}
		if (dragSustainer != null)
		{
			dragSustainer.Maintain();
			dragSustainer.externalParams["TimeSinceDrag"] = Time.realtimeSinceStartup - lastDragRealTime;
		}
	}

	public static void TradeSliderDraggingCompleted(float mouseOffX)
	{
		dragSustainer = null;
		DragEndSound.PlayOneShotOnCamera();
	}
}
