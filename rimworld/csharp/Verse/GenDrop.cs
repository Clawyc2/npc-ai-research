using Verse.Sound;

namespace Verse;

public static class GenDrop
{
	public static bool TryDropSpawn(Thing thing, IntVec3 dropCell, ThingPlaceMode mode, out Thing resultingThing)
	{
		thing.holder = null;
		if (thing.def.destroyOnDrop)
		{
			thing.Destroy();
			resultingThing = null;
			return true;
		}
		if (thing.def.soundDrop != null)
		{
			thing.def.soundDrop.PlayOneShot(dropCell);
		}
		return GenPlace.TryPlaceThing(thing, dropCell, mode, out resultingThing);
	}
}
