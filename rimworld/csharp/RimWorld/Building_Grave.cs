using System.Collections.Generic;
using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld;

public class Building_Grave : Building_Storage
{
	private static readonly Material IconEmpty = MaterialPool.MatFrom("Things/Building/GraveEmpty");

	private static readonly Material IconFull = MaterialPool.MatFrom("Things/Building/GraveFull");

	public override void Notify_ReceivedThing(Thing newItem)
	{
		Find.MapDrawer.MapChanged(base.Position, MapChangeType.Things);
	}

	public override void Notify_LostThing(Thing newItem)
	{
		Find.MapDrawer.MapChanged(base.Position, MapChangeType.Things);
	}

	public override IEnumerable<IntVec3> AllSlotCells()
	{
		yield return base.Position;
	}

	public override Material DrawMat(IntRot rot)
	{
		Thing storable = base.Position.GetStorable();
		if (storable != null && storable is Corpse)
		{
			return IconFull;
		}
		return IconEmpty;
	}
}
