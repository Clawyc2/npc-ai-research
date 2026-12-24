using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_Hunt : JobDriver
{
	private const TargetIndex VictimInd = TargetIndex.A;

	private const TargetIndex CorpseInd = TargetIndex.A;

	private const TargetIndex StoreCellInd = TargetIndex.B;

	public JobDriver_Hunt(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		Toil startCollectCorpse = new Toil
		{
			initAction = delegate
			{
				Pawn actor = startCollectCorpse.actor;
				Corpse corpse = null;
				Thing thing = actor.CurJob.GetTarget(TargetIndex.A).Thing;
				foreach (Thing item in thing.Position)
				{
					corpse = item as Corpse;
					if (corpse != null && corpse.sourcePawn == thing)
					{
						break;
					}
				}
				if (corpse == null)
				{
					actor.jobs.EndCurrentJob(JobCondition.Incompletable);
				}
				else
				{
					corpse.SetForbidden(value: false);
					if (corpse != null && StoreUtility.TryFindBestStoreCellFor(corpse, StoragePriority.Unstored, actor.Faction, out var foundSquare))
					{
						actor.CurJob.targetB = foundSquare;
						actor.CurJob.SetTarget(TargetIndex.A, corpse);
						actor.CurJob.maxNumToCarry = 1;
						actor.CurJob.haulMode = HaulMode.ToCellStorage;
					}
					else
					{
						actor.jobs.EndCurrentJob(JobCondition.Succeeded);
					}
				}
			}
		};
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		yield return Toils_Combat.SetJobToUseToBestAttackVerb();
		Toil gotoCastPos = Toils_Combat.GotoCastPosition(TargetIndex.A).JumpIfDespawned(TargetIndex.A, startCollectCorpse);
		yield return gotoCastPos;
		Toil moveIfCannotHit = Toils_Jump.JumpIfCannotHitTarget(TargetIndex.A, gotoCastPos);
		yield return moveIfCannotHit;
		yield return Toils_Combat.CastVerb(TargetIndex.A).JumpIfDespawned(TargetIndex.A, startCollectCorpse);
		yield return Toils_Jump.JumpIfTargetDespawned(TargetIndex.A, startCollectCorpse);
		yield return Toils_Jump.Jump(moveIfCannotHit);
		yield return startCollectCorpse;
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		yield return Toils_Goto.GotoLoc(TargetIndex.A, PathMode.ClosestTouch).FailOnDestroyedOrForbidden(TargetIndex.A);
		yield return Toils_Haul.StartCarryThing(TargetIndex.A);
		Toil carryToSquare = Toils_Haul.CarryHauledThingToCell(TargetIndex.B);
		yield return carryToSquare;
		yield return Toils_Haul.PlaceHauledThingInSquare(TargetIndex.B, carryToSquare);
	}
}
