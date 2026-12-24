using Verse;

namespace RimWorld;

public class Pawn_RestTracker : Saveable
{
	private Pawn pawn;

	private StatusLevel_Rest pieceRest;

	public StatusLevel_Rest Rest => pieceRest;

	public bool DoneResting
	{
		get
		{
			if (pieceRest.CurLevel > 99f)
			{
				return true;
			}
			if (SkyManager.curSkyGlowPercent * 30f + pieceRest.CurLevel > 99f)
			{
				return true;
			}
			return false;
		}
	}

	public Pawn_RestTracker(Pawn pawn)
	{
		this.pawn = pawn;
		pieceRest = new StatusLevel_Rest(pawn);
	}

	public void ExposeData()
	{
		Scribe_Deep.LookDeep(ref pieceRest, "pieceRest", pawn);
	}

	public void RestTick()
	{
		pieceRest.StatusLevelInterval();
	}
}
