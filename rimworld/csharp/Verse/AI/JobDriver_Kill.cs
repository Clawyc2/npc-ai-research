using System.Collections.Generic;

namespace Verse.AI;

public class JobDriver_Kill : JobDriver
{
	private const TargetIndex VictimInd = TargetIndex.A;

	public JobDriver_Kill(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.EndOnDespawned(TargetIndex.A, JobCondition.Succeeded);
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		yield return Toils_Combat.SetJobToUseToBestAttackVerb();
		Toil gotoCastPos = Toils_Combat.GotoCastPosition(TargetIndex.A);
		yield return gotoCastPos;
		Toil jumpIfCannotHit = Toils_Jump.JumpIfCannotHitTarget(TargetIndex.A, gotoCastPos);
		yield return jumpIfCannotHit;
		yield return Toils_Combat.CastVerb(TargetIndex.A);
		yield return Toils_Jump.Jump(jumpIfCannotHit);
	}
}
