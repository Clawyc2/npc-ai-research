using Verse;

namespace RimWorld;

public class StoryWatcher_Fire
{
	private const float DangerPerFire = 0.015f;

	private const float FireSizeFactor = 0.01f;

	private float fireAmount;

	public float FireAmount => fireAmount;

	public bool LargeFireDangerPresent => fireAmount > 2.3f;

	public void UpdateObservations()
	{
		fireAmount = 0f;
		foreach (Thing item in Find.ListerThings.ThingsOfDef(ThingDefOf.Fire))
		{
			Fire fire = item as Fire;
			fireAmount += 0.015f + 0.01f * fire.fireSize;
		}
	}
}
