using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_ChatWithPrisoner : JobDriver
{
	protected Pawn Talkee => (Pawn)base.CurJob.targetA.Thing;

	public JobDriver_ChatWithPrisoner(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Interpersonal);
		yield return Toils_Prisoner.GotoPrisoner(pawn, Talkee, PrisonerInteractionMode.FriendlyChat);
		yield return Toils_Prisoner.ConvincePrisoner(pawn, Talkee);
		yield return Toils_Prisoner.GotoPrisoner(pawn, Talkee, PrisonerInteractionMode.FriendlyChat);
		yield return Toils_Prisoner.ConvincePrisoner(pawn, Talkee);
		yield return Toils_Prisoner.GotoPrisoner(pawn, Talkee, PrisonerInteractionMode.FriendlyChat);
		yield return Toils_Prisoner.ConvincePrisoner(pawn, Talkee);
		yield return Toils_Prisoner.GotoPrisoner(pawn, Talkee, PrisonerInteractionMode.FriendlyChat);
		yield return Toils_Prisoner.ConvincePrisoner(pawn, Talkee);
		yield return Toils_Prisoner.GotoPrisoner(pawn, Talkee, PrisonerInteractionMode.FriendlyChat);
		yield return Toils_Prisoner.ConvincePrisoner(pawn, Talkee);
		yield return Toils_Prisoner.GotoPrisoner(pawn, Talkee, PrisonerInteractionMode.FriendlyChat);
		yield return Toils_Prisoner.SetPrisonerLastInteractTime(TargetIndex.A);
		yield return Toils_Prisoner.TryRecruitPrisoner(TargetIndex.A);
	}
}
