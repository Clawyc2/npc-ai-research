using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_PlaceNoCostFrame : JobDriver
{
	public JobDriver_PlaceNoCostFrame(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedOrForbidden(TargetIndex.A);
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.Touch);
		yield return Toils_Goto.GetOutOfBlueprint(onlyTarget: true, TargetIndex.A);
		yield return Toils_Construct.MakeFrameFromBlueprintIfNecessary(TargetIndex.A);
	}
}
