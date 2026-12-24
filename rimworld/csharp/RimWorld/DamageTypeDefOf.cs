using Verse;

namespace RimWorld;

public class DamageTypeDefOf
{
	public static DamageTypeDef Crush;

	public static DamageTypeDef Bludgeon;

	public static DamageTypeDef Arrow;

	public static DamageTypeDef Blunt;

	public static DamageTypeDef Stab;

	public static DamageTypeDef Bullet;

	public static DamageTypeDef Bomb;

	public static DamageTypeDef Scratch;

	public static DamageTypeDef Bite;

	public static DamageTypeDef Bleeding;

	public static DamageTypeDef Suffocation;

	public static DamageTypeDef Starvation;

	public static DamageTypeDef Breakdown;

	public static DamageTypeDef Mining;

	public static DamageTypeDef Rotting;

	public static DamageTypeDef Flame;

	public static DamageTypeDef Extinguish;

	public static DamageTypeDef Stun;

	public static DamageTypeDef EMP;

	public static DamageTypeDef Healing;

	public static void RebindDefs()
	{
		DefOfHelper.BindDefsFor<DamageTypeDef>(typeof(DamageTypeDefOf));
	}
}
