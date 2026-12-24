using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;

namespace Verse;

public class RecipeDef : Def
{
	public string jobString = "Doing an unknown recipe.";

	public float workAmount = 400f;

	public EffecterDef workEffect;

	public SkillNeedDef workTimeSkillNeed;

	public SkillNeedDef efficiencySkillNeed;

	public List<IngredientAmount> ingredients = new List<IngredientAmount>();

	public List<ThingAmount> products = new List<ThingAmount>();

	public ThingFilter fixedIngredientFilter = new ThingFilter();

	public ThingFilter defaultIngredientFilter;

	public List<SkillRequirement> skillRequirements;

	public List<SkillGain> skillGains;

	public SoundDef sustainerSoundDef;

	public List<SpecialProductType> specialProducts;

	public bool CanUseTargetCount => specialProducts == null && products != null && products.Count == 1 && products[0].thingDef.CountAsResource;

	public string MinSkillString
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			if (skillRequirements != null)
			{
				foreach (SkillRequirement skillRequirement in skillRequirements)
				{
					stringBuilder.AppendLine("   " + skillRequirement.skill.skillLabel + ": " + skillRequirement.minLevel);
					flag = true;
				}
			}
			if (!flag)
			{
				stringBuilder.AppendLine("   (" + "NoneLower".Translate() + ")");
			}
			return stringBuilder.ToString();
		}
	}

	public override void ResolveReferences()
	{
		base.ResolveReferences();
		foreach (IngredientAmount ingredient in ingredients)
		{
			ingredient.ResolveReferences();
		}
		if (fixedIngredientFilter != null)
		{
			fixedIngredientFilter.ResolveReferences();
		}
		if (defaultIngredientFilter == null)
		{
			defaultIngredientFilter = new ThingFilter();
			if (fixedIngredientFilter != null)
			{
				defaultIngredientFilter.CopyFrom(fixedIngredientFilter);
			}
		}
		defaultIngredientFilter.ResolveReferences();
	}

	public bool PawnSatisfiesSkillRequirements(Pawn pawn)
	{
		return skillRequirements == null || !skillRequirements.Any((SkillRequirement req) => !req.PawnSatisfies(pawn));
	}
}
