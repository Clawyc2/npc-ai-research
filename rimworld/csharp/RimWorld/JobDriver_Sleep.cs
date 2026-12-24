using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_Sleep : JobDriver
{
	private const int TicksBetweenSleepZs = 100;

	private const float GroundRestEffectiveness = 0.75f;

	private int ticksToSleepZ;

	private bool sleepingInt;

	public bool CurrentlySleeping => sleepingInt;

	public JobDriver_Sleep(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		if (pawn.jobs.curJob.targetA.HasThing)
		{
			this.FailOnDestroyedOrForbidden(TargetIndex.A);
			this.FailOn(() => ((Building_Bed)pawn.CurJob.GetTarget(TargetIndex.A).Thing).ForPrisoners != (pawn.JailerFaction != null));
			this.FailOn(delegate
			{
				Building_Bed building_Bed2 = (Building_Bed)pawn.CurJob.GetTarget(TargetIndex.A).Thing;
				if (building_Bed2.Medical)
				{
					if (building_Bed2.CurSleeper != null && building_Bed2.CurSleeper != pawn)
					{
						return true;
					}
				}
				else if (building_Bed2.owner != pawn)
				{
					return true;
				}
				return false;
			});
			this.FailOn(() => !pawn.healthTracker.CanUseMedicalBed && ((Building_Bed)pawn.CurJob.GetTarget(TargetIndex.A).Thing).Medical);
			yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Use);
			yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.OnSquare);
		}
		else
		{
			yield return Toils_Goto.GotoLoc(TargetIndex.A, PathMode.OnSquare);
		}
		yield return new Toil
		{
			tickAction = delegate
			{
				sleepingInt = true;
				Toil interact;
				Pawn actor = interact.actor;
				Job curJob = actor.jobs.curJob;
				Building_Bed building_Bed = (Building_Bed)curJob.GetTarget(TargetIndex.A).Thing;
				if (building_Bed != null && !building_Bed.Medical && building_Bed.owner != actor)
				{
					if (actor.Incapacitated)
					{
						actor.Position = GenCellFinder.RandomStandableClosewalkCellNear(actor.Position, 1);
					}
					actor.jobs.EndCurrentJob(JobCondition.Incompletable);
				}
				else
				{
					if (Find.TickManager.tickCount % 750 == 0)
					{
						if (RoomQuery.RoomAt(actor.Position).TouchesMapEdge)
						{
							actor.psychology.thoughts.TryGainThought(ThoughtDef.Named("SleptOutside"));
						}
						if (building_Bed == null || building_Bed.def.costList.Count == 0)
						{
							actor.psychology.thoughts.TryGainThought(ThoughtDef.Named("SleptOnGround"));
						}
					}
					float restEffectiveness = building_Bed?.def.building.bed_RestEffectiveness ?? 0.75f;
					actor.rest.Rest.TickResting(restEffectiveness);
					if (building_Bed != null && Find.TickManager.tickCount % building_Bed.def.building.bed_HealTickInterval == 0 && actor.healthTracker.bodyModel.GetNaturallyHealedInjuredParts().Any() && actor.food != null && !actor.food.Food.Starving)
					{
						actor.TakeDamage(new DamageInfo(part: new BodyPartDamageInfo(actor.healthTracker.bodyModel.GetNaturallyHealedInjuredParts().RandomElement(), canMissBodyPart: false, actor.healthTracker.bodyModel.NaturallyHealedLocalInjuriesDefs.ToList()), def: DamageTypeDefOf.Healing, amount: 1, instigator: null));
						if (!actor.healthTracker.bodyModel.GetNaturallyHealedInjuredParts().Any())
						{
							Messages.Message("MessageFullyHealed".Translate(actor.Label), MessageSound.Benefit);
						}
					}
					ticksToSleepZ--;
					if (ticksToSleepZ <= 0)
					{
						if (!actor.rest.DoneResting)
						{
							MoteMaker.ThrowSleepZ(actor.Position);
						}
						if (actor.healthTracker.bodyModel.GetNaturallyHealedInjuredParts().Any())
						{
							MoteMaker.ThrowHealingCross(actor.Position);
						}
						ticksToSleepZ = 100;
					}
					if (!actor.Incapacitated && actor.rest.DoneResting && (building_Bed == null || !actor.healthTracker.CanUseMedicalBed || !building_Bed.Medical || (curJob.getOutOfMedBedIfTreated && building_Bed.Medical && !actor.healthTracker.CanApplyMedicine)))
					{
						actor.jobs.EndCurrentJob(JobCondition.Incompletable);
					}
				}
			},
			defaultCompleteMode = ToilCompleteMode.Never
		};
	}
}
