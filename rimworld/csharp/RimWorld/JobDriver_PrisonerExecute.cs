using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_PrisonerExecute : JobDriver
{
	protected Pawn Prisoner => (Pawn)base.CurJob.targetA.Thing;

	public JobDriver_PrisonerExecute(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Interpersonal);
		yield return Toils_Prisoner.GotoPrisoner(pawn, Prisoner, PrisonerInteractionMode.Execution);
		yield return new Toil
		{
			initAction = delegate
			{
				BodyPartDamageInfo value = new BodyPartDamageInfo(Prisoner.healthTracker.bodyModel.GetBrain(), canMissBodyPart: false);
				Toil execute;
				Prisoner.TakeDamage(new DamageInfo(DamageTypeDefOf.Bludgeon, 999, execute.actor, value));
				foreach (Pawn colonistsAndPrisoner in Find.ListerPawns.ColonistsAndPrisoners)
				{
					colonistsAndPrisoner.psychology.thoughts.TryGainThought(ThoughtDef.Named("KnowPrisonerExecuted"));
				}
			},
			defaultCompleteMode = ToilCompleteMode.Instant
		};
	}
}
