using Verse;
using Verse.AI;

namespace RimWorld.SquadAI;

public class State_AssaultColony : State
{
	public override void Init()
	{
		base.Init();
		Find.ConceptTracker.TeachOpportunity(ConceptDefOf.Drafting, OpportunityType.Critical);
	}

	public override void UpdateAllDuties()
	{
		foreach (Pawn ownedPawn in brain.ownedPawns)
		{
			ownedPawn.MindState.duty = new PawnDuty(DutyType.AssaultColony);
		}
	}
}
