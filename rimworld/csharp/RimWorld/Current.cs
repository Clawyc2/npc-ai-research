using RimWorld.Planet;

namespace RimWorld;

public static class Current
{
	private static World worldInt;

	public static World World
	{
		get
		{
			return worldInt;
		}
		set
		{
			if (worldInt != value)
			{
				WorldRenderModeDatabase.Reset();
				worldInt = value;
			}
		}
	}
}
