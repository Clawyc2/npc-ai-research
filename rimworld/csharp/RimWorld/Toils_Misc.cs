using Verse.AI;

namespace RimWorld;

public static class Toils_Misc
{
	public static Toil Learn(SkillDef skill, float xp)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			toil.actor.skills.Learn(skill, xp);
		};
		return toil;
	}

	public static Toil SetForbidden(TargetIndex ind, bool forbidden)
	{
		Toil toil = new Toil();
		toil.initAction = delegate
		{
			toil.actor.CurJob.GetTarget(ind).Thing.SetForbidden(forbidden);
		};
		return toil;
	}
}
