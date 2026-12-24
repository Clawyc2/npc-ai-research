using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public class Pawn_HealthTracker : Saveable
{
	public const float DamageAtWhichOldInjuriesCanAppear = 0.4f;

	public const float DelicateBodyPartOldInjuryChanceThreshold = 0.8f;

	private const float NonColonistIncapChance = 0.35f;

	private const float FragmentedDamageHealthScaleThreshold = 0.5f;

	private const int HealthPerMedicine = 20;

	public const int TicksBetweenNonlocalInjuryHeals = 1000;

	private const int TicksBetweenNaturalHealsNoBed = 5000;

	private const int TicksBetweenExtraPainReduction = 550;

	private const int TicksBetweenTreatedInjuriesHeals = 650;

	private const int LowMetabolismHealTicksPenalty = 1500;

	private const int TicksBetweenBleeds = 4150;

	private Pawn pawn;

	public BodyModel bodyModel;

	private bool incapacitated;

	private int ticksToNextBleed = 4150;

	private int ticksToNextHeal = 5000;

	private int ticksToNextExtraPainReduction = 550;

	private int ticksToNextTreatedInjuryHeal = 650;

	public bool forceIncap;

	public static readonly FloatRange HealingRandRange = new FloatRange(-0.25f, 0.2f);

	public int Health
	{
		get
		{
			return pawn.health;
		}
		set
		{
			pawn.health = value;
		}
	}

	public float HealthNormalized
	{
		get
		{
			return (float)Health / (float)MaxHealth;
		}
		set
		{
			if (Mathf.Approximately(value, 0f))
			{
				pawn.health = 0;
			}
			else if (value < 0f)
			{
				pawn.health = 0;
			}
			else
			{
				pawn.health = Mathf.CeilToInt(value * (float)MaxHealth);
			}
		}
	}

	public bool CanApplyMedicine
	{
		get
		{
			if (pawn.IsPrisonerOfColony && !pawn.prisoner.doctorsCare)
			{
				return false;
			}
			return bodyModel.AnyTreatableInjury() || bodyModel.AnyFreshMissingPartsCommonAncestor();
		}
	}

	public int MedicineCountToFullyHeal
	{
		get
		{
			int num = 0;
			int num2 = 0;
			foreach (Injury item in from x in bodyModel.GetTreatableInjuries()
				orderby x.damage descending
				select x)
			{
				int num3 = Mathf.Min(item.damage, 20);
				if (num2 + num3 > 20)
				{
					num2 = num3;
					num++;
				}
				else
				{
					num2 += num3;
				}
			}
			if (num2 != 0)
			{
				num++;
			}
			return num + (from x in bodyModel.GetMissingPartsCommonAncestors()
				where x.IsFresh
				select x).Count();
		}
	}

	public bool CanUseMedicalBed
	{
		get
		{
			if (pawn.IsPrisonerOfColony && !pawn.prisoner.doctorsCare)
			{
				return false;
			}
			return CanApplyMedicine || bodyModel.AnyTreatedAndHealingInjury() || Incapacitated;
		}
	}

	public bool NeedsImmediateTreatment => CanApplyMedicine && (bodyModel.BleedingRate > 0.8f || (bodyModel.BleedingRate > 0.4f && bodyModel.GetBloodLoss() > 0.5f) || (!Mathf.Approximately(bodyModel.BleedingRate, 0f) && bodyModel.GetBloodLoss() > 0.75f));

	public int MaxHealth => pawn.def.maxHealth;

	public bool PainShock => bodyModel.Pain >= 0.8f;

	public bool Wounded => bodyModel.GetInjuries().Any();

	public bool Incapacitated => incapacitated;

	public bool Conscious => bodyModel.GetEfficiency(PawnActivity.Consciousness) >= 0.3f;

	public bool CanMove => bodyModel.GetEfficiency(PawnActivity.Moving) >= 0.15f;

	public EffectivenessLevel CurEffectiveness
	{
		get
		{
			if (Incapacitated)
			{
				return EffectivenessLevel.Incapacitated;
			}
			float curEffectivenessPercent = CurEffectivenessPercent;
			if (curEffectivenessPercent > 0.9f)
			{
				return EffectivenessLevel.Full;
			}
			if (curEffectivenessPercent > 0.5f)
			{
				return EffectivenessLevel.Reduced;
			}
			return EffectivenessLevel.Impaired;
		}
	}

	public float CurEffectivenessPercent
	{
		get
		{
			if (Incapacitated)
			{
				return 0f;
			}
			if (!bodyModel.IsCapableOf(PawnActivity.Working))
			{
				return 0f;
			}
			float num = bodyModel.GetEfficiency(PawnActivity.Working);
			if (pawn.rest != null)
			{
				if (pawn.rest.Rest.CurFatigueLevel == FatigueLevel.VeryTired)
				{
					num -= 0.1f;
				}
				if (pawn.rest.Rest.CurFatigueLevel == FatigueLevel.Exhausted)
				{
					num -= 0.2f;
				}
			}
			if (pawn.food != null)
			{
				if (pawn.food.Food.CurHungerLevel == HungerLevel.UrgentlyHungry)
				{
					num -= 0.15f;
				}
				if (pawn.food.Food.CurHungerLevel == HungerLevel.Starving)
				{
					num -= 0.3f;
				}
			}
			if (pawn.story != null)
			{
				num += pawn.story.traits.TotalTraitsEffectOnStat(PawnStatDefOf.WorkSpeed);
			}
			return Mathf.Clamp(num, 0.35f, 1f);
		}
	}

	public IEnumerable<PawnActivity> MechanoidActivities
	{
		get
		{
			yield return PawnActivity.Consciousness;
			yield return PawnActivity.Sight;
			yield return PawnActivity.Hearing;
			yield return PawnActivity.Moving;
			yield return PawnActivity.Working;
			yield return PawnActivity.Talking;
		}
	}

	public Pawn_HealthTracker(Pawn newPawn)
	{
		pawn = newPawn;
		bodyModel = new BodyModel(pawn);
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref pawn.health, "pawnHealth", 0);
		Scribe_Deep.LookDeep(ref bodyModel, "bodyModel", pawn);
		Scribe_Values.LookValue(ref incapacitated, "incapacitated", defaultValue: false);
		Scribe_Values.LookValue(ref ticksToNextBleed, "ticksToNextBleed", 4150);
		Scribe_Values.LookValue(ref ticksToNextHeal, "ticksToNextHeal", 5000);
		Scribe_Values.LookValue(ref ticksToNextExtraPainReduction, "ticksToNextExtraPainReduction", 550);
		Scribe_Values.LookValue(ref ticksToNextTreatedInjuryHeal, "ticksToNextTreatedInjuryHeal", 650);
		Scribe_Values.LookValue(ref forceIncap, "forceIncap", defaultValue: false);
	}

	public void HealthTick()
	{
		int num = Mathf.RoundToInt(bodyModel.BleedingRate * 4.5f);
		if (num > 0)
		{
			ticksToNextBleed--;
			if (ticksToNextBleed <= 0)
			{
				ticksToNextBleed = 4150;
				pawn.TakeDamage(new DamageInfo(DamageTypeDefOf.Bleeding, num, null));
			}
		}
		if (bodyModel.AnyNaturallyHealedInjuredParts() && !pawn.IsInBed())
		{
			if (!Incapacitated && (pawn.food == null || !pawn.food.Food.Starving))
			{
				ticksToNextHeal--;
				if (ticksToNextHeal <= 0)
				{
					ticksToNextHeal = 5000;
					ticksToNextHeal += (int)Mathf.Lerp(1500f, 0f, bodyModel.GetEfficiency(PawnActivity.Metabolism));
					if (ticksToNextHeal < 10)
					{
						ticksToNextHeal = 10;
					}
					BodyPartDamageInfo value = new BodyPartDamageInfo(bodyModel.GetNaturallyHealedInjuredParts().RandomElement(), canMissBodyPart: false, bodyModel.NaturallyHealedLocalInjuriesDefs.ToList());
					pawn.TakeDamage(new DamageInfo(DamageTypeDefOf.Healing, 1, null, value));
				}
			}
			if (pawn.RaceProps.isFlesh && (float)Health < (float)MaxHealth * 0.8f && Rand.Value < 0.0025f * (float)(Health / MaxHealth))
			{
				TryDropBloodFilth();
			}
		}
		if (bodyModel.ExtraPain != 0)
		{
			ticksToNextExtraPainReduction--;
			if (ticksToNextExtraPainReduction <= 0)
			{
				ticksToNextExtraPainReduction = 550;
				bodyModel.ExtraPain--;
				if (Incapacitated && Conscious && CanMove && !PainShock)
				{
					NewlyCapacitated();
				}
			}
		}
		if (bodyModel.nonlocalInjuries.Count != 0)
		{
			for (int i = 0; i < bodyModel.nonlocalInjuries.Count; i++)
			{
				if (bodyModel.nonlocalInjuries[i].damage != 0 && bodyModel.nonlocalInjuries[i].def.naturallyHealed && (bodyModel.nonlocalInjuries[i].def != InjuryDefOf.BloodLoss || num <= 0))
				{
					bodyModel.nonlocalInjuries[i].ticksToNextHeal--;
					if (bodyModel.nonlocalInjuries[i].ticksToNextHeal <= 0)
					{
						bodyModel.nonlocalInjuries[i].ticksToNextHeal = 1000;
						BodyPartDamageInfo value2 = new BodyPartDamageInfo(null, canMissBodyPart: false, bodyModel.nonlocalInjuries[i].def);
						pawn.TakeDamage(new DamageInfo(DamageTypeDefOf.Healing, 1, null, value2));
					}
				}
			}
		}
		if (!bodyModel.AnyTreatedAndHealingInjury())
		{
			return;
		}
		ticksToNextTreatedInjuryHeal--;
		if (ticksToNextTreatedInjuryHeal < 0)
		{
			ticksToNextTreatedInjuryHeal = 650;
			Injury injury = bodyModel.GetTreatedAndHealingInjuries().RandomElement();
			int amount = 1;
			if (injury.IsTreatedWell)
			{
				amount = 2;
			}
			BodyPartDamageInfo value3 = new BodyPartDamageInfo(injury);
			pawn.TakeDamage(new DamageInfo(DamageTypeDefOf.Healing, amount, null, value3));
		}
	}

	public float GetEfficiency(PawnActivity activity)
	{
		return bodyModel.GetEfficiency(activity);
	}

	public bool IsCapableOf(PawnActivity activity)
	{
		return bodyModel.IsCapableOf(activity);
	}

	public void ApplyMedicine(Thing medicine, Pawn medic)
	{
		if (!CanApplyMedicine)
		{
			return;
		}
		IEnumerable<MissingBodyPart> source = from x in bodyModel.GetMissingPartsCommonAncestors()
			where x.IsFresh
			select x;
		if (bodyModel.GetTreatableInjuries().Any())
		{
			float num = 1f;
			if (medicine == null)
			{
				num *= 0.5f;
			}
			num *= medic.healthTracker.bodyModel.GetEfficiency(PawnActivity.Sight);
			num *= medic.healthTracker.bodyModel.GetEfficiency(PawnActivity.Working);
			num *= SkillNeedDef.Named("BaseHealingQuality").FactorFor(medic);
			float num2 = 0f;
			float num3 = num;
			FloatRange healingRandRange = HealingRandRange;
			if (num3 + healingRandRange.min >= Injury.TreatedWellThreshold)
			{
				num2 = 1f;
			}
			else
			{
				float num4 = num;
				FloatRange healingRandRange2 = HealingRandRange;
				if (num4 + healingRandRange2.max >= Injury.TreatedWellThreshold)
				{
					float num5 = num;
					FloatRange healingRandRange3 = HealingRandRange;
					num2 = (num5 + healingRandRange3.max - Injury.TreatedWellThreshold) / HealingRandRange.Span;
				}
			}
			num += HealingRandRange.RandomInRange;
			num = Mathf.Clamp(num, 0f, 1f);
			string empty = string.Empty;
			string text = (num2 * 100f).ToString("F0") + "%";
			string text2 = (100f - num2 * 100f).ToString("F0") + "%";
			empty = ((!(num < Injury.TreatedWellThreshold)) ? "MessageWellTreated".Translate(pawn, medic, text) : "MessagePoorlyTreated".Translate(pawn, medic, text2));
			Messages.Message(empty, MessageSound.Benefit);
			int num6 = 0;
			foreach (Injury item in from x in bodyModel.GetTreatableInjuries()
				orderby x.damage descending
				select x)
			{
				int num7 = Mathf.Min(item.damage, 20);
				if (num6 + num7 <= 20)
				{
					num6 += num7;
					item.isTreated = true;
					item.treatmentQuality = num;
					if (medicine == null)
					{
						break;
					}
					continue;
				}
				break;
			}
		}
		else if (source.Any())
		{
			source.RandomElement().IsFresh = false;
		}
		if (medicine != null)
		{
			if (medicine.stackCount > 1)
			{
				medicine.stackCount--;
			}
			else if (!medicine.Destroyed)
			{
				medicine.Destroy();
			}
			medic.skills.Learn(SkillDefOf.Medicine, 50f);
		}
		else
		{
			medic.skills.Learn(SkillDefOf.Medicine, 25f);
		}
	}

	public void ApplyDamage(DamageInfo dinfo, bool allowFragmentation = true)
	{
		if (!DebugSettings.playerDamageEnabled && pawn.Faction == Faction.OfColony)
		{
			return;
		}
		if (Health == 0 || bodyModel.ShouldBeDead())
		{
			if (!pawn.Destroyed)
			{
				PawnKilled(dinfo);
			}
			return;
		}
		if (!dinfo.Part.HasValue)
		{
			dinfo.ForceSetPart(new BodyPartDamageInfo(null, null));
		}
		bool flag = false;
		int num = 0;
		if ((dinfo.Def == DamageTypeDefOf.Bomb || dinfo.Def == DamageTypeDefOf.Flame) && allowFragmentation && dinfo.Amount >= 9)
		{
			flag = true;
			num = Rand.RangeInclusive(3, 4);
		}
		if (flag)
		{
			for (int i = 0; i < num; i++)
			{
				DamageInfo dinfo2 = dinfo;
				dinfo2.ForceSetAmount(dinfo.Amount / num);
				ApplyDamage(dinfo2, allowFragmentation: false);
			}
			return;
		}
		if (dinfo.Def == DamageTypeDefOf.Flame && pawn.Faction == Faction.OfColony)
		{
			Find.TickManager.slower.SignalForceNormalShort();
		}
		BodyDefPart bodyDefPart = null;
		InjuryDef nonlocalInjury = dinfo.Def.nonlocalInjury;
		if (dinfo.Def != DamageTypeDefOf.Healing && nonlocalInjury != null && nonlocalInjury.nonlocal)
		{
			bodyModel.AddOrHealNonlocalInjury(nonlocalInjury, dinfo.Amount);
		}
		else if (dinfo.Def == DamageTypeDefOf.Stun || dinfo.Def == DamageTypeDefOf.EMP)
		{
			pawn.stances.stunner.Notify_DamageApplied(dinfo, !pawn.def.race.isFlesh);
		}
		else if (dinfo.Def == DamageTypeDefOf.Healing)
		{
			if (dinfo.Part.Value.Part == null && dinfo.Part.Value.HealInjury != null && dinfo.Part.Value.HealInjury.All((InjuryDef x) => x.nonlocal))
			{
				InjuryDef def = dinfo.Part.Value.HealInjury.RandomElement();
				int num2 = dinfo.Amount;
				if (num2 < 0)
				{
					num2 = 0;
				}
				bodyModel.AddOrHealNonlocalInjury(def, 0, num2);
			}
			else if (bodyModel.GetInjuredParts().Any())
			{
				int num3 = 0;
				bool flag2 = true;
				Injury injury = null;
				BodyDefPart bodyDefPart2 = dinfo.Part.Value.Part;
				if (bodyDefPart2 == null)
				{
					bodyDefPart2 = bodyModel.GetInjuredParts().RandomElement();
				}
				foreach (Injury injury4 in bodyModel.GetInjuries())
				{
					if (injury4.Part == bodyDefPart2 && (dinfo.Part.Value.HealInjury == null || dinfo.Part.Value.HealInjury.Contains(injury4.def)) && (injury4.damage > num3 || flag2) && !injury4.isOld)
					{
						flag2 = false;
						num3 = injury4.damage;
						injury = injury4;
					}
				}
				if (dinfo.Part.Value.Injury != null)
				{
					injury = dinfo.Part.Value.Injury;
				}
				if (injury != null)
				{
					int num4 = dinfo.Amount;
					if (num4 < 0)
					{
						num4 = 0;
					}
					bodyModel.AddOrHealInjury(injury, dinfo.Def, pawn, involveApparel: false, num4);
				}
			}
		}
		else if (dinfo.Def.harmsHealth)
		{
			Injury injury2 = new Injury();
			if (dinfo.Part.Value.Part != null)
			{
				if (!dinfo.Part.Value.CanMissBodyPart)
				{
					injury2.Part = (from x in bodyModel.GetNotMissingParts()
						where x == dinfo.Part.Value.Part
						select x).FirstOrDefault();
				}
				else
				{
					injury2.Part = bodyModel.GetRandomNotMissingPart();
				}
			}
			else
			{
				injury2.Part = bodyModel.GetRandomNotMissingPart(dinfo.Part.Value.Height, dinfo.Part.Value.Depth);
			}
			injury2.body = pawn.def.race.body;
			if (injury2.Part != null)
			{
				injury2.def = InjuryDefOf.Misc;
				injury2.source = dinfo.Source;
				injury2.damage = dinfo.Amount;
				if (injury2.Part.groups.Contains("FullHead") && dinfo.Def == DamageTypeDefOf.Bullet)
				{
					MoteMaker.ThrowText(new Vector3((float)pawn.Position.x + 1f, pawn.Position.y, (float)pawn.Position.z + 1f), "Headshot".Translate(), Color.white);
				}
				bodyDefPart = injury2.Part;
				bodyModel.AddOrHealInjury(injury2, dinfo.Def, pawn, involveApparel: true);
				if (!injury2.Part.def.isSolid && !injury2.isOld && !Mathf.Approximately(injury2.Part.def.oldInjuryBaseChance, 0f) && !Mathf.Approximately(injury2.def.becomeOldChance, 0f) && Rand.Value <= injury2.Part.def.oldInjuryBaseChance * injury2.def.becomeOldChance && (float)injury2.damage >= (float)injury2.Part.def.GetMaxHealth(pawn) * 0.4f)
				{
					int num5 = 1;
					int num6 = injury2.damage / 2;
					if (num5 <= num6)
					{
						injury2.oldDamageThreshold = Rand.RangeInclusive(num5, num6);
					}
					if (injury2.Part.def.oldInjuryBaseChance >= 0.8f)
					{
						injury2.oldDamageThreshold = injury2.damage;
						injury2.isOld = true;
					}
				}
				if (dinfo.Part.Value.Part == null && !dinfo.Part.Value.Depth.HasValue && injury2.Part.depth == BodyPartDepth.Inside)
				{
					for (BodyDefPart parent = injury2.Part.parent; parent != null; parent = parent.parent)
					{
						if (bodyModel.GetHealth(parent) != 0)
						{
							Injury injury3 = new Injury();
							injury3.def = injury2.def;
							injury3.body = injury2.body;
							injury3.damage = dinfo.Amount;
							injury3.source = injury2.source;
							if (injury3.damage <= 0)
							{
								injury3.damage = 1;
							}
							injury3.Part = parent;
							bodyDefPart = injury3.Part;
							bodyModel.AddOrHealInjury(injury3, dinfo.Def, pawn, involveApparel: true);
						}
						if (parent.depth == BodyPartDepth.Outside)
						{
							break;
						}
					}
				}
				if (pawn.psychology != null && pawn.thinker != null && dinfo.Def.battleWound)
				{
					pawn.psychology.thoughts.TryGainThought(ThoughtDef.Named("BattleWounded"));
				}
			}
		}
		if (dinfo.Def.makesBlood)
		{
			TryDropBloodFilth();
		}
		if (pawn.Faction != null)
		{
			pawn.Faction.Notify_MemberTookDamage(pawn, dinfo);
			if (pawn.Faction == Faction.OfColony && dinfo.Def.externalViolence)
			{
				Find.StoryWatcher.watcherDanger.Notify_ColonistHarmedExternally();
			}
		}
		if (bodyModel.ShouldBeDead())
		{
			PawnKilled(dinfo);
			return;
		}
		if (dinfo.Def.externalViolence)
		{
			SoundDef soundDef = ((pawn.kindDef.soundWounded == null) ? pawn.def.race.soundWounded : pawn.kindDef.soundWounded);
			soundDef.PlayOneShot(SoundInfo.InWorld(pawn));
		}
		if (dinfo.Def == DamageTypeDefOf.Flame)
		{
			pawn.TryIgnite(Rand.Range(0.15f, 0.25f));
		}
		if (!Incapacitated && (!Conscious || !CanMove || PainShock))
		{
			if (!pawn.IsColonist && !forceIncap && Rand.Value > 0.35f && pawn.def.race.humanoid)
			{
				if (!forceIncap)
				{
					ApplyDamage(new DamageInfo(DamageTypeDefOf.Bleeding, 30, null));
					return;
				}
				forceIncap = false;
				NewlyIncapacitated();
			}
			else
			{
				NewlyIncapacitated();
			}
		}
		if (Incapacitated && Conscious && CanMove && !PainShock)
		{
			NewlyCapacitated();
		}
		if (pawn.psychology != null)
		{
			pawn.psychology.Notify_DamageTaken(dinfo);
		}
		if (bodyDefPart != null && bodyDefPart != pawn.RaceProps.body.corePart && bodyDefPart.parent != null && bodyModel.GetHealth(bodyDefPart.parent) != 0 && dinfo.Def.harmsHealth && allowFragmentation && dinfo.Amount >= 10 && (pawn.RaceProps.healthScale < 0.5f || Mathf.Approximately(pawn.RaceProps.healthScale, 0.5f)))
		{
			DamageInfo dinfo3 = dinfo;
			BodyPartDamageInfo info = new BodyPartDamageInfo(bodyDefPart.parent, canMissBodyPart: false);
			dinfo3.ForceSetPart(info);
			ApplyDamage(dinfo3, allowFragmentation: false);
		}
	}

	private void PawnKilled(DamageInfo dinfo)
	{
		Health = 0;
		if (this.pawn.holder != null)
		{
			this.pawn.holder.TryDrop(this.pawn, ((Pawn_CarryHands)this.pawn.holder.owner).pawn.Position, ThingPlaceMode.Near, out var _);
		}
		if (dinfo.Def.externalViolence)
		{
			SoundDef soundDef = ((this.pawn.kindDef.soundDeath == null) ? this.pawn.def.race.soundDeath : this.pawn.kindDef.soundDeath);
			soundDef.PlayOneShot(SoundInfo.InWorld(this.pawn.Position));
		}
		this.pawn.Destroy(DestroyMode.Kill);
		if (this.pawn.RaceProps.humanoid)
		{
			foreach (Pawn allPawn in Find.ListerPawns.AllPawns)
			{
				if (allPawn.psychology != null && allPawn.Position.WithinHorizontalDistanceOf(this.pawn.Position, 12f) && GenSight.LineOfSight(this.pawn.Position, allPawn.Position) && !allPawn.Sleeping())
				{
					if (allPawn.Faction == this.pawn.Faction)
					{
						allPawn.psychology.thoughts.TryGainThought(ThoughtDef.Named("WitnessedDeathAlly"));
						continue;
					}
					allPawn.psychology.thoughts.TryGainThought(ThoughtDef.Named("WitnessedDeathStranger"));
					allPawn.psychology.thoughts.TryGainThought(ThoughtDef.Named("WitnessedDeathStrangerBloodlust"));
				}
			}
			if (dinfo.Def.externalViolence && dinfo.Instigator != null && dinfo.Instigator is Pawn pawn && pawn.psychology != null && pawn.story != null)
			{
				pawn.psychology.thoughts.TryGainThought(ThoughtDef.Named("KilledHumanoidBloodlust"));
			}
		}
		if (this.pawn.Faction == Faction.OfColony)
		{
			string text = string.Format(dinfo.Def.deathMessage, this.pawn.Nickname);
			if (!text.NullOrEmpty())
			{
				text = GenText.TextAdjustedFor(this.pawn, text);
				Messages.Message(text, MessageSound.Negative);
			}
			Find.StoryWatcher.statsRecord.colonistsKilled++;
		}
		Corpse corpse = (Corpse)ThingMaker.MakeThing(this.pawn.RaceProps.corpseDef);
		corpse.sourcePawn = this.pawn;
		GenPlace.TryPlaceThing(corpse, this.pawn.Position, ThingPlaceMode.Direct);
		corpse.rotation = this.pawn.rotation;
		corpse.SetForbidden(value: true);
		if (this.pawn.RaceProps.deathAction != null)
		{
			this.pawn.RaceProps.deathAction(this.pawn);
		}
	}

	private void NewlyIncapacitated()
	{
		if (incapacitated)
		{
			Log.Error(string.Concat(pawn, " was incapacitated more than once."));
			return;
		}
		incapacitated = true;
		ticksToNextBleed = 4150;
		pawn.NewlyIncapacitated();
		if (pawn.HostileTo(Faction.OfColony))
		{
			Find.ConceptTracker.TeachOpportunity(ConceptDefOf.Capturing, pawn, OpportunityType.Important);
		}
		if (pawn.Faction == Faction.OfColony)
		{
			Find.ConceptTracker.TeachOpportunity(ConceptDefOf.Rescuing, pawn, OpportunityType.Critical);
		}
		bodyModel.ExtraPain += 70;
	}

	private void NewlyCapacitated()
	{
		if (!incapacitated)
		{
			Log.Error(string.Concat(pawn, " was un-incapacitated more than once."));
			return;
		}
		incapacitated = false;
		if (pawn.Faction == Faction.OfColony)
		{
			Messages.Message(pawn.Label + " is no longer incapacitated.", MessageSound.Benefit);
		}
	}

	private void TryDropBloodFilth()
	{
		if (pawn.RaceProps.isFlesh && Rand.Value < 0.5f)
		{
			ThingDef named = DefDatabase<ThingDef>.GetNamed("FilthBlood");
			FilthMaker.MakeFilth(pawn.PositionCarried, named, pawn.Label);
		}
	}

	public void ForceIncap()
	{
		if (!Incapacitated)
		{
			BodyDefPart corePart = pawn.def.race.body.corePart;
			int health = bodyModel.GetHealth(corePart);
			int num = (int)(0.4f * (float)corePart.def.GetMaxHealth(pawn));
			bodyModel.ExtraPain += (int)(80f * bodyModel.maxPainLevelMultiplier);
			int amount = 1;
			if (health > num)
			{
				amount = health - num;
			}
			if (health > 1)
			{
				BodyPartDamageInfo value = new BodyPartDamageInfo(corePart, canMissBodyPart: false);
				forceIncap = true;
				ApplyDamage(new DamageInfo(DamageTypeDefOf.Blunt, amount, null, value));
			}
		}
	}
}
