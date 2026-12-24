using System.Collections.Generic;

namespace Verse;

public class ThingCategoryDef : Def
{
	public ThingCategoryDef parent;

	public List<ThingCategoryDef> childCategories = new List<ThingCategoryDef>();

	public List<ThingDef> childThingDefs = new List<ThingDef>();

	public List<SpecialThingFilterDef> childSpecialFilters = new List<SpecialThingFilterDef>();

	public ThingCategoryNode node;

	public IEnumerable<ThingCategoryDef> ThisAndChildCategoryDefs
	{
		get
		{
			yield return this;
			foreach (ThingCategoryDef child in childCategories)
			{
				foreach (ThingCategoryDef thisAndChildCategoryDef in child.ThisAndChildCategoryDefs)
				{
					yield return thisAndChildCategoryDef;
				}
			}
		}
	}

	public IEnumerable<ThingDef> DescendantThingDefs
	{
		get
		{
			foreach (ThingCategoryDef childCatDef in ThisAndChildCategoryDefs)
			{
				foreach (ThingDef childThingDef in childCatDef.childThingDefs)
				{
					yield return childThingDef;
				}
			}
		}
	}

	public IEnumerable<SpecialThingFilterDef> DescendantSpecialThingFilterDefs
	{
		get
		{
			foreach (ThingCategoryDef childCatDef in ThisAndChildCategoryDefs)
			{
				foreach (SpecialThingFilterDef childSpecialFilter in childCatDef.childSpecialFilters)
				{
					yield return childSpecialFilter;
				}
			}
		}
	}

	public override void PostLoad()
	{
		node = new ThingCategoryNode(this);
	}

	public void AddChildThingDef(ThingDef thingDef)
	{
		childThingDefs.Add(thingDef);
	}

	public void AddChildSpecialThingFilterDef(SpecialThingFilterDef sfDef)
	{
		childSpecialFilters.Add(sfDef);
	}

	public static ThingCategoryDef Named(string defName)
	{
		return DefDatabase<ThingCategoryDef>.GetNamed(defName);
	}
}
