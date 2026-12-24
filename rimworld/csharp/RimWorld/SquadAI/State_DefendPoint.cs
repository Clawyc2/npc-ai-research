using Verse;
using Verse.AI;

namespace RimWorld.SquadAI;

internal class State_DefendPoint : State
{
	public IntVec3 defendPoint;

	public float defendRadius = 28f;

	public override IntVec3 FlagLoc => defendPoint;

	public State_DefendPoint()
	{
	}

	public State_DefendPoint(IntVec3 defendPoint)
	{
		this.defendPoint = defendPoint;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref defendPoint, "defendPoint");
	}

	public override void UpdateAllDuties()
	{
		for (int i = 0; i < brain.ownedPawns.Count; i++)
		{
			brain.ownedPawns[i].MindState.duty = new PawnDuty(DutyType.Defend, defendPoint);
			brain.ownedPawns[i].MindState.duty.fallbackLocation = defendPoint;
			brain.ownedPawns[i].MindState.duty.defendRadius = defendRadius;
		}
	}

	public override void StateTick()
	{
		base.StateTick();
	}
}
