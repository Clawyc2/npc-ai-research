using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_ManThing : JobDriver
{
	public JobDriver_ManThing(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedOrForbidden(TargetIndex.A);
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Use);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.InteractionSquare);
		Toil man = new Toil
		{
			tickAction = delegate
			{
				Pawn actor = man.actor;
				Building building = (Building)actor.CurJob.targetA.Thing;
				building.GetComp<CompMannable>().ManForATick(actor);
			}
		};
		if (pawn.Faction == Faction.OfColony)
		{
			man.defaultCompleteMode = ToilCompleteMode.Never;
		}
		else
		{
			man.defaultCompleteMode = ToilCompleteMode.Delay;
			man.defaultDuration = 5000;
		}
		yield return man;
	}
}
