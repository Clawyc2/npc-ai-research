using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace RimWorld;

public abstract class WorkGiver
{
	public WorkGiverDef def;

	public virtual IEnumerable<Thing> PotentialWorkThingsGlobal => null;

	public virtual ThingRequest PotentialWorkThingRequest => ThingRequest.ForGroup(ThingRequestGroup.Nothing);

	public virtual IEnumerable<IntVec3> PotentialWorkLocsGlobal
	{
		get
		{
			yield break;
		}
	}

	public virtual PathMode PathMode => PathMode.Touch;

	public WorkGiver(WorkGiverDef def)
	{
		this.def = def;
	}

	public virtual Job StartingJobForOn(Pawn pawn, Thing t)
	{
		return null;
	}

	public virtual Job StartingJobOn(Pawn pawn, IntVec3 loc)
	{
		return null;
	}
}
