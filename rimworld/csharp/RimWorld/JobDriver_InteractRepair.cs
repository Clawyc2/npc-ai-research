using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_InteractRepair : JobDriver
{
	private const int HealthPerRepair = 1;

	private const float TicksBetweenRepairs = 7f;

	protected float ticksToNextRepair;

	public JobDriver_InteractRepair(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedOrForbidden(TargetIndex.A);
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.Touch);
		Toil repair = new Toil
		{
			tickAction = delegate
			{
				Pawn actor = repair.actor;
				actor.skills.Learn(SkillDefOf.Construction, 0.7f);
				float num = SkillNeedDef.Named("ConstructionSpeed").FactorFor(actor);
				num *= actor.healthTracker.CurEffectivenessPercent;
				ticksToNextRepair -= num;
				if (ticksToNextRepair <= 0f)
				{
					ticksToNextRepair = 7f;
					base.TargetThingA.health++;
					if (base.TargetThingA.health > base.TargetThingA.def.maxHealth)
					{
						base.TargetThingA.health = base.TargetThingA.def.maxHealth;
					}
					if (base.TargetThingA.health == base.TargetThingA.def.maxHealth)
					{
						actor.jobs.EndCurrentJob(JobCondition.Succeeded);
					}
				}
			}
		};
		repair.WithEffect(base.TargetThingA.def.repairEffect, TargetIndex.A);
		repair.defaultCompleteMode = ToilCompleteMode.Never;
		yield return repair;
	}
}
