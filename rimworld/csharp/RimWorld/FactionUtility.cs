namespace RimWorld;

public static class FactionUtility
{
	public static bool IsHostileToward(this Faction fac, Faction other)
	{
		if (fac == null || other == null || other == fac)
		{
			return false;
		}
		return fac.RelationWith(other).hostile;
	}
}
