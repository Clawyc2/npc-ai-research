using Verse;

namespace RimWorld.SquadAI;

public abstract class State : LoadReferenceable, Saveable
{
	public Brain brain;

	public int id = -1;

	public virtual IntVec3 FlagLoc => IntVec3.Invalid;

	public virtual void ExposeData()
	{
		Scribe_Values.LookValue(ref id, "id", 0);
	}

	public void MakeLoadId()
	{
		id = Rand.Range(1, int.MaxValue);
	}

	public virtual void Init()
	{
	}

	public abstract void UpdateAllDuties();

	public virtual void StateTick()
	{
	}

	public virtual void Cleanup()
	{
	}

	public virtual void Notify_PawnLost(Pawn victim, PawnLostCondition cond)
	{
	}

	public string GetUniqueLoadID()
	{
		return id.ToString();
	}
}
