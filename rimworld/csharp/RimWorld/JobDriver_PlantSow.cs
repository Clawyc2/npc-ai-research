using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_PlantSow : JobDriver
{
	private float sowWorkDone;

	public JobDriver_PlantSow(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Sow);
		yield return Toils_Goto.GotoLoc(TargetIndex.A, PathMode.Touch);
		Toil sowToil = new Toil
		{
			initAction = delegate
			{
				base.TargetThingA = GenSpawn.Spawn(base.CurJob.plantDefToSow, base.TargetLocA);
				((Plant)base.TargetThingA).growthPercent = 0f;
			},
			tickAction = delegate
			{
				Pawn actor = sowToil.actor;
				float num = SkillNeedDef.Named("SowingHarvestingSpeed").FactorFor(actor);
				num *= actor.healthTracker.CurEffectivenessPercent;
				float num2 = num;
				Plant plant2 = (Plant)actor.jobs.curJob.GetTarget(TargetIndex.A).Thing;
				if (plant2.LifeStage != 0)
				{
					Log.Error(string.Concat(this, " getting sowing work while not in Sowing life stage."));
				}
				sowWorkDone += num2;
				if (sowWorkDone >= plant2.def.plant.sowWork)
				{
					plant2.growthPercent = 0.05f;
					BeginNextToil();
				}
			},
			defaultCompleteMode = ToilCompleteMode.Never
		};
		sowToil.FailOnDestroyedOrForbidden(TargetIndex.A);
		sowToil.WithEffect("Sow", TargetIndex.A);
		sowToil.WithSustainer(() => SoundDef.Named("Interact_Sow"));
		sowToil.AddFinishAction(delegate
		{
			if (base.TargetThingA != null)
			{
				Plant plant = (Plant)sowToil.actor.CurJob.GetTarget(TargetIndex.A).Thing;
				if (sowWorkDone < plant.def.plant.sowWork)
				{
					base.TargetThingA.Destroy();
				}
			}
		});
		yield return sowToil;
		yield return Toils_Misc.Learn(SkillDefOf.Growing, 25f);
	}
}
