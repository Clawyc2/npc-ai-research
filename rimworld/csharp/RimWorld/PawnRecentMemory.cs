using Verse;

namespace RimWorld;

public class PawnRecentMemory : Saveable
{
	private Pawn pawn;

	private int lastLightTick = 999999;

	private int lastOutdoorTick = 999999;

	public int TicksSinceLastLight => Find.TickManager.tickCount - lastLightTick;

	public int TicksSinceOutdoors => Find.TickManager.tickCount - lastOutdoorTick;

	public PawnRecentMemory(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref lastLightTick, "lastLightTick", 0);
		Scribe_Values.LookValue(ref lastOutdoorTick, "lastOutdoorTick", 0);
	}

	public void RecentMemoryInterval()
	{
		if (Find.GlowGrid.PsychGlowAt(pawn.Position) != 0)
		{
			lastLightTick = Find.TickManager.tickCount;
		}
		Room room = pawn.Position.GetRoom();
		if (room != null && room.TouchesMapEdge)
		{
			lastOutdoorTick = Find.TickManager.tickCount;
		}
	}
}
