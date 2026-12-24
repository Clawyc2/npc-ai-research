using System.Collections.Generic;
using UnityEngine;

namespace Verse.Sound;

public class AudioSourcePoolCamera
{
	private const int NumSourcesCamera = 16;

	public GameObject cameraSourcesContainer;

	private List<AudioSource> sourcesCamera = new List<AudioSource>();

	public AudioSourcePoolCamera()
	{
		cameraSourcesContainer = new GameObject("OneShotSourcesCameraContainer");
		cameraSourcesContainer.transform.parent = Find.AudioListenerDummy.transform;
		cameraSourcesContainer.transform.localPosition = Vector3.zero;
		for (int i = 0; i < 16; i++)
		{
			GameObject gameObject = new GameObject("OneShotSourceCamera_" + i);
			gameObject.transform.parent = cameraSourcesContainer.transform;
			gameObject.transform.localPosition = Vector3.zero;
			AudioSource audioSource = AudioSourceMaker.NewAudioSourceOn(gameObject);
			audioSource.bypassReverbZones = true;
			sourcesCamera.Add(audioSource);
		}
	}

	public AudioSource GetSourceCamera()
	{
		for (int i = 0; i < sourcesCamera.Count; i++)
		{
			AudioSource audioSource = sourcesCamera[i];
			if (!audioSource.isPlaying)
			{
				audioSource.clip = null;
				SoundFilterUtility.DisableAllFiltersOn(audioSource);
				return audioSource;
			}
		}
		return null;
	}
}
