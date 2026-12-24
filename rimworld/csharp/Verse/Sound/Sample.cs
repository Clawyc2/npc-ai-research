using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Verse.Sound;

public abstract class Sample
{
	public SubSoundDef subDef;

	public AudioSource source;

	public float startRealTime;

	public int startTick;

	public float resolvedVolume;

	public float resolvedPitch;

	private bool mappingsApplied;

	private Dictionary<SoundParamTarget, float> volumeInMappings = new Dictionary<SoundParamTarget, float>();

	public float AgeRealTime => Time.realtimeSinceStartup - startRealTime;

	public int AgeTicks
	{
		get
		{
			if (Game.Mode == GameMode.OnMap)
			{
				return Find.TickManager.tickCount - startTick;
			}
			return (int)(AgeRealTime * 60f);
		}
	}

	public abstract float ParentStartRealTime { get; }

	public abstract float ParentStartTick { get; }

	public abstract float ParentHashCode { get; }

	public abstract SoundParams ExternalParams { get; }

	protected float MappedVolumeMultiplier
	{
		get
		{
			if (subDef.muteWhenPaused && Find.TickManager.Paused && !TestPlaying)
			{
				return 0f;
			}
			float num = 1f;
			foreach (float value in volumeInMappings.Values)
			{
				float num2 = value;
				num *= num2;
			}
			return num;
		}
	}

	protected abstract bool TestPlaying { get; }

	public Sample(SubSoundDef def)
	{
		subDef = def;
		resolvedVolume = def.RandomizedVolume();
		resolvedPitch = def.pitchRange.RandomInRange;
		startRealTime = Time.realtimeSinceStartup;
		if (Game.Mode == GameMode.OnMap)
		{
			startTick = Find.TickManager.tickCount;
		}
		else
		{
			startTick = 0;
		}
		foreach (SoundParamTarget_Volume item in subDef.paramMappings.Select((SoundParameterMapping m) => m.outParam).OfType<SoundParamTarget_Volume>())
		{
			volumeInMappings.Add(item, 0f);
		}
	}

	public void ApplyMappedParameters()
	{
		for (int i = 0; i < subDef.paramMappings.Count; i++)
		{
			SoundParameterMapping soundParameterMapping = subDef.paramMappings[i];
			if (soundParameterMapping.paramUpdateMode != SoundParamUpdateMode.OncePerSample || !mappingsApplied)
			{
				soundParameterMapping.Apply(this);
			}
		}
		mappingsApplied = true;
	}

	public void SignalMappedVolume(float value, SoundParamTarget sourceParam)
	{
		volumeInMappings[sourceParam] = value;
	}

	public virtual void SampleCleanup()
	{
		for (int i = 0; i < subDef.paramMappings.Count; i++)
		{
			SoundParameterMapping soundParameterMapping = subDef.paramMappings[i];
			if (soundParameterMapping.curve.HasView)
			{
				soundParameterMapping.curve.View.ClearDebugInputFrom(this);
			}
		}
	}

	public override string ToString()
	{
		return "Sample_" + subDef.name + " volume=" + source.volume + " at " + source.transform.position.ToIntVec3();
	}

	public override int GetHashCode()
	{
		int num = 17;
		num = num * 23 + startRealTime.GetHashCode();
		return num * 23 + subDef.GetHashCode();
	}
}
