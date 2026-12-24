using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld.SquadAI;

public class State_PanicFlee : State
{
	public override void Init()
	{
		base.Init();
		foreach (Pawn item in brain.ownedPawns.ToList())
		{
			item.thinker.mindState.Sanity = SanityState.PanicFlee;
			item.jobs.EndCurrentJob(JobCondition.ForcedInterrupt);
		}
	}

	public override void UpdateAllDuties()
	{
	}
}
