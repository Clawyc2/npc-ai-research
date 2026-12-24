namespace Verse.AI;

public static class ReservationUtility
{
	public static bool CanReserve(this Pawn p, TargetPack target, ReservationType resType)
	{
		return Find.Reservations.CanReserve(p, target, resType);
	}

	public static bool CanReserveAndReach(this Pawn p, TargetPack target, ReservationType resType, PathMode pathMode)
	{
		return Find.Reservations.CanReserve(p, target, resType) && p.CanReach(target, pathMode);
	}

	public static void Reserve(this Pawn p, TargetPack target, ReservationType resType)
	{
		Find.Reservations.TryReserve(p, target, resType);
	}
}
