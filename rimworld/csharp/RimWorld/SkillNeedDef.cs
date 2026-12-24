using System;
using Verse;

namespace RimWorld;

public class SkillNeedDef : Def
{
	public SkillDef skill;

	public bool reportInverse;

	public virtual float FactorFor(Pawn pawn)
	{
		throw new NotImplementedException();
	}

	public static SkillNeedDef Named(string defName)
	{
		return DefDatabase<SkillNeedDef>.GetNamed(defName);
	}
}
