using RimWorld;
using UnityEngine;

namespace Verse.Sound;

public static class MouseoverSounds
{
	private static Rect? lastContainingRect;

	private static int silentUntilFrame = -1;

	private static int lastFrameFoundRect;

	public static void SilenceForNextFrame()
	{
		silentUntilFrame = Time.frameCount + 1;
	}

	public static void DoRegion(Rect r)
	{
		DoRegion(r, MouseoverSoundType.Normal);
	}

	public static void DoRegion(Rect r, MouseoverSoundType soundType)
	{
		if (Time.frameCount <= lastFrameFoundRect + 1)
		{
			return;
		}
		if (r.Contains(Event.current.mousePosition))
		{
			lastFrameFoundRect = Time.frameCount;
			if (!r.Equals(lastContainingRect))
			{
				lastContainingRect = new Rect(r);
				if (silentUntilFrame < Time.frameCount)
				{
					switch (soundType)
					{
					case MouseoverSoundType.Normal:
						SoundDefOf.OptionMouseover.PlayOneShotOnCamera();
						break;
					case MouseoverSoundType.Thump:
						SoundDefOf.OptionMouseoverThump.PlayOneShotOnCamera();
						break;
					}
				}
			}
		}
		Rect? rect = lastContainingRect;
		if (rect.HasValue && lastContainingRect.Equals(r) && !lastContainingRect.Value.Contains(Event.current.mousePosition))
		{
			lastContainingRect = null;
		}
	}
}
