using System.Collections.Generic;

namespace Verse.AI;

public class JobDriver_Goto : JobDriver
{
	public JobDriver_Goto(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Goto.GotoLoc(TargetIndex.A, PathMode.OnSquare);
		yield return new Toil
		{
			initAction = delegate
			{
				if (base.CurJob.exitMapOnArrival && pawn.Position.OnEdge())
				{
					pawn.ExitMap();
				}
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}
