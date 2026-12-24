using System.Collections.Generic;

namespace Verse;

public static class ThingCategoryNodeDatabase
{
	public static bool initialized;

	private static ThingCategoryNode rootNode;

	public static IEnumerable<ThingCategoryNode> AllThingCategoryNodes => rootNode.ThisAndChildNodes;

	public static ThingCategoryNode RootNode => rootNode;

	public static void Clear()
	{
		rootNode = null;
		initialized = false;
	}

	public static void FinalizeInit()
	{
		rootNode = DefDatabase<ThingCategoryDef>.GetNamed("Root").node;
		foreach (ThingCategoryDef allDef in DefDatabase<ThingCategoryDef>.AllDefs)
		{
			if (allDef.parent != null)
			{
				allDef.parent.childCategories.Add(allDef);
			}
		}
		SetNestLevelRecursive(rootNode, 0);
		foreach (ThingDef allDef2 in DefDatabase<ThingDef>.AllDefs)
		{
			foreach (ThingCategoryDef storeCategory in allDef2.storeCategories)
			{
				storeCategory.AddChildThingDef(allDef2);
			}
		}
		foreach (SpecialThingFilterDef allDef3 in DefDatabase<SpecialThingFilterDef>.AllDefs)
		{
			allDef3.parentCategory.AddChildSpecialThingFilterDef(allDef3);
		}
		rootNode.def.childCategories[0].node.isOpen = true;
		initialized = true;
	}

	private static void SetNestLevelRecursive(ThingCategoryNode node, int nestLevel)
	{
		foreach (ThingCategoryDef childCategory in node.def.childCategories)
		{
			childCategory.node.nestLevel = nestLevel;
			SetNestLevelRecursive(childCategory.node, nestLevel + 1);
		}
	}
}
