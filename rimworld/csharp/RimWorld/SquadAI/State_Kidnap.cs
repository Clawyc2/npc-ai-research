using Verse;
using Verse.AI;

namespace RimWorld.SquadAI;

public class State_Kidnap : State
{
	public override void UpdateAllDuties()
	{
		foreach (Pawn ownedPawn in brain.ownedPawns)
		{
			ownedPawn.MindState.duty = new PawnDuty(DutyType.Kidnap);
		}
	}
}
