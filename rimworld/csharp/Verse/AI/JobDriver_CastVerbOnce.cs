using System.Collections.Generic;

namespace Verse.AI;

public class JobDriver_CastVerbOnce : JobDriver
{
	public JobDriver_CastVerbOnce(Pawn pawn)
		: base(pawn)
	{
	}

	public override string GetReport()
	{
		string text = ((!base.TargetA.HasThing) ? "area" : base.TargetThingA.Label);
		return "Using " + base.CurJob.verbToUse.verbProps.label + " on " + text + ".";
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Combat.GotoCastPosition(TargetIndex.A);
		yield return Toils_Combat.CastVerb(TargetIndex.A);
	}
}
