using Verse;
using Verse.AI;

namespace RimWorld;

public static class Toils_Construct
{
	public static Toil MakeFrameFromBlueprintIfNecessary(TargetIndex blueTarget)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Job curJob = actor.jobs.curJob;
			if (curJob.GetTarget(blueTarget).Thing is Blueprint blueprint)
			{
				bool jobEnded;
				Frame frame = TryReplaceBlueprint(actor, blueprint, out jobEnded);
				if (frame != null)
				{
					curJob.SetTarget(blueTarget, frame);
					actor.Reserve(frame, ReservationType.Total);
				}
				if (!jobEnded)
				{
				}
			}
		};
		return toil;
	}

	private static Frame TryReplaceBlueprint(Pawn actor, Blueprint blueprint, out bool jobEnded)
	{
		jobEnded = false;
		if (blueprint.BlockingThingExcept(actor) != null)
		{
			actor.jobs.EndCurrentJob(JobCondition.Incompletable);
			jobEnded = true;
			return null;
		}
		Thing thing = blueprint.BlockingThing();
		if (thing != null)
		{
			Log.Error(string.Concat(actor, "tried to replace with frame on ", blueprint, " which is blocked by ", thing));
			if (thing != actor)
			{
				return null;
			}
		}
		blueprint.Destroy();
		return ConstructionUtility.PlaceBuildingFrameOf(blueprint.def.entityDefToBuild, blueprint.Position, blueprint.rotation, actor.Faction);
	}

	public static Toil DeconstructTarget()
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			Pawn actor = toil.actor;
			Thing thing = actor.jobs.curJob.targetA.Thing;
			thing.Destroy(DestroyMode.Deconstruct);
			Find.DesignationManager.RemoveAllDesignationsOn(thing);
		};
		toil.defaultCompleteMode = ToilCompleteMode.Instant;
		return toil;
	}
}
