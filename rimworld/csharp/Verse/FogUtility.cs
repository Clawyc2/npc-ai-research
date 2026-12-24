namespace Verse;

public static class FogUtility
{
	public static bool Fogged(this IntVec3 Sq)
	{
		return Find.FogGrid.IsFogged(Sq);
	}
}
