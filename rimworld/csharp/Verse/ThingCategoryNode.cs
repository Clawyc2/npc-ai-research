using System.Collections.Generic;

namespace Verse;

public class ThingCategoryNode : HierarchyNode
{
	public ThingCategoryDef def;

	public string Label => def.label;

	public IEnumerable<ThingCategoryNode> ThisAndChildNodes
	{
		get
		{
			foreach (ThingCategoryDef other in def.ThisAndChildCategoryDefs)
			{
				yield return other.node;
			}
		}
	}

	public IEnumerable<ThingCategoryNode> ChildCategoryNodes
	{
		get
		{
			foreach (ThingCategoryDef other in def.childCategories)
			{
				yield return other.node;
			}
		}
	}

	public ThingCategoryNode(ThingCategoryDef def)
	{
		this.def = def;
	}
}
