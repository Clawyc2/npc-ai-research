namespace Verse;

public static class Game
{
	public static bool godModeOn;

	public static GameMode Mode
	{
		get
		{
			if (Find.RootMap != null)
			{
				return GameMode.OnMap;
			}
			return GameMode.Entry;
		}
	}
}
