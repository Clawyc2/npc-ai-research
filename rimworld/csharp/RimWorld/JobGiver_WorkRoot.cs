using System;
using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public class JobGiver_WorkRoot : ThinkNode_JobGiver
{
	public bool onlyEmergencyWork;

	private List<WorkGiver> workGivers = new List<WorkGiver>();

	public IEnumerable<WorkGiver> AllWorkGivers => workGivers;

	public override void ResolveReferences()
	{
		base.ResolveReferences();
		foreach (WorkGiverDef item2 in DefDatabase<WorkGiverDef>.AllDefs.OrderByDescending((WorkGiverDef d) => d.priorityInType))
		{
			WorkGiver item = (WorkGiver)Activator.CreateInstance(item2.giverClass, item2);
			workGivers.Add(item);
		}
	}

	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		foreach (WorkTypeDef item in pawn.workSettings.ActiveWorkTypesByPriority)
		{
			if (item.emergency != onlyEmergencyWork && !item.mixedEmergency)
			{
				continue;
			}
			int num = -999;
			TargetPack targetPack = TargetPack.Invalid;
			WorkGiver workGiver = null;
			for (int i = 0; i < workGivers.Count; i++)
			{
				WorkGiver giver = workGivers[i];
				if (giver.def.workType != item)
				{
					continue;
				}
				bool flag = item.emergency;
				if (giver.def.forceNoEmergency)
				{
					flag = false;
				}
				if (flag != onlyEmergencyWork)
				{
					continue;
				}
				if (giver.def.priorityInType != num && targetPack.Valid)
				{
					break;
				}
				try
				{
					if (giver.def.scanThings)
					{
						Predicate<Thing> predicate = (Thing t) => !t.IsForbidden(pawn.Faction) && giver.StartingJobForOn(pawn, t) != null;
						Predicate<Thing> validator = predicate;
						Thing thing = GenClosest.ClosestThingReachable(pawn.Position, giver.PotentialWorkThingRequest, giver.PathMode, RegionTraverseParameters.For(pawn), 9999f, validator, giver.PotentialWorkThingsGlobal);
						if (thing != null)
						{
							targetPack = thing;
							workGiver = giver;
						}
					}
					if (giver.def.scanCells)
					{
						IntVec3 position = pawn.Position;
						float num2 = 99999f;
						foreach (IntVec3 item2 in giver.PotentialWorkLocsGlobal)
						{
							float lengthHorizontalSquared = (item2 - position).LengthHorizontalSquared;
							if (lengthHorizontalSquared < num2 && giver.StartingJobOn(pawn, item2) != null)
							{
								targetPack = item2;
								workGiver = giver;
								num2 = lengthHorizontalSquared;
							}
						}
					}
					num = giver.def.priorityInType;
				}
				catch (Exception ex)
				{
					Log.Error(string.Concat(pawn, " threw exception in WorkGiver ", giver.def.defName, ": ", ex.ToString()));
				}
			}
			if (targetPack.Valid)
			{
				pawn.MindState.lastGivenWorkType = item;
				if (targetPack.HasThing)
				{
					return workGiver.StartingJobForOn(pawn, targetPack.Thing);
				}
				return workGiver.StartingJobOn(pawn, targetPack.Loc);
			}
		}
		return null;
	}

	public void StartPrioritizedWorkOn(Pawn pawn, Job job, WorkTypeDef wt)
	{
		job.playerForced = true;
		pawn.MindState.lastGivenWorkType = wt;
		pawn.playerController.QueueJob(job);
		pawn.jobs.EndCurrentJob(JobCondition.ForcedInterrupt);
	}
}
