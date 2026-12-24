using Verse;
using Verse.AI;

namespace RimWorld.SquadAI;

public class State_Stage : State
{
	public IntVec3 stagingPoint;

	public override IntVec3 FlagLoc => stagingPoint;

	public State_Stage()
	{
	}

	public State_Stage(IntVec3 stagingLoc)
	{
		stagingPoint = stagingLoc;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref stagingPoint, "stagingPoint");
	}

	public override void UpdateAllDuties()
	{
		foreach (Pawn ownedPawn in brain.ownedPawns)
		{
			ownedPawn.MindState.duty = new PawnDuty(DutyType.Defend, stagingPoint);
			ownedPawn.MindState.duty.defendRadius = 28f;
		}
	}
}
