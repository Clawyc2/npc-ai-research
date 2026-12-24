using Verse;
using Verse.AI;

namespace RimWorld;

public class Drafter : Saveable
{
	public Pawn pawn;

	private bool draftedInt;

	private AutoUndrafter autoUndrafter;

	public bool Drafted
	{
		get
		{
			return draftedInt;
		}
		set
		{
			if (value != draftedInt)
			{
				draftedInt = value;
				if (pawn.jobs.curJob != null && !pawn.HasAttachment(EntityType.Fire))
				{
					pawn.jobs.EndCurrentJob(JobCondition.ForcedInterrupt);
				}
			}
		}
	}

	public Drafter(Pawn pawn)
	{
		this.pawn = pawn;
		autoUndrafter = new AutoUndrafter(pawn);
	}

	public void DrafterTick()
	{
		autoUndrafter.AutoUndraftTick();
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref draftedInt, "drafted", defaultValue: false);
		Scribe_Deep.LookDeep(ref autoUndrafter, "autoUndrafter", pawn);
	}
}
