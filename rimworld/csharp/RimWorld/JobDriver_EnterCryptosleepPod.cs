using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_EnterCryptosleepPod : JobDriver
{
	public JobDriver_EnterCryptosleepPod(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Use);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.InteractionSquare);
		yield return new Toil
		{
			defaultCompleteMode = ToilCompleteMode.Delay,
			defaultDuration = 500
		};
		yield return new Toil
		{
			initAction = delegate
			{
				Toil enter;
				Pawn actor = enter.actor;
				ThingContainerGiver thingContainerGiver = (ThingContainerGiver)actor.CurJob.targetA.Thing;
				thingContainerGiver.GetContainer().TryAdd(actor);
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}
