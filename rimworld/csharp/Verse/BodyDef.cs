using System.Collections.Generic;
using System.Linq;

namespace Verse;

public class BodyDef : Def
{
	public BodyDefPart corePart;

	[Unsaved]
	private int curIndex;

	[Unsaved]
	private HashSet<string> groups = new HashSet<string>();

	[Unsaved]
	private Queue<BodyDefPart> partsQueue = new Queue<BodyDefPart>();

	public IEnumerable<string> GetActivityGroups(PawnActivity activity)
	{
		groups.Clear();
		foreach (BodyDefPart part in GetParts())
		{
			foreach (Pair<PawnActivity, string> ac in part.def.Activities)
			{
				if (ac.First == activity)
				{
					groups.Add(ac.Second);
				}
			}
		}
		foreach (string group in groups)
		{
			yield return group;
		}
	}

	public IEnumerable<BodyDefPart> GetParts(PawnActivity activity, string activityGroup)
	{
		foreach (BodyDefPart part in GetParts())
		{
			foreach (Pair<PawnActivity, string> ac in part.def.Activities)
			{
				if (ac.First == activity && ac.Second == activityGroup)
				{
					yield return part;
					break;
				}
			}
		}
	}

	public IEnumerable<BodyDefPart> GetParts()
	{
		partsQueue.Clear();
		partsQueue.Enqueue(corePart);
		while (partsQueue.Count != 0)
		{
			BodyDefPart node = partsQueue.Dequeue();
			for (int i = 0; i < node.parts.Count; i++)
			{
				partsQueue.Enqueue(node.parts[i]);
			}
			yield return node;
		}
	}

	public BodyDefPart GetPart(int index)
	{
		return (from x in GetParts()
			where x.index == index
			select x).FirstOrDefault();
	}

	public override void ResolveReferences()
	{
		if (corePart != null)
		{
			curIndex = 0;
			UpdateParent(corePart);
			UpdateCoverage(corePart);
			UpdateLocation(corePart);
			UpdateIndex(corePart);
		}
	}

	private void UpdateParent(BodyDefPart node)
	{
		for (int i = 0; i < node.parts.Count; i++)
		{
			node.parts[i].parent = node;
			UpdateParent(node.parts[i]);
		}
	}

	private void UpdateCoverage(BodyDefPart node)
	{
		node.absoluteCoverage = 1f;
		if (node.parent != null)
		{
			node.absoluteCoverage = node.parent.absoluteCoverage * node.coverage;
		}
		node.fleshCoverage = 1f;
		for (int i = 0; i < node.parts.Count; i++)
		{
			node.fleshCoverage -= node.parts[i].coverage;
		}
		node.absoluteFleshCoverage = node.absoluteCoverage * node.fleshCoverage;
		for (int j = 0; j < node.parts.Count; j++)
		{
			UpdateCoverage(node.parts[j]);
		}
	}

	private void UpdateLocation(BodyDefPart node)
	{
		if (node.height == BodyPartHeight.Inherit)
		{
			node.height = BodyPartHeight.Middle;
		}
		if (node.depth == BodyPartDepth.Inherit)
		{
			node.depth = BodyPartDepth.Outside;
		}
		for (int i = 0; i < node.parts.Count; i++)
		{
			if (node.parts[i].height == BodyPartHeight.Inherit)
			{
				node.parts[i].height = node.height;
			}
			if (node.parts[i].depth == BodyPartDepth.Inherit)
			{
				node.parts[i].depth = node.depth;
			}
			UpdateLocation(node.parts[i]);
		}
	}

	private void UpdateIndex(BodyDefPart node)
	{
		node.index = curIndex;
		curIndex++;
		for (int i = 0; i < node.parts.Count; i++)
		{
			UpdateIndex(node.parts[i]);
		}
	}
}
