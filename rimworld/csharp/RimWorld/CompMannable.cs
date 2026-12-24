using Verse;

namespace RimWorld;

public class CompMannable : ThingComp
{
	private int lastManTick = -1;

	private Pawn lastManPawn;

	public bool MannedNow => Find.TickManager.tickCount - lastManTick <= 1;

	public Pawn ManningPawn
	{
		get
		{
			if (!MannedNow)
			{
				return null;
			}
			return lastManPawn;
		}
	}

	public void ManForATick(Pawn pawn)
	{
		lastManTick = Find.TickManager.tickCount;
		lastManPawn = pawn;
	}
}
