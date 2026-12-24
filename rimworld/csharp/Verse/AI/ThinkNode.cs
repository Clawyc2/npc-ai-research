using System.Collections.Generic;

namespace Verse.AI;

public abstract class ThinkNode
{
	public List<ThinkNode> subNodes = new List<ThinkNode>();

	public IEnumerable<ThinkNode> WholeSubtree
	{
		get
		{
			for (int i = 0; i < subNodes.Count; i++)
			{
				foreach (ThinkNode item in subNodes[i].WholeSubtree)
				{
					yield return item;
				}
				yield return subNodes[i];
			}
		}
	}

	public abstract JobPackage TryIssueJobPackage(Pawn pawn);

	public virtual void PostLoad()
	{
		foreach (ThinkNode subNode in subNodes)
		{
			subNode.PostLoad();
		}
	}

	public virtual void ResolveReferences()
	{
		foreach (ThinkNode subNode in subNodes)
		{
			subNode.ResolveReferences();
		}
	}
}
