using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;

namespace Verse;

public class DesignationCategoryDef : Def
{
	public List<Type> specialDesignatorClasses = new List<Type>();

	public int order;

	[Unsaved]
	public List<Designator> resolvedDesignators = new List<Designator>();

	public override void ResolveReferences()
	{
		base.ResolveReferences();
		resolvedDesignators.Clear();
		foreach (Type specialDesignatorClass in specialDesignatorClasses)
		{
			Designator designator = null;
			try
			{
				designator = (Designator)Activator.CreateInstance(specialDesignatorClass);
			}
			catch (Exception ex)
			{
				Log.Error(string.Concat("DesignationCategoryDef", defName, " could not instantiate special designator from class ", specialDesignatorClass, ". Exception: ", ex.ToString()));
			}
			if (designator != null)
			{
				resolvedDesignators.Add(designator);
			}
		}
		IEnumerable<EntityDef> enumerable = from tDef in DefDatabase<ThingDef>.AllDefs.Cast<EntityDef>().Concat(DefDatabase<TerrainDef>.AllDefs.Cast<EntityDef>())
			where tDef.designationCategory == defName
			select tDef;
		foreach (EntityDef item in enumerable)
		{
			resolvedDesignators.Add(new Designator_Place(item));
		}
	}
}
