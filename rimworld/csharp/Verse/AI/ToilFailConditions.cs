using System;
using RimWorld;

namespace Verse.AI;

public static class ToilFailConditions
{
	public static Toil FailOn(this Toil toil, Func<Toil, bool> condition)
	{
		toil.AddEndCondition(() => condition(toil) ? JobCondition.Incompletable : JobCondition.Ongoing);
		return toil;
	}

	public static T FailOn<T>(this T f, Func<bool> condition) where T : JobEndable
	{
		f.AddEndCondition(() => condition() ? JobCondition.Incompletable : JobCondition.Ongoing);
		return f;
	}

	public static T FailOnDestroyed<T>(this T f, TargetIndex ind) where T : JobEndable
	{
		f.AddEndCondition(() => f.GetActor().jobs.curJob.GetTarget(ind).Thing.Destroyed ? JobCondition.Incompletable : JobCondition.Ongoing);
		return f;
	}

	public static T FailOnDespawned<T>(this T f, TargetIndex ind) where T : JobEndable
	{
		f.AddEndCondition(() => (!f.GetActor().jobs.curJob.GetTarget(ind).Thing.SpawnedInWorld) ? JobCondition.Incompletable : JobCondition.Ongoing);
		return f;
	}

	public static T FailOnDespawnedIfNonNull<T>(this T f, TargetIndex ind) where T : JobEndable
	{
		f.AddEndCondition(delegate
		{
			Thing thing = f.GetActor().jobs.curJob.GetTarget(ind).Thing;
			if (thing == null)
			{
				return JobCondition.Ongoing;
			}
			return (!thing.SpawnedInWorld) ? JobCondition.Incompletable : JobCondition.Ongoing;
		});
		return f;
	}

	public static T EndOnDespawned<T>(this T f, TargetIndex ind, JobCondition endCondition = JobCondition.Incompletable) where T : JobEndable
	{
		f.AddEndCondition(() => (!f.GetActor().jobs.curJob.GetTarget(ind).Thing.SpawnedInWorld) ? endCondition : JobCondition.Ongoing);
		return f;
	}

	public static T FailOnForbidden<T>(this T f, TargetIndex ind) where T : JobEndable
	{
		f.AddEndCondition(delegate
		{
			Pawn actor = f.GetActor();
			if (!actor.IsColonist)
			{
				return JobCondition.Ongoing;
			}
			return actor.jobs.curJob.GetTarget(ind).Thing.IsForbidden(actor.Faction) ? JobCondition.Incompletable : JobCondition.Ongoing;
		});
		return f;
	}

	public static T FailOnDespawnedOrForbidden<T>(this T f, TargetIndex ind) where T : JobEndable
	{
		f.FailOnDespawned(ind);
		f.FailOnForbidden(ind);
		return f;
	}

	public static T FailOnDestroyedOrForbidden<T>(this T f, TargetIndex ind) where T : JobEndable
	{
		f.FailOnDestroyed(ind);
		f.FailOnForbidden(ind);
		return f;
	}

	public static T FailOnThingMissingDesignation<T>(this T f, TargetIndex ind, DesignationDef desDef) where T : JobEndable
	{
		f.AddEndCondition(() => (Find.DesignationManager.DesignationOn(f.GetActor().jobs.curJob.GetTarget(ind).Thing, desDef) == null) ? JobCondition.Incompletable : JobCondition.Ongoing);
		return f;
	}

	public static T FailOnBurningImmobile<T>(this T f, TargetIndex ind) where T : JobEndable
	{
		f.AddEndCondition(() => f.GetActor().jobs.curJob.GetTarget(ind).IsBurning() ? JobCondition.Incompletable : JobCondition.Ongoing);
		return f;
	}

	public static Toil FailOnDespawnedOrForbiddenPlacedTargets(this Toil toil)
	{
		toil.AddFailCondition(delegate
		{
			foreach (TargetPack placedTarget in toil.actor.jobs.curJob.placedTargets)
			{
				if (!placedTarget.Thing.SpawnedInWorld || placedTarget.Thing.IsForbidden(toil.actor.Faction))
				{
					return true;
				}
			}
			return false;
		});
		return toil;
	}
}
