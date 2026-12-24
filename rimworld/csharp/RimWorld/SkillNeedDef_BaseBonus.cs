using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class SkillNeedDef_BaseBonus : SkillNeedDef
{
	private float baseFactor = 0.5f;

	private float bonusFactor = 0.05f;

	public override float FactorFor(Pawn pawn)
	{
		if (pawn.skills == null)
		{
			return 1f;
		}
		int level = pawn.skills.GetSkill(skill).level;
		return FactorAt(level);
	}

	private float FactorAt(int level)
	{
		return baseFactor + bonusFactor * (float)level;
	}

	public override IEnumerable<string> ConfigErrors()
	{
		foreach (string item in base.ConfigErrors())
		{
			yield return item;
		}
		for (int i = 1; i <= 20; i++)
		{
			float factor = FactorAt(i);
			if (factor <= 0f)
			{
				yield return "SkillNeedDef " + defName + " yields factor < 0 at skill level " + i;
			}
		}
	}
}
