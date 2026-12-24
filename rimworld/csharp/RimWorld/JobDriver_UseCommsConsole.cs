using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobDriver_UseCommsConsole : JobDriver
{
	public JobDriver_UseCommsConsole(Pawn pawn)
		: base(pawn)
	{
	}

	protected override IEnumerable<Toil> MakeNewToils()
	{
		yield return Toils_Reserve.Reserve(TargetIndex.A, ReservationType.Use);
		yield return Toils_Goto.GotoLoc(TargetIndex.A, PathMode.InteractionSquare).FailOn(delegate(Toil to)
		{
			Building_CommsConsole building_CommsConsole2 = (Building_CommsConsole)to.actor.jobs.curJob.GetTarget(TargetIndex.A).Thing;
			return !building_CommsConsole2.CanUseCommsNow;
		});
		yield return new Toil
		{
			initAction = delegate
			{
				Toil openComms;
				Pawn actor = openComms.actor;
				Building_CommsConsole building_CommsConsole = (Building_CommsConsole)actor.jobs.curJob.GetTarget(TargetIndex.A).Thing;
				if (building_CommsConsole.CanUseCommsNow)
				{
					actor.jobs.curJob.commTarget.TryOpenComms(actor);
				}
			}
		};
	}
}
