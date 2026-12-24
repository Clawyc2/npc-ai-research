using System.Collections.Generic;
using System.Linq;
using Verse.AI;

namespace Verse;

public static class CompressibilityDecider
{
	private const int NewlineInterval = 140;

	private static HashSet<Thing> referencedThings = new HashSet<Thing>();

	public static void DetermineReferences()
	{
		referencedThings.Clear();
		foreach (Thing item in Find.DesignationManager.allDesignations.Select((Designation des) => des.target.Thing))
		{
			referencedThings.Add(item);
		}
		foreach (Thing item2 in Find.Reservations.reservations.Select((ThingReservation res) => res.target.Thing))
		{
			referencedThings.Add(item2);
		}
		foreach (Pawn allPawn in Find.ListerPawns.AllPawns)
		{
			Job curJob = allPawn.jobs.curJob;
			if (curJob != null)
			{
				if (curJob.targetA.HasThing)
				{
					referencedThings.Add(curJob.targetA.Thing);
				}
				if (curJob.targetB.HasThing)
				{
					referencedThings.Add(curJob.targetB.Thing);
				}
				if (curJob.targetC.HasThing)
				{
					referencedThings.Add(curJob.targetC.Thing);
				}
			}
		}
	}

	public static bool IsSaveCompressible(this Thing t)
	{
		if (Scribe.writingForDebug)
		{
			return false;
		}
		if (!t.def.saveCompressible)
		{
			return false;
		}
		if (t.def.useStandardHealth && t.health != t.def.maxHealth)
		{
			return false;
		}
		if (t.holder != null)
		{
			return false;
		}
		if (referencedThings.Contains(t))
		{
			return false;
		}
		return true;
	}
}
