using Verse;
using Verse.AI;

namespace RimWorld.SquadAI;

public class State_ExitMapNearest : State
{
	public override void UpdateAllDuties()
	{
		foreach (Pawn ownedPawn in brain.ownedPawns)
		{
			ownedPawn.MindState.duty = new PawnDuty(DutyType.ExitMapNearest);
		}
	}
}
