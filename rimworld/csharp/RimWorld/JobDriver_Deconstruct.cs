using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_Deconstruct : JobDriver
{
	public JobDriver_Deconstruct(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnThingMissingDesignation(TargetIndex.A, DesignationDefOf.Deconstruct);
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.Touch);
		yield return Toils_Construct.DeconstructTarget();
	}
}
