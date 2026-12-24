using Verse;

namespace RimWorld;

public class Thought_Observation : Thought
{
	public int targetHash;

	public Thought_Observation()
	{
	}

	public Thought_Observation(ThoughtDef def, Thing target)
		: base(def)
	{
		targetHash = target.GetHashCode();
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref targetHash, "targetHash", 0);
	}
}
