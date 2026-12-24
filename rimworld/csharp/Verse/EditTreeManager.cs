using System.Collections.Generic;

namespace Verse;

public static class EditTreeManager
{
	private static List<EditTreeNode> roots = new List<EditTreeNode>();

	public static EditTreeNode RootOf(object obj)
	{
		foreach (EditTreeNode root in roots)
		{
			if (root.obj == obj)
			{
				return root;
			}
		}
		EditTreeNode editTreeNode = EditTreeNode.NewRootNode(obj);
		roots.Add(editTreeNode);
		return editTreeNode;
	}
}
