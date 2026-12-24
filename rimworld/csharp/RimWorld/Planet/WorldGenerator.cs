using Verse;

namespace RimWorld.Planet;

public static class WorldGenerator
{
	public static void GenerateWorld()
	{
		Current.World = new World();
		Rand.Seed = GenText.StableStringHash(WorldGenerationData.seedString);
		Current.World.info.size = WorldGenerationData.size;
		Current.World.info.seedString = WorldGenerationData.seedString;
		Current.World.info.name = NameMakerDef.Named("NamerWorld").GetRandomName();
		WorldGenerator_Grid.GenerateGridIntoCurrentWorld(WorldGenerationData.seedString);
		foreach (Faction item in FactionGenerator.GeneratedInitialFactions())
		{
			Current.World.factionManager.Add(item);
		}
		Current.World.renderer.Notify_WorldChanged();
	}
}
