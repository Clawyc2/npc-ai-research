using Verse;

namespace RimWorld;

public class AnimalSpawner : Saveable
{
	private const int CheckInterval = 1210;

	private const float AnimalSpawnChancePerInterval = 0.121f;

	public void ExposeData()
	{
	}

	public void AnimalSpawnerTick()
	{
		if (Find.TickManager.tickCount % 1210 == 0 && !WildAnimalMaker.EcosystemFull() && Rand.Value < 0.121f)
		{
			WildAnimalMaker.SpawnRandomWildAnimalAt(RCellFinder.RandomPawnEntryCell());
		}
	}
}
