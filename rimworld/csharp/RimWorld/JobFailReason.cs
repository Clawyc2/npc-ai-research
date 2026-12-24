namespace RimWorld;

public static class JobFailReason
{
	private static string lastReason;

	public static string Reason => lastReason;

	public static bool HaveReason => lastReason != null;

	public static void Is(string reason)
	{
		lastReason = reason;
	}

	public static void Clear()
	{
		lastReason = null;
	}
}
