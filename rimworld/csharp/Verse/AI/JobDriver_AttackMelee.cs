using System.Collections.Generic;
using RimWorld;

namespace Verse.AI;

public class JobDriver_AttackMelee : JobDriver
{
	private int numMeleeAttacksLanded;

	public JobDriver_AttackMelee(Pawn pawn)
		: base(pawn)
	{
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref numMeleeAttacksLanded, "numMeleeAttacksLanded", 0);
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		Toil followAndAttack = new Toil
		{
			tickAction = delegate
			{
				Pawn actor = followAndAttack.actor;
				Job curJob = actor.jobs.curJob;
				Thing thing = curJob.GetTarget(TargetIndex.A).Thing;
				Pawn pawn = thing as Pawn;
				if (thing != actor.pather.Destination.Thing || (!base.pawn.pather.Moving && !base.pawn.natives.CanTouch(thing)))
				{
					actor.pather.StartPath(thing, PathMode.Touch);
				}
				else if (actor.natives.CanTouch(thing))
				{
					if (thing is Pawn && pawn.Incapacitated && !curJob.killIncappedTarget)
					{
						EndJobWith(JobCondition.Succeeded);
					}
					else if (actor.natives.TryMeleeAttack(thing, curJob.def.meleeMode))
					{
						numMeleeAttacksLanded++;
						if (numMeleeAttacksLanded >= curJob.maxNumMeleeAttacks)
						{
							if (curJob.def == JobDefOf.PrisonerBeatingMild || curJob.def == JobDefOf.PrisonerBeatingVicious)
							{
								if (pawn.prisoner == null)
								{
									Log.Error("Beat a prisoner without a prisoner component.");
								}
								pawn.prisoner.lastWardenVisitTime = Find.TickManager.tickCount;
							}
							EndJobWith(JobCondition.Succeeded);
						}
					}
				}
			}
		};
		followAndAttack.FailOnDespawned(TargetIndex.A);
		followAndAttack.defaultCompleteMode = ToilCompleteMode.Never;
		yield return followAndAttack;
	}
}
