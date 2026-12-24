using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_Ignite : JobDriver
{
	public JobDriver_Ignite(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.Touch).FailOnBurningImmobile(TargetIndex.A);
		yield return new Toil
		{
			initAction = delegate
			{
				pawn.natives.TryIgnite(base.TargetThingA);
			}
		};
	}
}
