using System.Collections.Generic;
using UnityEngine;

namespace Verse.Sound;

public class SampleOneShot : Sample
{
	public SoundInfo info;

	private SoundParams externalParams = new SoundParams();

	public override float ParentStartRealTime => startRealTime;

	public override float ParentStartTick => startTick;

	public override float ParentHashCode => GetHashCode();

	public override SoundParams ExternalParams => externalParams;

	protected override bool TestPlaying => info.testPlay;

	private SampleOneShot(SubSoundDef def)
		: base(def)
	{
	}

	public static SampleOneShot TryMakeAndPlay(SubSoundDef def, AudioClip clip, SoundInfo info)
	{
		SampleOneShot sampleOneShot = new SampleOneShot(def);
		sampleOneShot.info = info;
		sampleOneShot.source = Find.SoundRoot.sourcePool.GetSource(def.onCamera);
		if (sampleOneShot.source == null)
		{
			return null;
		}
		sampleOneShot.source.clip = clip;
		sampleOneShot.source.volume = sampleOneShot.resolvedVolume;
		sampleOneShot.source.pitch = sampleOneShot.resolvedPitch;
		sampleOneShot.source.minDistance = sampleOneShot.subDef.distRange.TrueMin;
		sampleOneShot.source.maxDistance = sampleOneShot.subDef.distRange.TrueMax;
		if (!def.onCamera)
		{
			sampleOneShot.source.gameObject.transform.position = info.Maker.Loc.ToVector3ShiftedWithAltitude(0f);
			sampleOneShot.source.minDistance = def.distRange.TrueMin;
			sampleOneShot.source.maxDistance = def.distRange.TrueMax;
		}
		for (int i = 0; i < def.filters.Count; i++)
		{
			def.filters[i].SetupOn(sampleOneShot.source);
		}
		foreach (KeyValuePair<string, float> definedParameter in info.DefinedParameters)
		{
			sampleOneShot.externalParams[definedParameter.Key] = definedParameter.Value;
		}
		sampleOneShot.ApplyMappedParameters();
		sampleOneShot.source.Play();
		Find.SoundRoot.oneShotManager.TryAddPlayingOneShot(sampleOneShot);
		return sampleOneShot;
	}
}
