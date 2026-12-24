using Verse;
using Verse.AI;

namespace RimWorld;

public static class BuildingTrashUtility
{
	private const int AttackJobTimeLimit = 1000;

	public static bool IsGoodTrashTargetFor(Building b, Pawn pawn)
	{
		if (b.def.eType == EntityType.BuildingInert || b.def.eType == EntityType.Building_PowerConduit)
		{
			return false;
		}
		if (!b.def.useStandardHealth || !pawn.CanReach(b, PathMode.Touch) || b.IsBurning())
		{
			return false;
		}
		if (!pawn.HostileTo(b))
		{
			return false;
		}
		return true;
	}

	public static Job AttackJobOnFor(Building b, Pawn pawn)
	{
		Job job = null;
		if (Rand.Value < 0.7f)
		{
			foreach (Verb allEquipmentVerb in pawn.equipment.AllEquipmentVerbs)
			{
				if (allEquipmentVerb.verbProps.ai_IsBuildingDestroyer)
				{
					job = new Job(JobDefOf.UseVerbOnThing, b);
					job.verbToUse = allEquipmentVerb;
					break;
				}
			}
		}
		float value = Rand.Value;
		if (value < 0.7f && b.def.Flammable)
		{
			job = new Job(JobDefOf.Ignite, b);
		}
		else if (job == null)
		{
			job = new Job(JobDefOf.AttackMelee, b);
		}
		job.TimeLimit = 1000;
		return job;
	}
}
