using Verse;

namespace RimWorld.Planet;

public class WorldInfo : Saveable
{
	public string name = "DefaultWorldName";

	public IntVec2 size = IntVec2.Invalid;

	public string seedString = "SeedError";

	public string FileNameNoExtension => GenText.CapitalizedNoSpaces(name);

	public int Seed => GenText.StableStringHash(seedString);

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref name, "name");
		Scribe_Values.LookValue(ref size, "size");
		Scribe_Values.LookValue(ref seedString, "seedString");
	}
}
