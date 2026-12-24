using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_ConstructFinishFrame : JobDriver
{
	private const int JobEndInterval = 5000;

	public JobDriver_ConstructFinishFrame(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.Touch).FailOnDestroyedOrForbidden(TargetIndex.A);
		Toil build = new Toil
		{
			tickAction = delegate
			{
				Pawn actor = build.actor;
				Frame frame = (Frame)actor.jobs.curJob.GetTarget(TargetIndex.A).Thing;
				actor.skills.Learn(SkillDefOf.Construction, 0.7f);
				float num = SkillNeedDef.Named("ConstructionSpeed").FactorFor(actor);
				num *= actor.healthTracker.CurEffectivenessPercent;
				frame.workDone += num;
				if (frame.WorkLeft <= 0f)
				{
					frame.CompleteConstruction();
					BeginNextToil();
				}
			}
		};
		build.WithEffect(() => build.actor.jobs.curJob.GetTarget(TargetIndex.A).Thing.def.constructionEffect, TargetIndex.A);
		build.FailOnDestroyedOrForbidden(TargetIndex.A);
		build.defaultCompleteMode = ToilCompleteMode.Delay;
		build.defaultDuration = 5000;
		yield return build;
	}
}
