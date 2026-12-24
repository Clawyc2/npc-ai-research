using Verse;

namespace RimWorld.Planet;

public static class WorldGenerationData
{
	public static readonly IntVec2 DefaultSize;

	public static IntVec2 size;

	public static string seedString;

	static WorldGenerationData()
	{
		DefaultSize = new IntVec2(200, 150);
		Reset();
	}

	public static void Reset()
	{
		size = DefaultSize;
		seedString = RandomSeedString();
	}

	public static string RandomSeedString()
	{
		string text = "abcdefghijklmnopqrstuvwxyz0123456789";
		char[] array = new char[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = text[Rand.Range(0, text.Length)];
		}
		return new string(array);
	}
}
