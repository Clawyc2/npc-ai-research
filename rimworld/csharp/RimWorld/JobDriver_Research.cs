using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_Research : JobDriver
{
	private const int JobEndInterval = 4000;

	public JobDriver_Research(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedOrForbidden(TargetIndex.A);
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Use);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.InteractionSquare);
		Toil research = new Toil
		{
			tickAction = delegate
			{
				Pawn actor = research.actor;
				float num = SkillNeedDef.Named("ResearchSpeed").FactorFor(actor);
				num *= actor.healthTracker.CurEffectivenessPercent;
				Find.ResearchManager.MakeProgress(num);
				actor.skills.Learn(SkillDefOf.Research, 0.22f);
			}
		};
		research.FailOn(() => Find.ResearchManager.currentProj == null);
		research.WithEffect("Research", TargetIndex.A);
		research.defaultCompleteMode = ToilCompleteMode.Delay;
		research.defaultDuration = 4000;
		yield return research;
	}
}
