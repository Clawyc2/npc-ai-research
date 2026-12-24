using Verse.AI;

namespace Verse;

public class ThinkTreeDef : Def
{
	public ThinkNode thinkRoot;

	public string insertTag;

	public float insertPriority;

	public override void PostLoad()
	{
		base.PostLoad();
		thinkRoot.PostLoad();
	}

	public override void ResolveReferences()
	{
		base.ResolveReferences();
		thinkRoot.ResolveReferences();
	}
}
