using System;
using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_Mine : JobDriver
{
	public const int BaseTicksBetweenPickHits = 100;

	private const int BaseDamagePerPickHit = 80;

	private int ticksToPickHit = -1000;

	private Effecter effecter;

	public JobDriver_Mine(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedOrForbidden(TargetIndex.A);
		this.FailOn(() => Find.DesignationManager.DesignationAt(base.TargetThingA.Position, DesignationDefOf.Mine) == null);
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.Touch);
		yield return new Toil
		{
			tickAction = delegate
			{
				Toil mine;
				Pawn actor = mine.actor;
				Thing thing = actor.jobs.curJob.GetTarget(TargetIndex.A).Thing;
				if (ticksToPickHit < -100)
				{
					ResetTicksToPickHit();
				}
				ticksToPickHit--;
				if (ticksToPickHit <= 0)
				{
					if (actor.skills != null)
					{
						actor.skills.Learn(SkillDefOf.Mining, 13f);
					}
					if (effecter == null)
					{
						effecter = EffecterDef.Named("Mine").Spawn();
					}
					effecter.Trigger(actor, thing);
					int num = 80;
					if (Find.ResearchManager.IsFinished(ResearchProjectDef.Named("PneumaticPicks")))
					{
						num = (int)Math.Round((float)num * 1.2f);
					}
					DamageInfo dinfo = new DamageInfo(part: new BodyPartDamageInfo(BodyPartHeight.Top, BodyPartDepth.Outside), def: DamageTypeDefOf.Mining, amount: num, instigator: mine.actor);
					thing.TakeDamage(dinfo);
					if (thing.Destroyed)
					{
						Find.TerrainGrid.SetTerrain(thing.Position, DefDatabase<TerrainDef>.GetNamed("RoughHewnRock"));
						BeginNextToil();
					}
					else
					{
						ResetTicksToPickHit();
					}
				}
			},
			defaultCompleteMode = ToilCompleteMode.Never
		};
	}

	private void ResetTicksToPickHit()
	{
		float num = SkillNeedDef.Named("MiningSpeed").FactorFor(pawn);
		num *= pawn.healthTracker.CurEffectivenessPercent;
		ticksToPickHit = (int)Math.Round(100f / num);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref ticksToPickHit, "ticksToPickHit", 0);
	}
}
