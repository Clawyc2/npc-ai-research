using System;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace VerseBase;

public abstract class Root : MonoBehaviour
{
	private static bool globalInitDone;

	public SoundRoot soundRoot;

	public RealTime realTime;

	public UIRoot uiRoot;

	public virtual void Start()
	{
		if (!globalInitDone)
		{
			VersionControl.LogVersionNumber();
			Application.targetFrameRate = 60;
			Prefs.Init();
			globalInitDone = true;
		}
		if (!PlayDataLoader.loaded)
		{
			PlayDataLoader.LoadAllPlayData();
		}
		Find.ResetBaseReferences();
		realTime = new RealTime();
		soundRoot = new SoundRoot();
		if (Application.loadedLevelName == "Gameplay")
		{
			uiRoot = new UIMapRoot();
		}
		else if (Application.loadedLevelName == "Entry")
		{
			uiRoot = new UIEntryRoot();
		}
	}

	protected virtual void Update()
	{
		try
		{
			uiRoot.UIRootUpdate();
			if (Time.frameCount == 3)
			{
				Prefs.Apply();
			}
			LongEventHandler.LongEventsUpdate();
			soundRoot.Update();
		}
		catch (Exception e)
		{
			Log.Notify_Exception(e);
			throw;
		}
	}

	protected virtual void OnGUI()
	{
		try
		{
			uiRoot.UIRootOnGUI();
		}
		catch (Exception e)
		{
			Log.Notify_Exception(e);
			throw;
		}
	}
}
