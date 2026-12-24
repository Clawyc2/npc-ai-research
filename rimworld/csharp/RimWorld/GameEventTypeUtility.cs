using UnityEngine;

namespace RimWorld;

public static class GameEventTypeUtility
{
	private static Color goodCol = new Color(0.3f, 0.73f, 0.8f);

	private static Color badNonUrgentCol = new Color(0.8f, 0.77f, 0.53f);

	private static Color badUrgentCol = new Color(0.8f, 0.45f, 0.45f);

	public static Color GetColor(this GameEventType g)
	{
		return g switch
		{
			GameEventType.Good => goodCol, 
			GameEventType.BadNonUrgent => badNonUrgentCol, 
			GameEventType.BadUrgent => badUrgentCol, 
			_ => Color.white, 
		};
	}
}
