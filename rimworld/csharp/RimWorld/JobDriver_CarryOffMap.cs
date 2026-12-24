using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_CarryOffMap : JobDriver
{
	protected Pawn Takee => (Pawn)base.CurJob.targetA.Thing;

	public JobDriver_CarryOffMap(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.ClosestTouch);
		yield return Toils_Haul.StartCarryThing(TargetIndex.A);
		yield return Toils_Goto.GotoLoc(TargetIndex.B, PathMode.OnSquare);
		yield return new Toil
		{
			initAction = delegate
			{
				if (pawn.Position.OnEdge())
				{
					pawn.ExitMap();
				}
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}
