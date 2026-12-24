namespace Verse.AI;

public class ThinkNode_Random : ThinkNode
{
	public override JobPackage TryIssueJobPackage(Pawn pawn)
	{
		foreach (ThinkNode item in subNodes.InRandomOrder())
		{
			JobPackage jobPackage = item.TryIssueJobPackage(pawn);
			if (jobPackage != null)
			{
				return jobPackage;
			}
		}
		return null;
	}
}
