using System;
using System.Collections.Generic;
using RimWorld;

namespace Verse.AI;

public class Job : Saveable
{
	public JobDef def;

	public TargetPack targetA;

	public TargetPack targetB;

	public TargetPack targetC;

	public List<TargetPack> targetQueueA;

	public List<TargetPack> targetQueueB;

	public List<TargetPack> placedTargets;

	public List<int> numToBring;

	public string reportString;

	public int maxDuration = int.MaxValue;

	public int maxNumMeleeAttacks = int.MaxValue;

	public bool exitMapOnArrival;

	public bool killIncappedTarget;

	public MoveSpeed moveSpeed = MoveSpeed.Jog;

	public int maxNumToCarry = -1;

	public bool haulOpportunisticDuplicates;

	public HaulMode haulMode;

	public Bill bill;

	public ICommunicable commTarget;

	public bool playerForced;

	public ThingDef plantDefToSow;

	public Verb verbToUse;

	public bool getOutOfMedBedIfTreated;

	public RecipeDef RecipeDef => bill.recipe;

	public int TimeLimit
	{
		set
		{
			maxDuration = value + Find.TickManager.tickCount;
		}
	}

	public Job()
	{
	}

	public Job(JobDef jDef)
		: this(jDef, null)
	{
	}

	public Job(JobDef jDef, TargetPack targetA)
		: this(jDef, targetA, null)
	{
	}

	public Job(JobDef jDef, TargetPack targetA, TargetPack targetB)
	{
		def = jDef;
		this.targetA = targetA;
		this.targetB = targetB;
	}

	public Job(JobDef jDef, int timeLimit)
	{
		def = jDef;
		TimeLimit = timeLimit;
	}

	public TargetPack GetTarget(TargetIndex ind)
	{
		return ind switch
		{
			TargetIndex.A => targetA, 
			TargetIndex.B => targetB, 
			TargetIndex.C => targetC, 
			_ => throw new ArgumentException(), 
		};
	}

	public List<TargetPack> GetTargetQueue(TargetIndex ind)
	{
		return ind switch
		{
			TargetIndex.A => targetQueueA, 
			TargetIndex.B => targetQueueB, 
			_ => throw new ArgumentException(), 
		};
	}

	public void SetTarget(TargetIndex ind, TargetPack pack)
	{
		switch (ind)
		{
		case TargetIndex.A:
			targetA = pack;
			break;
		case TargetIndex.B:
			targetB = pack;
			break;
		case TargetIndex.C:
			targetC = pack;
			break;
		default:
			throw new ArgumentException();
		}
	}

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref def, "def");
		Scribe_TargetPack.LookTargetPack(ref targetA, "targetA");
		Scribe_TargetPack.LookTargetPack(ref targetB, "targetB");
		Scribe_TargetPack.LookTargetPack(ref targetC, "targetC");
		Scribe_Collections.LookList(ref targetQueueA, "targetQueueA");
		Scribe_Collections.LookList(ref targetQueueB, "targetQueueB");
		Scribe_Collections.LookList(ref placedTargets, "placedTargets");
		Scribe_Collections.LookList(ref numToBring, "numToBring");
		Scribe_Values.LookValue(ref maxDuration, "expiryTime", int.MaxValue);
		Scribe_Values.LookValue(ref maxNumMeleeAttacks, "maxNumMeleeAttacks", int.MaxValue);
		Scribe_Values.LookValue(ref exitMapOnArrival, "exitMapOnArrival", defaultValue: false);
		Scribe_Values.LookValue(ref killIncappedTarget, "killIncappedTarget", defaultValue: false);
		Scribe_Values.LookValue(ref maxNumToCarry, "maxNumToHaul", -1);
		Scribe_Values.LookValue(ref haulOpportunisticDuplicates, "haulOpportunisticDuplicates", defaultValue: false);
		Scribe_Values.LookValue(ref haulMode, "haulMode", HaulMode.Undefined);
		Scribe_Defs.LookDef(ref plantDefToSow, "plantDefToSow");
		Scribe_References.LookReference(ref bill, "bill");
		Scribe_Values.LookValue(ref playerForced, "playerForced", defaultValue: false);
		Scribe_Values.LookValue(ref moveSpeed, "moveSpeed", MoveSpeed.Jog);
		Scribe_Values.LookValue(ref getOutOfMedBedIfTreated, "getOutOfMedBedIfTreated", defaultValue: false);
		LoadReferenceable refee = (LoadReferenceable)commTarget;
		Scribe_References.LookReference(ref refee, "commTarget");
		commTarget = (ICommunicable)refee;
		Equipment refee2 = null;
		if (Scribe.mode == LoadSaveMode.Saving && verbToUse != null)
		{
			refee2 = verbToUse.equipment;
		}
		Scribe_References.LookReference(ref refee2, "eqToUse");
		if (Scribe.mode == LoadSaveMode.ResolvingCrossRefs && refee2 != null)
		{
			verbToUse = refee2.verb;
		}
	}

	public JobDriver MakeDriver(Pawn driverPawn)
	{
		return (JobDriver)Activator.CreateInstance(def.driverClass, driverPawn);
	}

	public bool JobIsSameAs(Job other)
	{
		if (other == null)
		{
			return false;
		}
		if (def != other.def || targetA != other.targetA || targetB != other.targetB || verbToUse != other.verbToUse || targetC != other.targetC || commTarget != other.commTarget || bill != other.bill)
		{
			return false;
		}
		return true;
	}

	public bool InterruptOnDamage(DamageInfo dinfo)
	{
		if (!dinfo.Def.harmsHealth)
		{
			return false;
		}
		if (playerForced)
		{
			return false;
		}
		if (!def.canInterruptOnDamage)
		{
			return false;
		}
		if (!dinfo.Def.interruptJobs)
		{
			return false;
		}
		return true;
	}

	public override string ToString()
	{
		return string.Concat(def, "(A=", targetA.ToString(), ", B=", targetB.ToString(), ")");
	}
}
