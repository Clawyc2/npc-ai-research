using System.Linq;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace RimWorld;

public class Verb_MeleeAttack : Verb
{
	private const int TargetCooldown = 50;

	public MeleeAttackMode mode;

	public Verb_MeleeAttack(MeleeAttackMode mode)
	{
		this.mode = mode;
		verbProps = NativeVerbPropertiesDatabase.VerbWithID(VerbCategory.Melee);
	}

	protected override bool TryShotSpecialEffect()
	{
		Pawn ownerPawn = base.OwnerPawn;
		if (ownerPawn.stances.FullBodyBusy)
		{
			return false;
		}
		Thing thing = currentTarget.Thing;
		Pawn pawn = currentTarget.Thing as Pawn;
		if (!CanHitTarget(thing))
		{
			Log.Warning(string.Concat(ownerPawn, " meleed ", thing, " from out of melee position."));
		}
		ownerPawn.drawer.rotator.FaceSquare(thing.Position);
		float num;
		if ((thing.def.eType == EntityType.Pawn && !pawn.Incapacitated && !pawn.IsInBed() && !pawn.Sleeping() && mode != MeleeAttackMode.MildBeating && mode != MeleeAttackMode.ViciousBeating) || 1 == 0)
		{
			if (ownerPawn.skills != null)
			{
				num = SkillNeedDef.Named("MeleeHitChance").FactorFor(ownerPawn);
				ownerPawn.skills.Learn(SkillDefOf.Melee, 100f);
			}
			else
			{
				num = 0.8f;
			}
		}
		else
		{
			num = 1f;
		}
		int amount = 5;
		DamageTypeDef def = DamageTypeDefOf.Bludgeon;
		if (mode == MeleeAttackMode.Lethal)
		{
			MeleeAttack meleeAttack = null;
			if (ownerPawn.equipment != null && ownerPawn.equipment.primary != null && ownerPawn.equipment.primary.def.meleeAttacks != null && ownerPawn.equipment.primary.def.meleeAttacks.Any())
			{
				meleeAttack = ownerPawn.equipment.primary.def.meleeAttacks.RandomElement();
			}
			else if (ownerPawn.def.meleeAttacks != null && ownerPawn.def.meleeAttacks.Any())
			{
				meleeAttack = ownerPawn.def.meleeAttacks.RandomElement();
			}
			if (meleeAttack != null)
			{
				def = meleeAttack.damageDef;
				amount = meleeAttack.damageAmount;
			}
		}
		if (mode == MeleeAttackMode.ViciousBeating)
		{
			amount = Rand.RangeInclusive(2, 8);
		}
		if (mode == MeleeAttackMode.MildBeating)
		{
			amount = Rand.RangeInclusive(1, 3);
		}
		BodyPartDamageInfo value = new BodyPartDamageInfo(null, BodyPartDepth.Outside);
		DamageInfo dinfo = new DamageInfo(def, amount, owner, (thing.Position - ownerPawn.Position).ToVector3(), value, ownerPawn.def);
		bool result;
		if (Rand.Value < num)
		{
			result = true;
			thing.TakeDamage(dinfo);
			if (thing.def.category == EntityCategory.Building)
			{
				if (!ownerPawn.def.race.soundMeleeHitBuilding.NullOrUndefined())
				{
					ownerPawn.def.race.soundMeleeHitBuilding.PlayOneShot(thing.Position);
				}
				else
				{
					SoundDef.Named("Pawn_Melee_Punch_HitBuilding").PlayOneShot(thing.Position);
				}
			}
			else if (!ownerPawn.def.race.soundMeleeHitPawn.NullOrUndefined())
			{
				ownerPawn.def.race.soundMeleeHitPawn.PlayOneShot(thing.Position);
			}
			else
			{
				SoundDef.Named("Pawn_Melee_Punch_HitPawn").PlayOneShot(thing.Position);
			}
			ThoughtDef thoughtDef = null;
			ThoughtDef thoughtDef2 = null;
			if (mode == MeleeAttackMode.MildBeating)
			{
				thoughtDef = DefDatabase<ThoughtDef>.GetNamed("PrisonerBeatenMild");
				thoughtDef2 = DefDatabase<ThoughtDef>.GetNamed("KnowPrisonerBeaten");
			}
			if (mode == MeleeAttackMode.ViciousBeating)
			{
				thoughtDef = DefDatabase<ThoughtDef>.GetNamed("PrisonerBeatenVicious");
				thoughtDef2 = DefDatabase<ThoughtDef>.GetNamed("KnowPrisonerBeaten");
			}
			if (thoughtDef != null)
			{
				pawn.psychology.thoughts.TryGainThought(thoughtDef);
			}
			if (thoughtDef2 != null)
			{
				foreach (Pawn colonistsAndPrisoner in Find.ListerPawns.ColonistsAndPrisoners)
				{
					if (colonistsAndPrisoner != pawn)
					{
						colonistsAndPrisoner.psychology.thoughts.TryGainThought(thoughtDef2);
					}
				}
			}
		}
		else
		{
			result = false;
			if (!ownerPawn.def.race.soundMeleeMiss.NullOrUndefined())
			{
				ownerPawn.def.race.soundMeleeMiss.PlayOneShot(ownerPawn.Position);
			}
			else
			{
				SoundDef.Named("Pawn_Melee_Punch_Miss").PlayOneShot(thing.Position);
			}
		}
		ownerPawn.drawer.Notify_MeleeAttackOn(thing);
		if (pawn != null)
		{
			if (!(pawn.stances.curStance is Stance_Cooldown stance_Cooldown) || stance_Cooldown.stanceTicksLeft >= 50)
			{
				pawn.stances.SetStance(new Stance_Cooldown(50, null));
			}
			if (!pawn.Destroyed && (ownerPawn.Faction != Faction.OfColony || !pawn.IsPrisonerOfColony))
			{
				pawn.MindState.closeThreat = ownerPawn;
				pawn.MindState.lastCloseThreatHarmTime = Find.TickManager.tickCount;
				if (pawn.jobs.curJob != null && pawn.jobs.curJob.InterruptOnDamage(dinfo) && (pawn.playerController == null || !pawn.playerController.Drafted))
				{
					pawn.jobs.EndCurrentJob(JobCondition.ForcedInterrupt);
				}
			}
		}
		ownerPawn.drawer.rotator.FaceSquare(thing.Position);
		return result;
	}
}
