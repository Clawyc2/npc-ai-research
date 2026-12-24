using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;

namespace Verse;

public class ThingFilter : Saveable
{
	public ThingCategoryNode displayRootCategory;

	private HashSet<ThingDef> allowedDefs = new HashSet<ThingDef>();

	private List<SpecialThingFilterDef> disallowedSpecialFilters = new List<SpecialThingFilterDef>();

	public List<ThingDef> thingDefs;

	public List<string> categories;

	public List<ThingDef> exceptedThingDefs;

	public List<string> exceptedCategories;

	public List<string> specialFiltersToAllow;

	public List<string> specialFiltersToDisallow;

	public IEnumerable<ThingDef> AllowedThingDefs => allowedDefs;

	private static IEnumerable<ThingDef> AllStorableThingDefs => DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.storeCategories.Count > 0);

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref disallowedSpecialFilters, "disallowedSpecialFilters", LookMode.DefReference);
		Scribe_Collections.LookHashSet(ref allowedDefs, "allowedDefs");
	}

	public void ResolveReferences()
	{
		foreach (SpecialThingFilterDef allDef in DefDatabase<SpecialThingFilterDef>.AllDefs)
		{
			if (!allDef.allowedByDefault)
			{
				SetAllow(allDef, allow: false);
			}
		}
		if (thingDefs != null)
		{
			foreach (ThingDef thingDef in thingDefs)
			{
				if (thingDef != null)
				{
					SetAllow(thingDef, allow: true);
				}
				else
				{
					Debug.LogError("ThingFilter could not find thing def named " + thingDef);
				}
			}
		}
		if (categories != null)
		{
			foreach (string category in categories)
			{
				ThingCategoryDef named = DefDatabase<ThingCategoryDef>.GetNamed(category);
				if (named != null)
				{
					SetAllow(named, allow: true);
				}
			}
		}
		if (exceptedThingDefs != null)
		{
			foreach (ThingDef exceptedThingDef in exceptedThingDefs)
			{
				if (exceptedThingDef != null)
				{
					SetAllow(exceptedThingDef, allow: false);
				}
				else
				{
					Debug.LogError("ThingFilter could not find excepted thing def named " + exceptedThingDef);
				}
			}
		}
		if (exceptedCategories != null)
		{
			foreach (string exceptedCategory in exceptedCategories)
			{
				ThingCategoryDef named2 = DefDatabase<ThingCategoryDef>.GetNamed(exceptedCategory);
				if (named2 != null)
				{
					SetAllow(named2, allow: false);
				}
			}
		}
		if (specialFiltersToAllow != null)
		{
			foreach (string item in specialFiltersToAllow)
			{
				SetAllow(SpecialThingFilterDef.Named(item), allow: true);
			}
		}
		if (specialFiltersToDisallow != null)
		{
			foreach (string item2 in specialFiltersToDisallow)
			{
				SetAllow(SpecialThingFilterDef.Named(item2), allow: false);
			}
		}
		displayRootCategory = ThingCategoryNodeDatabase.RootNode;
		foreach (ThingCategoryNode allThingCategoryNode in ThingCategoryNodeDatabase.AllThingCategoryNodes)
		{
			bool flag = false;
			foreach (ThingDef allowedDef in allowedDefs)
			{
				if (!allThingCategoryNode.def.DescendantThingDefs.Contains(allowedDef))
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				displayRootCategory = allThingCategoryNode;
			}
		}
	}

	public void CopyFrom(ThingFilter other)
	{
		allowedDefs.Clear();
		foreach (ThingDef allStorableThingDef in AllStorableThingDefs)
		{
			SetAllow(allStorableThingDef, other.Allows(allStorableThingDef));
		}
		displayRootCategory = other.displayRootCategory;
		thingDefs = other.thingDefs.ListFullCopyOrNull();
		categories = other.categories.ListFullCopyOrNull();
		exceptedThingDefs = other.exceptedThingDefs.ListFullCopyOrNull();
		exceptedCategories = other.exceptedCategories.ListFullCopyOrNull();
		disallowedSpecialFilters = other.disallowedSpecialFilters.ListFullCopyOrNull();
	}

	public void SetAllow(ThingDef thingDef, bool allow)
	{
		if (allow != Allows(thingDef))
		{
			if (allow)
			{
				allowedDefs.Add(thingDef);
			}
			else
			{
				allowedDefs.Remove(thingDef);
			}
		}
	}

	public void SetAllow(SpecialThingFilterDef sfDef, bool allow)
	{
		if (allow == Allowed(sfDef))
		{
			return;
		}
		if (allow)
		{
			if (disallowedSpecialFilters.Contains(sfDef))
			{
				disallowedSpecialFilters.Remove(sfDef);
			}
		}
		else if (!disallowedSpecialFilters.Contains(sfDef))
		{
			disallowedSpecialFilters.Add(sfDef);
		}
	}

	public void SetAllow(ThingCategoryDef categoryDef, bool allow)
	{
		if (!ThingCategoryNodeDatabase.initialized)
		{
			Log.Error("SetAllow categories won't work before ThingCategoryDatabase is initialized.");
		}
		foreach (ThingDef descendantThingDef in categoryDef.DescendantThingDefs)
		{
			SetAllow(descendantThingDef, allow);
		}
		foreach (SpecialThingFilterDef descendantSpecialThingFilterDef in categoryDef.DescendantSpecialThingFilterDefs)
		{
			SetAllow(descendantSpecialThingFilterDef, allow);
		}
	}

	public void SetFromPreset(StorageSettingsPreset preset)
	{
		if (preset == StorageSettingsPreset.DefaultStockpile)
		{
			SetAllow(ThingCategoryDef.Named("Resources"), allow: true);
			SetAllow(ThingCategoryDef.Named("Apparel"), allow: true);
		}
		if (preset == StorageSettingsPreset.DumpingStockpile)
		{
			SetAllow(ThingCategoryDef.Named("Corpses"), allow: true);
			SetAllow(ThingCategoryDef.Named("Chunks"), allow: true);
		}
	}

	public bool Allows(Thing t)
	{
		if (!Allows(t.def))
		{
			return false;
		}
		for (int i = 0; i < disallowedSpecialFilters.Count; i++)
		{
			if (disallowedSpecialFilters[i].Worker.Matches(t))
			{
				return false;
			}
		}
		return true;
	}

	public bool Allows(ThingDef def)
	{
		return allowedDefs.Contains(def);
	}

	public bool Allowed(SpecialThingFilterDef sf)
	{
		return !disallowedSpecialFilters.Contains(sf);
	}

	public MultiCheckboxState AllowanceStateOf(ThingCategoryNode cat)
	{
		int num = 0;
		int num2 = 0;
		foreach (ThingDef descendantThingDef in cat.def.DescendantThingDefs)
		{
			num++;
			if (Allows(descendantThingDef))
			{
				num2++;
			}
		}
		foreach (SpecialThingFilterDef descendantSpecialThingFilterDef in cat.def.DescendantSpecialThingFilterDefs)
		{
			num++;
			if (Allowed(descendantSpecialThingFilterDef))
			{
				num2++;
			}
		}
		if (num2 == 0)
		{
			return MultiCheckboxState.Off;
		}
		if (num == num2)
		{
			return MultiCheckboxState.On;
		}
		return MultiCheckboxState.Partial;
	}
}
