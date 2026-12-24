using System.Collections.Generic;
using System.Linq;

namespace Verse.AI;

public class ThinkNode_SubtreesByTag : ThinkNode
{
	public string insertTag;

	[Unsaved]
	private List<ThinkTreeDef> matchedTrees;

	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		if (matchedTrees == null)
		{
			matchedTrees = new List<ThinkTreeDef>();
			foreach (ThinkTreeDef allDef in DefDatabase<ThinkTreeDef>.AllDefs)
			{
				if (allDef.insertTag == insertTag)
				{
					matchedTrees.Add(allDef);
				}
			}
			matchedTrees = matchedTrees.OrderByDescending((ThinkTreeDef tDef) => tDef.insertPriority).ToList();
		}
		for (int i = 0; i < matchedTrees.Count; i++)
		{
			JobPackage jobPackage = matchedTrees[i].thinkRoot.TryIssueJobPackage(pawn);
			if (jobPackage != null && jobPackage.job != null)
			{
				return jobPackage;
			}
		}
		return null;
	}
}
