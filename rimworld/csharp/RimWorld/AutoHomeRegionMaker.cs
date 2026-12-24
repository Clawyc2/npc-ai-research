using Verse;

namespace RimWorld;

public static class AutoHomeRegionMaker
{
	private const int Border = 4;

	public static void Notify_BuildingSpawned(Thing b)
	{
		if (!Find.PlaySettings.autoHomeRegion || !Map.Initialized || b.Faction != Faction.OfColony)
		{
			return;
		}
		IntRect intRect = new IntRect(b.Position.x - b.RotatedSize.x / 2 - 4, b.Position.z - b.RotatedSize.z / 2 - 4, b.RotatedSize.x + 8, b.RotatedSize.z + 8);
		intRect.ClipInsideMap();
		foreach (IntVec3 item in intRect)
		{
			Find.Map.homeRegionGrid.Set(item, value: true);
		}
	}
}
