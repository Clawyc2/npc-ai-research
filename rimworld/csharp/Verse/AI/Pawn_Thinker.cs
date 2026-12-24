namespace Verse.AI;

public class Pawn_Thinker : Saveable
{
	public Pawn pawn;

	public MindState mindState;

	public ThinkNode ThinkNodeRoot => pawn.RaceProps.thinkTree.thinkRoot;

	public Pawn_Thinker(Pawn pawn)
	{
		this.pawn = pawn;
		mindState = new MindState(pawn);
	}

	public virtual void ExposeData()
	{
		Scribe_Deep.LookDeep(ref mindState, "MindState", pawn);
	}

	public virtual void MindTick()
	{
	}

	public T GetThinkNode<T>() where T : ThinkNode
	{
		foreach (ThinkNode item in ThinkNodeRoot.WholeSubtree)
		{
			if (item is T result)
			{
				return result;
			}
		}
		Log.Warning(string.Concat(pawn, " looked for ThinkNode of type ", typeof(T), " and didn't find it."));
		return (T)null;
	}
}
