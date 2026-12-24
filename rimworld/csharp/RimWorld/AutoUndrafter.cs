using System.Linq;
using Verse;

namespace RimWorld;

public class AutoUndrafter : Saveable
{
	private const int UndraftDelay = 5000;

	private Pawn pawn;

	private int lastNonWaitingTick;

	public AutoUndrafter(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref lastNonWaitingTick, "lastNonWaitingTick", 0);
	}

	public void AutoUndraftTick()
	{
		if (Find.TickManager.tickCount % 100 != 0)
		{
			return;
		}
		if (!pawn.playerController.Drafted)
		{
			lastNonWaitingTick = Find.TickManager.tickCount;
			return;
		}
		if (pawn.jobs.curJob != null && pawn.jobs.curJob.def != JobDefOf.Wait)
		{
			lastNonWaitingTick = Find.TickManager.tickCount;
		}
		if (ShouldAutoUndraft())
		{
			pawn.playerController.Drafted = false;
		}
	}

	private bool ShouldAutoUndraft()
	{
		if (Find.TickManager.tickCount - lastNonWaitingTick < 5000)
		{
			return false;
		}
		if (Find.ListerPawns.PawnsHostileTo(pawn.Faction).Any())
		{
			return false;
		}
		return true;
	}
}
