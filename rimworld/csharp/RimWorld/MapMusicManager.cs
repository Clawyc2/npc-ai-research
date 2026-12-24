using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class MapMusicManager
{
	private enum MusicManagerState
	{
		Normal,
		Fadeout
	}

	private const int RepeatAvoidQueueSize = 5;

	private const float FadeoutDuration = 10f;

	private AudioSource audioSource;

	private MusicManagerState state;

	private float fadeoutFactor = 1f;

	private float nextSongStartTime = 12f;

	private SongDef lastStartedSong;

	private Queue<SongDef> recentSongs = new Queue<SongDef>();

	public bool disabled;

	private static readonly FloatRange SongIntervalRelax = new FloatRange(35f, 65f);

	private static readonly FloatRange SongIntervalTension = new FloatRange(2f, 5f);

	private float CurTime => Time.time;

	private bool DangerMusicMode => Find.StoryWatcher.watcherDanger.DangerRating == StoryDanger.High;

	private float CurVolume
	{
		get
		{
			if (lastStartedSong == null)
			{
				return Prefs.VolumeMusic;
			}
			return lastStartedSong.volume * Prefs.VolumeMusic * fadeoutFactor;
		}
	}

	public string DebugString
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("MusicManagerMap");
			stringBuilder.AppendLine("state: " + state);
			stringBuilder.AppendLine("lastStartedSong: " + lastStartedSong);
			stringBuilder.AppendLine("fadeoutFactor: " + fadeoutFactor);
			stringBuilder.AppendLine("nextSongStartTime: " + nextSongStartTime);
			stringBuilder.AppendLine("CurTime: " + CurTime);
			stringBuilder.AppendLine("recentSongs: " + GenText.ToCommaList(recentSongs.Select((SongDef s) => s.defName)));
			stringBuilder.AppendLine("disabled: " + disabled);
			return stringBuilder.ToString();
		}
	}

	public MapMusicManager()
	{
		GameObject gameObject = new GameObject("MusicAudioSourceDummy");
		gameObject.transform.parent = Find.RootRoot.soundRoot.sourcePool.sourcePoolCamera.cameraSourcesContainer.transform;
		audioSource = gameObject.AddComponent<AudioSource>();
		audioSource.bypassEffects = true;
		audioSource.bypassListenerEffects = true;
		audioSource.bypassReverbZones = true;
		audioSource.priority = 0;
	}

	public void ForceSilenceFor(float time)
	{
		nextSongStartTime = CurTime + time;
	}

	public void MusicUpdate()
	{
		if (disabled)
		{
			return;
		}
		if (audioSource.isPlaying && ((DangerMusicMode && !lastStartedSong.tense) || (!DangerMusicMode && lastStartedSong.tense)))
		{
			state = MusicManagerState.Fadeout;
		}
		audioSource.volume = CurVolume;
		if (audioSource.isPlaying)
		{
			if (state == MusicManagerState.Fadeout)
			{
				fadeoutFactor -= Time.deltaTime / 10f;
				if (fadeoutFactor <= 0f)
				{
					audioSource.Stop();
					state = MusicManagerState.Normal;
					fadeoutFactor = 1f;
				}
			}
			return;
		}
		if (DangerMusicMode)
		{
			float num = nextSongStartTime;
			float curTime = CurTime;
			FloatRange songIntervalTension = SongIntervalTension;
			if (num > curTime + songIntervalTension.max)
			{
				nextSongStartTime = CurTime + SongIntervalTension.RandomInRange;
			}
		}
		if (nextSongStartTime < CurTime - 5f)
		{
			float num2 = ((!DangerMusicMode) ? SongIntervalRelax.RandomInRange : SongIntervalTension.RandomInRange);
			nextSongStartTime = CurTime + num2;
		}
		if (CurTime >= nextSongStartTime)
		{
			StartNewSong();
		}
	}

	private void StartNewSong()
	{
		lastStartedSong = GetSongToPlay();
		audioSource.clip = lastStartedSong.clip;
		audioSource.volume = CurVolume;
		audioSource.Play();
		recentSongs.Enqueue(lastStartedSong);
		while (recentSongs.Count > 5)
		{
			recentSongs.Dequeue();
		}
	}

	private SongDef GetSongToPlay()
	{
		List<SongDef> list = DefDatabase<SongDef>.AllDefs.Where((SongDef song) => AppropriateNow(song)).ToList();
		if (list.Count == 0)
		{
			Log.Error("No valid songs.");
			return DefDatabase<SongDef>.GetRandom();
		}
		int num = 0;
		SongDef songDef;
		while (true)
		{
			songDef = list.RandomListElement();
			if (!recentSongs.Contains(songDef))
			{
				break;
			}
			num++;
			if (num > 5)
			{
				recentSongs.Dequeue();
			}
		}
		return songDef;
	}

	private bool AppropriateNow(SongDef song)
	{
		if (!song.playOnMap)
		{
			return false;
		}
		if (DangerMusicMode)
		{
			if (!song.tense)
			{
				return false;
			}
		}
		else if (song.tense)
		{
			return false;
		}
		if (song.timeOfDay == TimeOfDay.Any)
		{
			return true;
		}
		if (song.timeOfDay == TimeOfDay.Night)
		{
			return GenDate.CurFullDayPercent < 0.2f || GenDate.CurFullDayPercent > 0.7f;
		}
		return GenDate.CurFullDayPercent > 0.2f && GenDate.CurFullDayPercent < 0.7f;
	}
}
