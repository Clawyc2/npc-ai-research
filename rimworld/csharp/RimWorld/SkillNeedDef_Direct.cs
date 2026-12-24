using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class SkillNeedDef_Direct : SkillNeedDef
{
	public List<float> factorsPerLevel = new List<float>();

	public override float FactorFor(Pawn pawn)
	{
		if (pawn.skills == null)
		{
			return 1f;
		}
		int level = pawn.skills.GetSkill(skill).level;
		if (factorsPerLevel.Count > level)
		{
			return factorsPerLevel[level];
		}
		if (factorsPerLevel.Count > 0)
		{
			return factorsPerLevel[factorsPerLevel.Count - 1];
		}
		return 1f;
	}
}
