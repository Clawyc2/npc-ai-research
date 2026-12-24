using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public static class FireUtility
{
	public static bool CanEverAttachFire(this Thing t)
	{
		if (t.Destroyed)
		{
			return false;
		}
		if (!t.def.Flammable)
		{
			return false;
		}
		if (t.def.category != EntityCategory.Pawn)
		{
			return false;
		}
		return true;
	}

	public static void TryStartFireIn(IntVec3 sq, float fireSize)
	{
		bool flag = false;
		List<Thing> list = Find.ThingGrid.ThingsListAt(sq);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].def.eType == EntityType.Fire)
			{
				return;
			}
			if (list[i].def.Flammable)
			{
				flag = true;
			}
		}
		if (flag)
		{
			Fire fire = (Fire)ThingMaker.MakeThing(ThingDefOf.Fire);
			fire.fireSize = fireSize;
			GenSpawn.Spawn(fire, sq, IntRot.north);
		}
	}

	public static void TryIgnite(this Thing t, float fireSize)
	{
		if (t.CanEverAttachFire() && !t.HasAttachment(EntityType.Fire))
		{
			Fire fire = ThingMaker.MakeThing(ThingDefOf.Fire) as Fire;
			fire.fireSize = fireSize;
			fire.AttachTo(t);
			GenSpawn.Spawn(fire, t.Position, IntRot.north);
			if (t is Pawn pawn)
			{
				pawn.jobs.EndCurrentJob(JobCondition.ForcedInterrupt);
			}
		}
	}

	public static bool IsBurning(this TargetPack t)
	{
		if (t.HasThing)
		{
			return t.Thing.IsBurning();
		}
		return t.Loc.IsBurning();
	}

	public static bool IsBurning(this Thing t)
	{
		if (t.Destroyed || !t.SpawnedInWorld)
		{
			return false;
		}
		if (t.def.size == IntVec2.one)
		{
			if (t.attachments != null)
			{
				for (int i = 0; i < t.attachments.Count; i++)
				{
					if (t.attachments[i].def.eType == EntityType.Fire)
					{
						return true;
					}
				}
			}
			return t.Position.IsBurning();
		}
		foreach (IntVec3 item in GenAdj.CellsOccupiedBy(t))
		{
			if (item.IsBurning())
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsBurning(this IntVec3 sq)
	{
		List<Thing> list = Find.ThingGrid.ThingsListAt(sq);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] is Fire fire && fire.parent == null)
			{
				return true;
			}
		}
		return false;
	}
}
