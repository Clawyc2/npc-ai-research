using Verse;
using Verse.AI;

namespace RimWorld.SquadAI;

internal class State_DefendSelf : State
{
	public override void UpdateAllDuties()
	{
		foreach (Pawn ownedPawn in brain.ownedPawns)
		{
			ownedPawn.MindState.duty = new PawnDuty(DutyType.Defend, ownedPawn.Position);
		}
	}
}
