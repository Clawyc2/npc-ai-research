using RimWorld;
using UnityEngine;

namespace Verse;

public class Listing_ThingFilter : Listing_Hierarchy
{
	private ThingFilter filter;

	private ThingFilter parentFilter;

	public Listing_ThingFilter(Rect rect, ThingFilter filter, ThingFilter parentFilter, float labelColumnWidth)
		: base(rect, labelColumnWidth)
	{
		this.filter = filter;
		this.parentFilter = parentFilter;
	}

	public void DoCategory(ThingCategoryNode node)
	{
		if (DoOpenCloseWidget(node))
		{
			KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.StorageTabCategories, KnowledgeAmount.Total);
		}
		DrawLabelLeft(node.Label, node.def.description, node.nestLevel);
		MultiCheckboxState multiCheckboxState = filter.AllowanceStateOf(node);
		if (Widgets.MultiCheckbox(new Vector2(labelWidth, curY), multiCheckboxState, 21f))
		{
			bool allow = multiCheckboxState == MultiCheckboxState.Off;
			filter.SetAllow(node.def, allow);
		}
		EndLine();
		if (node.isOpen)
		{
			DoCategoryChildren(node);
		}
	}

	public void DoCategoryChildren(ThingCategoryNode node)
	{
		foreach (SpecialThingFilterDef childSpecialFilter in node.def.childSpecialFilters)
		{
			DoSpecialFilter(childSpecialFilter, node.nestLevel + 1);
		}
		foreach (ThingCategoryNode childCategoryNode in node.ChildCategoryNodes)
		{
			if (parentFilter == null || parentFilter.AllowanceStateOf(childCategoryNode) != MultiCheckboxState.Off)
			{
				DoCategory(childCategoryNode);
			}
		}
		foreach (ThingDef childThingDef in node.def.childThingDefs)
		{
			if (!childThingDef.menuHidden && (parentFilter == null || parentFilter.Allows(childThingDef)))
			{
				DoThingDef(childThingDef, node.nestLevel + 1);
			}
		}
	}

	private void DoSpecialFilter(SpecialThingFilterDef sfDef, int nestLevel)
	{
		DrawLabelLeft("*" + sfDef.label, sfDef.description, nestLevel);
		bool checkboxValue = filter.Allowed(sfDef);
		bool flag = checkboxValue;
		Widgets.Checkbox(new Vector2(labelWidth, curY), ref checkboxValue, 21f);
		if (checkboxValue != flag)
		{
			filter.SetAllow(sfDef, checkboxValue);
		}
		EndLine();
	}

	private void DoThingDef(ThingDef tDef, int nestLevel)
	{
		DrawLabelLeft(tDef.label, tDef.description, nestLevel);
		bool checkboxValue = filter.Allows(tDef);
		bool flag = checkboxValue;
		Widgets.Checkbox(new Vector2(labelWidth, curY), ref checkboxValue, 21f);
		if (checkboxValue != flag)
		{
			filter.SetAllow(tDef, checkboxValue);
		}
		EndLine();
	}
}
