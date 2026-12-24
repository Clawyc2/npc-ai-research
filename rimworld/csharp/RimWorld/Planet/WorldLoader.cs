using Verse;

namespace RimWorld.Planet;

public static class WorldLoader
{
	public static void LoadWorldFromFile(string absFilePath, bool finalize)
	{
		Scribe.InitLoading(absFilePath);
		Current.World = new World();
		Current.World.ExposeData();
		if (finalize)
		{
			LoadCrossRefHandler.ResolveAllCrossReferences();
			PostLoadInitter.DoAllPostLoadInits();
		}
	}
}
