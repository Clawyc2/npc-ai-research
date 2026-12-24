namespace RimWorld;

public static class SkillDefOf
{
	public static SkillDef Construction;

	public static SkillDef Growing;

	public static SkillDef Research;

	public static SkillDef Mining;

	public static SkillDef Shooting;

	public static SkillDef Melee;

	public static SkillDef Social;

	public static SkillDef Cooking;

	public static SkillDef Medicine;

	public static SkillDef Artistic;

	public static SkillDef Crafting;

	public static void RebindDefs()
	{
		DefOfHelper.BindDefsFor<SkillDef>(typeof(SkillDefOf));
	}
}
