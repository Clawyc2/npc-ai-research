using System.Collections.Generic;

namespace Verse.AI;

public class JobDriver_AttackStatic : JobDriver
{
	private bool startedIncapacitated;

	public JobDriver_AttackStatic(Pawn pawn)
		: base(pawn)
	{
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref startedIncapacitated, "startedIncapacitated", defaultValue: false);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return new Toil
		{
			initAction = delegate
			{
				if (base.TargetThingA is Pawn pawn2)
				{
					startedIncapacitated = pawn2.Incapacitated;
				}
				pawn.pather.StopDead();
			},
			tickAction = delegate
			{
				if (base.TargetA.HasThing)
				{
					Pawn pawn = base.TargetA.Thing as Pawn;
					if (base.TargetA.Thing.Destroyed || (pawn != null && !startedIncapacitated && pawn.Incapacitated))
					{
						EndJobWith(JobCondition.Succeeded);
						return;
					}
				}
				base.pawn.equipment.TryStartAttack(base.TargetA);
			},
			defaultCompleteMode = ToilCompleteMode.Never
		};
	}
}
