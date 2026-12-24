using Verse;

namespace RimWorld;

public class StatsRecord : Saveable
{
	public int numRaidsEnemy;

	public int numBigThreats;

	public int colonistsKilled;

	public int colonistsLaunched;

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref numRaidsEnemy, "numRaidsEnemy", 0);
		Scribe_Values.LookValue(ref numBigThreats, "numThreatsQueued", 0);
		Scribe_Values.LookValue(ref colonistsKilled, "colonistsKilled", 0);
		Scribe_Values.LookValue(ref colonistsLaunched, "colonistsLaunched", 0);
	}
}
