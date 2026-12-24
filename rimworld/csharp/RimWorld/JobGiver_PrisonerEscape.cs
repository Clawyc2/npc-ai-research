using Verse;
using Verse.AI;

namespace RimWorld;

public class JobGiver_PrisonerEscape : ThinkNode_JobGiver
{
	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		if (pawn.prisoner.Secure && RoomQuery.RoomAt(pawn.Position).TouchesMapEdge && ExitUtility.TryFindClosestExitSpotTo(pawn.Position, out var spot))
		{
			Messages.Message("MessagePrisonerIsEscaping".Translate(pawn.Nickname), MessageSound.SeriousAlert);
			Job job = new Job(JobDefOf.Goto, new TargetPack(spot));
			job.exitMapOnArrival = true;
			return job;
		}
		return null;
	}
}
