using System;
using RimWorld;

namespace Verse;

public class JobDef : Def
{
	public Type driverClass;

	public string reportString = "Doing something.";

	public bool canInterruptOnDamage;

	public bool alwaysShowWeapon;

	public bool neverShowWeapon;

	public Speech speechToGive;

	public MeleeAttackMode meleeMode;
}
