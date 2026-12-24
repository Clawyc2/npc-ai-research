using System;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public static class TimeControls
{
	public static readonly Vector2 TimeButSize = new Vector2(32f, 24f);

	private static readonly SoundDef[] SpeedSounds = new SoundDef[5]
	{
		SoundDef.Named("ClockStop"),
		SoundDef.Named("ClockNormal"),
		SoundDef.Named("ClockFast"),
		SoundDef.Named("ClockSuperfast"),
		SoundDef.Named("ClockSuperfast")
	};

	private static readonly Texture2D[] SpeedButtonTextures = new Texture2D[5]
	{
		ContentFinder<Texture2D>.Get("UI/TimeControls/TimeSpeedButton_Pause"),
		ContentFinder<Texture2D>.Get("UI/TimeControls/TimeSpeedButton_Normal"),
		ContentFinder<Texture2D>.Get("UI/TimeControls/TimeSpeedButton_Fast"),
		ContentFinder<Texture2D>.Get("UI/TimeControls/TimeSpeedButton_Superfast"),
		ContentFinder<Texture2D>.Get("UI/TimeControls/TimeSpeedButton_Superfast")
	};

	private static readonly TimeSpeed[] CachedTimeSpeedValues = (TimeSpeed[])Enum.GetValues(typeof(TimeSpeed));

	private static void PlaySoundOf(TimeSpeed speed)
	{
		SpeedSounds[(int)speed].PlayOneShotOnCamera();
	}

	public static void DoTimeControlsGUI(Rect timerRect)
	{
		TickManager tickManager = Find.TickManager;
		GUI.BeginGroup(timerRect);
		Vector2 timeButSize = TimeButSize;
		float x = timeButSize.x;
		Vector2 timeButSize2 = TimeButSize;
		Rect rect = new Rect(0f, 0f, x, timeButSize2.y);
		for (int i = 0; i < CachedTimeSpeedValues.Length; i++)
		{
			TimeSpeed timeSpeed = CachedTimeSpeedValues[i];
			if (timeSpeed == TimeSpeed.Ultrafast)
			{
				continue;
			}
			if (Widgets.ImageButton(rect, SpeedButtonTextures[(int)timeSpeed]))
			{
				if (timeSpeed == TimeSpeed.Paused)
				{
					tickManager.TogglePaused();
				}
				else
				{
					tickManager.curTimeSpeed = timeSpeed;
				}
				PlaySoundOf(tickManager.curTimeSpeed);
				KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.TimeControls, KnowledgeAmount.SpecificInteraction);
			}
			if (tickManager.curTimeSpeed == timeSpeed)
			{
				GUI.DrawTexture(rect, GenUI.HighlightTex);
			}
			rect.x += rect.width;
		}
		if (Find.TickManager.slower.ForcedNormalSpeed)
		{
			GenUI.DrawLineHorizontal(new Vector2(timerRect.width / 2f, timerRect.height / 2f), timerRect.width * 0.45f);
		}
		GUI.EndGroup();
		GenUI.AbsorbClicksInRect(timerRect);
		TutorUIHighlighter.HighlightOpportunity("TimeControls", timerRect);
		if (Event.current.type != EventType.KeyDown)
		{
			return;
		}
		if (Event.current.keyCode == KeyBinds.togglePause)
		{
			KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.SpacePause, KnowledgeAmount.Total);
			Find.TickManager.TogglePaused();
			PlaySoundOf(Find.TickManager.curTimeSpeed);
			Event.current.Use();
		}
		if (Event.current.keyCode == KeyBinds.timeSpeedNormal)
		{
			Find.TickManager.curTimeSpeed = TimeSpeed.Normal;
			PlaySoundOf(Find.TickManager.curTimeSpeed);
			Event.current.Use();
		}
		if (Event.current.keyCode == KeyBinds.timeSpeedFast)
		{
			Find.TickManager.curTimeSpeed = TimeSpeed.Fast;
			PlaySoundOf(Find.TickManager.curTimeSpeed);
			Event.current.Use();
		}
		if (Event.current.keyCode == KeyBinds.timeSpeedSuperfast)
		{
			Find.TickManager.curTimeSpeed = TimeSpeed.Superfast;
			PlaySoundOf(Find.TickManager.curTimeSpeed);
			Event.current.Use();
		}
		if (Prefs.DevMode)
		{
			if (Event.current.keyCode == KeyBinds.timeSpeedUltrafast)
			{
				Find.TickManager.curTimeSpeed = TimeSpeed.Ultrafast;
				PlaySoundOf(Find.TickManager.curTimeSpeed);
				Event.current.Use();
			}
			if (Event.current.keyCode == KeyBinds.debugTickOnce && tickManager.curTimeSpeed == TimeSpeed.Paused)
			{
				tickManager.DoSingleTick();
				SpeedSounds[0].PlayOneShotOnCamera();
			}
		}
	}
}
