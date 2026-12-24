using Verse;
using Verse.AI;

namespace RimWorld.SquadAI;

internal class State_HuntEnemies : State
{
	private IntVec3 fallbackLocation = IntVec3.Invalid;

	public State_HuntEnemies()
	{
	}

	public State_HuntEnemies(IntVec3 fallbackLocation)
	{
		this.fallbackLocation = fallbackLocation;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref fallbackLocation, "fallbackLocation");
	}

	public override void UpdateAllDuties()
	{
		foreach (Pawn ownedPawn in brain.ownedPawns)
		{
			if (!fallbackLocation.IsValid)
			{
				fallbackLocation = RCellFinder.RandomChillNearColonySpot(brain.ownedPawns[0].Position);
			}
			ownedPawn.MindState.duty = new PawnDuty(DutyType.HuntEnemiesIndividual);
			ownedPawn.MindState.duty.fallbackLocation = fallbackLocation;
		}
	}
}
