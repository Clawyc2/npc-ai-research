using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_ExtinguishSelf : JobDriver
{
	protected const int NumSpeechesToSay = 5;

	protected Fire TargetFire => (Fire)base.CurJob.targetA.Thing;

	public JobDriver_ExtinguishSelf(Pawn pawn)
		: base(pawn)
	{
	}

	public override string GetReport()
	{
		string result = "Extinguishing fire.";
		if (TargetFire.parent != null)
		{
			result = "Extinguishing fire on " + TargetFire.parent.Label + ".";
		}
		return result;
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return new Toil
		{
			initAction = delegate
			{
			},
			defaultCompleteMode = ToilCompleteMode.Delay,
			defaultDuration = 150
		};
		yield return new Toil
		{
			initAction = delegate
			{
				TargetFire.Destroy();
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}
