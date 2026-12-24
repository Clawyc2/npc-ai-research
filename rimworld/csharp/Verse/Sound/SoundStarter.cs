namespace Verse.Sound;

public static class SoundStarter
{
	public static void PlayOneShotOnCamera(this SoundDef soundDef)
	{
		soundDef?.PlayOneShot(SoundInfo.OnCamera());
	}

	public static void PlayOneShot(this SoundDef soundDef, SoundInfo info)
	{
		DebugSoundEventsLog.Notify_SoundEvent(soundDef, info);
		if (soundDef == null)
		{
			return;
		}
		if (soundDef.isUndefined)
		{
			if (Prefs.DevMode && Find.LayerStack.IsOpen(typeof(EditWindow_DefEditor)))
			{
				DefDatabase<SoundDef>.Clear();
				DefDatabase<SoundDef>.AddAllInMods();
				SoundDef soundDef2 = SoundDef.Named(soundDef.defName);
				if (!soundDef2.isUndefined)
				{
					soundDef2.PlayOneShot(info);
				}
			}
		}
		else if (soundDef.sustain)
		{
			Log.Error(string.Concat("Tried to play sustainer SoundDef ", soundDef, " as a one-shot sound."));
		}
		else if (SoundSlotManager.CanPlayNow(soundDef.slot))
		{
			for (int i = 0; i < soundDef.subSounds.Count; i++)
			{
				soundDef.subSounds[i].TryPlay(info);
			}
		}
	}

	public static Sustainer TrySpawnSustainer(this SoundDef soundDef, SoundInfo info)
	{
		DebugSoundEventsLog.Notify_SoundEvent(soundDef, info);
		if (soundDef == null)
		{
			return null;
		}
		if (soundDef.isUndefined)
		{
			if (Prefs.DevMode && Find.LayerStack.IsOpen(typeof(EditWindow_DefEditor)))
			{
				DefDatabase<SoundDef>.Clear();
				DefDatabase<SoundDef>.AddAllInMods();
				SoundDef soundDef2 = SoundDef.Named(soundDef.defName);
				if (!soundDef2.isUndefined)
				{
					return soundDef2.TrySpawnSustainer(info);
				}
			}
			return null;
		}
		if (!soundDef.sustain)
		{
			Log.Error(string.Concat("Tried to spawn a sustainer from non-sustainer sound ", soundDef, "."));
			return null;
		}
		if (!info.IsOnCamera && info.Maker.Thing != null && info.Maker.Thing.Destroyed)
		{
			return null;
		}
		if (!soundDef.sustainStartSound.NullOrEmpty())
		{
			SoundDef.Named(soundDef.sustainStartSound).PlayOneShot(info);
		}
		return new Sustainer(soundDef, info);
	}
}
