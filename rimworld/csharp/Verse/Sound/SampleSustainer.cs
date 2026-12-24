using UnityEngine;

namespace Verse.Sound;

public class SampleSustainer : Sample
{
	public SubSustainer subSustainer;

	public float scheduledEndTime;

	public bool resolvedSkipAttack;

	public override float ParentStartRealTime => subSustainer.creationRealTime;

	public override float ParentStartTick => subSustainer.creationTick;

	public override float ParentHashCode => subSustainer.GetHashCode();

	public override SoundParams ExternalParams => subSustainer.ExternalParams;

	protected override bool TestPlaying => subSustainer.Info.testPlay;

	private SampleSustainer(SubSoundDef def)
		: base(def)
	{
	}

	public static SampleSustainer TryMakeAndPlay(SubSustainer subSus, AudioClip clip, float scheduledEndTime)
	{
		SampleSustainer sampleSustainer = new SampleSustainer(subSus.subDef);
		sampleSustainer.subSustainer = subSus;
		sampleSustainer.scheduledEndTime = scheduledEndTime;
		GameObject gameObject = new GameObject("SampleSource_" + sampleSustainer.subDef.name + "_" + sampleSustainer.startRealTime);
		GameObject gameObject2 = ((!subSus.subDef.onCamera) ? subSus.parent.worldRootObject : Find.AudioListenerDummy);
		gameObject.transform.parent = gameObject2.transform;
		gameObject.transform.localPosition = Vector3.zero;
		sampleSustainer.source = AudioSourceMaker.NewAudioSourceOn(gameObject);
		if (sampleSustainer.source == null)
		{
			if (gameObject != null)
			{
				Object.Destroy(gameObject);
			}
			return null;
		}
		sampleSustainer.source.clip = clip;
		sampleSustainer.source.volume = sampleSustainer.resolvedVolume;
		sampleSustainer.source.pitch = sampleSustainer.resolvedPitch;
		sampleSustainer.source.minDistance = sampleSustainer.subDef.distRange.TrueMin;
		sampleSustainer.source.maxDistance = sampleSustainer.subDef.distRange.TrueMax;
		foreach (SoundFilter filter in sampleSustainer.subDef.filters)
		{
			filter.SetupOn(sampleSustainer.source);
		}
		if (sampleSustainer.subDef.sustainLoop)
		{
			sampleSustainer.source.loop = true;
		}
		sampleSustainer.UpdateSourceVolume();
		sampleSustainer.ApplyMappedParameters();
		sampleSustainer.source.Play();
		sampleSustainer.source.Play();
		return sampleSustainer;
	}

	public void UpdateSourceVolume()
	{
		float num = resolvedVolume * subSustainer.parent.scopeFader.inScopePercent * base.MappedVolumeMultiplier;
		if (base.AgeRealTime < subDef.sustainAttack)
		{
			if (resolvedSkipAttack || subDef.sustainAttack < 0.01f)
			{
				source.volume = num;
			}
			else
			{
				float f = base.AgeRealTime / subDef.sustainAttack;
				f = Mathf.Sqrt(f);
				source.volume = Mathf.Lerp(0f, num, f);
			}
		}
		else if (Time.realtimeSinceStartup > scheduledEndTime - subDef.sustainRelease)
		{
			float num2 = (Time.realtimeSinceStartup - (scheduledEndTime - subDef.sustainRelease)) / subDef.sustainRelease;
			num2 = 1f - num2;
			num2 = Mathf.Sqrt(num2);
			num2 = 1f - num2;
			source.volume = Mathf.Lerp(num, 0f, num2);
		}
		else
		{
			source.volume = num;
		}
		if (subSustainer.parent.Ended)
		{
			float num3 = 1f - subSustainer.parent.TimeSinceEnd / subDef.parentDef.sustainFadeoutTime;
			source.volume *= num3;
		}
		if (source.volume < 0.001f)
		{
			source.mute = true;
		}
		else
		{
			source.mute = false;
		}
	}

	public override void SampleCleanup()
	{
		base.SampleCleanup();
		Object.Destroy(source.gameObject);
	}
}
