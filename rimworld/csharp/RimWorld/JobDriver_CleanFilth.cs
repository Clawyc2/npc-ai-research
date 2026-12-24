using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_CleanFilth : JobDriver
{
	private float cleaningWorkDone;

	public JobDriver_CleanFilth(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		this.FailOnDestroyedOrForbidden(TargetIndex.A);
		this.FailOn(() => (!Find.HomeRegionGrid.Get(base.TargetThingA.Position)) ? true : false);
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Total);
		yield return Toils_Goto.GotoThing(TargetIndex.A, PathMode.Touch);
		Toil clean = new Toil
		{
			tickAction = delegate
			{
				Filth filth = (Filth)clean.actor.jobs.curJob.GetTarget(TargetIndex.A).Thing;
				cleaningWorkDone += 1f;
				if (cleaningWorkDone > filth.def.filth.cleaningWorkToReduceThickness)
				{
					filth.ThinFilth();
					if (filth.Destroyed)
					{
						BeginNextToil();
					}
				}
			},
			defaultCompleteMode = ToilCompleteMode.Never
		};
		clean.WithEffect("Clean", TargetIndex.A);
		clean.WithSustainer(() => SoundDef.Named("Interact_CleanFilth"));
		yield return clean;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref cleaningWorkDone, "cleaningWorkDone", 0f);
	}
}
