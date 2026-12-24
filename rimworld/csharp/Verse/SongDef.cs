using UnityEngine;

namespace Verse;

public class SongDef : Def
{
	public string clipPath;

	public bool playOnMap = true;

	public TimeOfDay timeOfDay = TimeOfDay.Any;

	public float volume = 1f;

	public bool tense;

	[Unsaved]
	public AudioClip clip;

	public override void PostLoad()
	{
		base.PostLoad();
		if (defName == "UnnamedDef")
		{
			string[] array = clipPath.Split('/', '\\');
			defName = array[array.Length - 1];
		}
	}

	public override void ResolveReferences()
	{
		base.ResolveReferences();
		clip = ContentFinder<AudioClip>.Get(clipPath);
	}
}
