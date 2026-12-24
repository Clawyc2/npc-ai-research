using System.Collections.Generic;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace RimWorld;

public abstract class JobDriver_PlantWork : JobDriver
{
	private float harvestWorkDone;

	protected float xpGain;

	public JobDriver_PlantWork(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedOrForbidden(TargetIndex.A);
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.Touch);
		Toil cutToil = new Toil
		{
			tickAction = delegate
			{
				Pawn actor = cutToil.actor;
				float num = SkillNeedDef.Named("SowingHarvestingSpeed").FactorFor(actor);
				num *= actor.healthTracker.CurEffectivenessPercent;
				float num2 = 1f * num;
				Plant plant = (Plant)actor.jobs.curJob.GetTarget(TargetIndex.A).Thing;
				harvestWorkDone += num2;
				if (harvestWorkDone >= plant.def.plant.harvestWork)
				{
					if (plant.def.plant.harvestedThingDef != null)
					{
						int num3 = plant.YieldNow();
						if (num3 > 0)
						{
							Thing thing = ThingMaker.MakeThing(plant.def.plant.harvestedThingDef);
							thing.stackCount = num3;
							GenPlace.TryPlaceThing(thing, actor.Position, ThingPlaceMode.Near);
						}
					}
					plant.PlantCollected();
					plant.def.plant.harvestFinishSound.PlayOneShot(actor);
					harvestWorkDone = 0f;
					BeginNextToil();
				}
			}
		};
		cutToil.FailOnDestroyedOrForbidden(TargetIndex.A);
		cutToil.defaultCompleteMode = ToilCompleteMode.Never;
		cutToil.WithEffect("Harvest", TargetIndex.A);
		cutToil.WithSustainer(() => cutToil.actor.jobs.curJob.GetTarget(TargetIndex.A).Thing.def.plant.harvestingSound);
		yield return cutToil;
		yield return Toils_Misc.Learn(SkillDefOf.Growing, xpGain);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref harvestWorkDone, "cutWorkDone", 0f);
	}
}
