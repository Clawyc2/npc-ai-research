using Verse;

namespace RimWorld.Planet;

public static class WorldSaver
{
	public static void SaveToFile(World world)
	{
		try
		{
			Scribe.InitWriting(GenFilePaths.FilePathForWorld(world.info.FileNameNoExtension));
			Scribe_Deep.LookDeep(ref world, "world");
		}
		finally
		{
			Scribe.FinalizeWriting();
			Scribe.mode = LoadSaveMode.Inactive;
		}
	}
}
