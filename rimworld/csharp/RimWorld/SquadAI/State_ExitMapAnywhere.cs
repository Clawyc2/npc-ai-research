using Verse;
using Verse.AI;

namespace RimWorld.SquadAI;

public class State_ExitMapAnywhere : State
{
	public override void UpdateAllDuties()
	{
		foreach (Pawn ownedPawn in brain.ownedPawns)
		{
			ownedPawn.MindState.duty = new PawnDuty(DutyType.ExitMapAnywhere);
		}
	}
}
