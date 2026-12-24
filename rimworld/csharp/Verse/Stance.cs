namespace Verse;

public abstract class Stance
{
	public Pawn_StanceTracker stanceTracker;

	public virtual bool StanceBusy => false;

	public virtual void StanceTick()
	{
	}

	public virtual void StanceDraw()
	{
	}
}
