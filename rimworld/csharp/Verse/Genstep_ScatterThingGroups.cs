using RimWorld;

namespace Verse;

public class Genstep_ScatterThingGroups : Genstep_ScatterThings
{
	public IntRange groupSizeRange = IntRange.one;

	public int squareRadius = 6;

	protected override void ScatterAt(IntVec3 groupCenter)
	{
		int randomInRange = groupSizeRange.RandomInRange;
		for (int i = 0; i < randomInRange; i++)
		{
			IntVec3 loc = GenCellFinder.RandomStandableClosewalkCellNear(groupCenter, squareRadius);
			if (!loc.IsValid)
			{
				Log.Error(string.Concat("Scattering a group near ", groupCenter, " but failed to find a place to put the ", base.RandomThingDefToScatter, "."));
				break;
			}
			TrySpawnThingNear(loc)?.SetForbidden(value: true, warnOnFail: false);
		}
	}
}
