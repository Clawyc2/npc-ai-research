using Verse;

namespace RimWorld;

public static class JobDefOf
{
	public static JobDef Wait;

	public static JobDef Goto;

	public static JobDef Equip;

	public static JobDef AttackMelee;

	public static JobDef AttackStatic;

	public static JobDef UseVerbOnThing;

	public static JobDef Wear;

	public static JobDef Strip;

	public static JobDef Hunt;

	public static JobDef ManThing;

	public static JobDef EnterCryptosleepPod;

	public static JobDef Ignite;

	public static JobDef BeatFire;

	public static JobDef ExtinguishSelf;

	public static JobDef Sleep;

	public static JobDef EatFood;

	public static JobDef HaulToCell;

	public static JobDef HaulToContainer;

	public static JobDef Rescue;

	public static JobDef Capture;

	public static JobDef Arrest;

	public static JobDef EscortPrisonerToBed;

	public static JobDef TakeWoundedPrisonerToBed;

	public static JobDef Kidnap;

	public static JobDef DoBill;

	public static JobDef Research;

	public static JobDef Mine;

	public static JobDef Repair;

	public static JobDef UseCommsConsole;

	public static JobDef Clean;

	public static JobDef PlaceNoCostFrame;

	public static JobDef FinishFrame;

	public static JobDef Deconstruct;

	public static JobDef PrisonerFriendlyChat;

	public static JobDef PrisonerBeatingMild;

	public static JobDef PrisonerBeatingVicious;

	public static JobDef PrisonerExecution;

	public static JobDef DeliverFood;

	public static JobDef FeedPatient;

	public static JobDef HealPatient;

	public static JobDef Sow;

	public static JobDef Harvest;

	public static JobDef CutPlant;

	public static void RebindDefs()
	{
		DefOfHelper.BindDefsFor<JobDef>(typeof(JobDefOf));
	}
}
