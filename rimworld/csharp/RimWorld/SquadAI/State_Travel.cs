using Verse;
using Verse.AI;

namespace RimWorld.SquadAI;

public class State_Travel : State
{
	private IntVec3 dest;

	private bool destAssigned;

	public override IntVec3 FlagLoc => dest;

	public State_Travel()
	{
	}

	public State_Travel(IntVec3 dest)
	{
		this.dest = dest;
		destAssigned = true;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref dest, "dest");
		Scribe_Values.LookValue(ref destAssigned, "destAssigned", defaultValue: false);
	}

	public override void UpdateAllDuties()
	{
		foreach (Pawn ownedPawn in brain.ownedPawns)
		{
			ownedPawn.MindState.duty = new PawnDuty(DutyType.Travel, dest);
		}
	}

	public override void Init()
	{
		base.Init();
		if (!destAssigned)
		{
			if (!RCellFinder.TryFindTravelDestFrom(brain.ownedPawns[0].Position, out dest))
			{
				Log.Error(string.Concat("Travelers for ", brain.faction, " could not late-find travel destination."));
				dest = brain.ownedPawns[0].Position;
			}
			destAssigned = true;
		}
	}

	public override void StateTick()
	{
		if (Find.TickManager.tickCount % 205 != 0)
		{
			return;
		}
		bool flag = true;
		for (int i = 0; i < brain.ownedPawns.Count; i++)
		{
			Pawn pawn = brain.ownedPawns[i];
			if (!pawn.Position.WithinHorizontalDistanceOf(dest, 10f) || !pawn.CanReach(dest, PathMode.OnSquare))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			brain.ReceiveMemo("TravelArrived");
		}
	}
}
