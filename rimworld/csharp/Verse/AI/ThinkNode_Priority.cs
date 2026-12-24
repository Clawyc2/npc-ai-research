namespace Verse.AI;

public class ThinkNode_Priority : ThinkNode
{
	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		int count = subNodes.Count;
		for (int i = 0; i < count; i++)
		{
			JobPackage jobPackage = subNodes[i].TryIssueJobPackage(pawn);
			if (jobPackage != null)
			{
				return jobPackage;
			}
		}
		return null;
	}
}
