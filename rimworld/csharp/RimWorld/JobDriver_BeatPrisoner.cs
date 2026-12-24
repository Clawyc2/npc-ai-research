using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_BeatPrisoner : JobDriver_AttackMelee
{
	public JobDriver_BeatPrisoner(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Interpersonal);
		foreach (Toil item in base.MakeNewToils())
		{
			yield return item;
		}
		yield return Toils_Prisoner.SetPrisonerLastInteractTime(TargetIndex.A);
		yield return Toils_Prisoner.TryRecruitPrisoner(TargetIndex.A);
	}
}
