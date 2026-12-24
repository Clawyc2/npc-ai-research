using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Verse.Sound;

public class SubSoundDef : Editable
{
	[DefaultValue("UnnamedSubSoundDef")]
	[Description("A name to help you identify the sound.")]
	public string name = "UnnamedSubSoundDef";

	[DefaultValue(false)]
	[Description("Whether this sound plays on the camera or in the world.\n\nThis must match what the game expects from the sound Def with this name.")]
	public bool onCamera;

	[DefaultValue(false)]
	[Description("Whether to mute this subSound while the game is paused (either by the pausing in play or by opening a menu)")]
	public bool muteWhenPaused;

	[Description("The sound grains used for this sample. The game will choose one of these randomly when the sound plays. Sustainers choose one for each sample as it begins.")]
	public List<AudioGrain> grains = new List<AudioGrain>();

	[EditSliderRange(0f, 100f)]
	[DefaultFloatRange(50f, 50f)]
	[Description("This sound will play at a random volume inside this range.\n\nSustainers will choose a different random volume for each sample.")]
	public FloatRange volumeRange = new FloatRange(50f, 50f);

	[Description("This sound will play at a random pitch inside this range.\n\nSustainers will choose a different random pitch for each sample.")]
	[DefaultFloatRange(1f, 1f)]
	[EditSliderRange(0.05f, 2f)]
	public FloatRange pitchRange = FloatRange.one;

	[EditSliderRange(0f, 200f)]
	[DefaultFloatRange(25f, 70f)]
	[Description("This sound will play max volume when it is under minDistance from the camera.\n\nIt will fade out linearly until the camera distance reaches its max.")]
	public FloatRange distRange = new FloatRange(25f, 70f);

	[DefaultValue(RepeatSelectMode.NeverLastHalf)]
	[Description("When the sound chooses the next grain, you may use this setting to have it avoid repeating the last grain, or avoid repeating any of the grains in the last X played, X being half the total number of grains defined.")]
	public RepeatSelectMode repeatMode = RepeatSelectMode.NeverLastHalf;

	[Description("Mappings between game parameters (like fire size or wind speed) and properties of the sound.")]
	[DefaultEmptyList(typeof(SoundParameterMapping))]
	public List<SoundParameterMapping> paramMappings = new List<SoundParameterMapping>();

	[Description("The filters to be applied to this sound.")]
	[DefaultEmptyList(typeof(SoundFilter))]
	public List<SoundFilter> filters = new List<SoundFilter>();

	[Description("A range of possible times between when this sound is triggered and when it will actually start playing.")]
	[DefaultFloatRange(0f, 0f)]
	public FloatRange startDelayRange = FloatRange.zero;

	[Description("If true, each sample in the sustainer will be looped and ended only after sustainerLoopDurationRange. If not, the sounds will just play once and end after their own length.")]
	[DefaultValue(true)]
	public bool sustainLoop = true;

	[Description("The range of durations that individual looped samples in the sustainer will have. Each sample ends after a time randomly chosen in this range.\n\nOnly used if the sustainer is looped.")]
	[EditSliderRange(0f, 10f)]
	[DefaultFloatRange(9999f, 9999f)]
	public FloatRange sustainLoopDurationRange = new FloatRange(9999f, 9999f);

	[Description("The time between when one sample ends and the next starts.\n\nSet to negative if you wish samples to overlap.")]
	[LoadAlias("sustainInterval")]
	[EditSliderRange(-2f, 2f)]
	[DefaultFloatRange(0f, 0f)]
	public FloatRange sustainIntervalRange = FloatRange.zero;

	[EditSliderRange(0f, 2f)]
	[Description("The fade-in time of each sample. The sample will start at 0 volume and fade in over this number of seconds.")]
	[DefaultValue(0f)]
	public float sustainAttack;

	[DefaultValue(true)]
	[Description("Skip the attack on the first sustainer sample.")]
	public bool sustainSkipFirstAttack = true;

	[EditSliderRange(0f, 2f)]
	[Description("The fade-out time of each sample. At this number of seconds before the sample ends, it will start fading out. Its volume will be zero at the moment it finishes fading out.")]
	[DefaultValue(0f)]
	public float sustainRelease;

	[Unsaved]
	public SoundDef parentDef;

	[Unsaved]
	private List<ResolvedGrain> resolvedGrains = new List<ResolvedGrain>();

