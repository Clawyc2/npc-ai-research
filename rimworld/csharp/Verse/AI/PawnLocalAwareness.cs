namespace Verse.AI;

public static class PawnLocalAwareness
{
	private const float SightRadius = 30f;

	public static bool AwareOf(this Pawn p, Thing t)
	{
		if (p.RaceProps.GloballyAware)
		{
			return true;
		}
		if ((p.Position - t.Position).LengthHorizontalSquared > 900f)
		{
			return false;
		}
		if (p.GetRoom() != t.GetRoom())
		{
			return false;
		}
		if (!GenSight.LineOfSight(p.Position, t.Position))
		{
			return false;
		}
		return true;
	}
}
