namespace Verse;

public static class MoteCounter
{
	private const int SaturatedCount = 200;

	private static int moteCount;

	public static int MoteCount => moteCount;

	public static float Saturation => (float)moteCount / 200f;

	public static bool Saturated => Saturation > 1f;

	public static bool SaturatedLowPriority => Saturation > 0.9f;

	public static void Reinit()
	{
		moteCount = 0;
	}

	public static void Notify_MoteSpawned()
	{
		moteCount++;
	}

	public static void Notify_MoteDespawned()
	{
		moteCount--;
	}
}