	[Unsaved]
	private ResolvedGrain lastPlayedResolvedGrain;

	[Unsaved]
	private int numToAvoid;

	[Unsaved]
	private int distinctResolvedGrainsCount;

	[Unsaved]
	private Queue<ResolvedGrain> recentlyPlayedResolvedGrains = new Queue<ResolvedGrain>();

	public virtual void TryPlay(SoundInfo info)
	{
		if (resolvedGrains.Count == 0)
		{
			Log.Error(string.Concat("Cannot play ", parentDef, " (subSound ", this, "_: No resolved grains."));
		}
		else
		{
			if (!Find.SoundRoot.oneShotManager.CanAddPlayingOneShot(parentDef, info))
			{
				return;
			}
			ResolvedGrain resolvedGrain = RandomizedResolvedGrain();
			if (resolvedGrain is ResolvedGrain_Clip resolvedGrain_Clip)
			{
				SampleOneShot sampleOneShot = SampleOneShot.TryMakeAndPlay(this, resolvedGrain_Clip.clip, info);
				if (sampleOneShot == null)
				{
					return;
				}
				SoundSlotManager.Notify_Played(parentDef.slot, resolvedGrain_Clip.clip.length);
			}
			if (distinctResolvedGrainsCount <= 1)
			{
				return;
			}
			if (repeatMode == RepeatSelectMode.NeverLastHalf)
			{
				while (recentlyPlayedResolvedGrains.Count >= numToAvoid)
				{
					recentlyPlayedResolvedGrains.Dequeue();
				}
				if (recentlyPlayedResolvedGrains.Count < numToAvoid)
				{
					recentlyPlayedResolvedGrains.Enqueue(resolvedGrain);
				}
			}
			else if (repeatMode == RepeatSelectMode.NeverTwice)
			{
				lastPlayedResolvedGrain = resolvedGrain;
			}
		}
	}

	public ResolvedGrain RandomizedResolvedGrain()
	{
		ResolvedGrain chosenGrain = null;
		while (true)
		{
			chosenGrain = resolvedGrains.RandomListElement();
			if (distinctResolvedGrainsCount <= 1)
			{
				break;
			}
			if (repeatMode == RepeatSelectMode.NeverLastHalf)
			{
				if (!recentlyPlayedResolvedGrains.Where((ResolvedGrain g) => g.Equals(chosenGrain)).Any())
				{
					break;
				}
			}
			else if (repeatMode != RepeatSelectMode.NeverTwice || !chosenGrain.Equals(lastPlayedResolvedGrain))
			{
				break;
			}
		}
		return chosenGrain;
	}

	public float RandomizedVolume()
	{
		float randomInRange = volumeRange.RandomInRange;
		return randomInRange / 100f;
	}

	public override void ResolveReferences()
	{
		resolvedGrains.Clear();
		foreach (AudioGrain grain in grains)
		{
			foreach (ResolvedGrain resolvedGrain in grain.GetResolvedGrains())
			{
				resolvedGrains.Add(resolvedGrain);
			}
		}
		distinctResolvedGrainsCount = resolvedGrains.Distinct().Count();
		numToAvoid = Mathf.FloorToInt((float)distinctResolvedGrainsCount / 2f);
		if (distinctResolvedGrainsCount >= 6)
		{
			numToAvoid++;
		}
	}

	public override IEnumerable<string> ConfigErrors()
	{
		if (resolvedGrains.Count == 0)
		{
			yield return "No grains resolved.";
		}
		if (sustainAttack + sustainRelease > sustainLoopDurationRange.TrueMin)
		{
			yield return "Attack + release < min loop duration. Sustain samples will cut off.";
		}
		if (distRange.min > distRange.max)
		{
			yield return "Dist range min/max are reversed.";
		}
		foreach (SoundParameterMapping mapping in paramMappings)
		{
			if (mapping.inParam == null || mapping.outParam == null)
			{
				yield return "At least one parameter mapping is missing an in or out parameter.";
				break;
			}
			if (mapping.outParam != null)
			{
				Type neededFilter = mapping.outParam.NeededFilterType;
				if (neededFilter != null && !filters.Where((SoundFilter fil) => fil.GetType() == neededFilter).Any())
				{
					yield return "A parameter wants to modify the " + neededFilter.ToString() + " filter, but this sound doesn't have it.";
				}
			}
		}
	}

	public override string ToString()
	{
		return name;
	}
}
