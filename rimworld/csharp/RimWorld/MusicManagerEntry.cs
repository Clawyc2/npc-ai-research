using UnityEngine;
using Verse;

namespace RimWorld;

public class MusicManagerEntry
{
	private static AudioSource audioSource;

	private static SongDef songDef;

	private static float CurVolume => Prefs.VolumeMusic * songDef.volume;

	public static void MusicManagerEntryUpdate()
	{
		if (audioSource == null || !audioSource.isPlaying)
		{
			StartPlaying();
		}
		audioSource.volume = CurVolume;
	}

	private static void StartPlaying()
	{
		GameObject gameObject = new GameObject("MusicAudioSourceDummy");
		gameObject.transform.parent = Camera.main.transform;
		audioSource = gameObject.AddComponent<AudioSource>();
		audioSource.bypassEffects = true;
		audioSource.bypassListenerEffects = true;
		audioSource.bypassReverbZones = true;
		audioSource.priority = 0;
		songDef = DefDatabase<SongDef>.GetNamed("EntrySong");
		audioSource.clip = songDef.clip;
		audioSource.volume = CurVolume;
		audioSource.loop = true;
		audioSource.Play();
	}
}
