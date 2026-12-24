using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;

namespace Verse;

public class BodyModel : Saveable
{
	public const int MaxNonlocalInjuryDamage = 30;

	public const float MaxPainLevel = 80f;

	public const float BonusChanceForOldInjuryToNotAppearIfTreatedBad = 0.4f;

	public const float BonusChanceForOldInjuryToNotAppearIfTreatedWell = 1f;

	private const float MaxBleedingLevel = 80f;

	private Pawn pawn;

	public List<Injury> injuries = new List<Injury>();

	public List<NonlocalInjury> nonlocalInjuries = new List<NonlocalInjury>();

	private List<MissingBodyPart> missingParts = new List<MissingBodyPart>();

	private int extraPain;

	private List<float> cachedActivitiesEfficiency;

	private List<MissingBodyPart> cachedMissingPartsCommonAncestors;

	public float maxPainLevelMultiplier = 1f;

	public IEnumerable<InjuryDef> NaturallyHealedLocalInjuriesDefs
	{
		get
		{
			foreach (InjuryDef def in DefDatabase<InjuryDef>.AllDefs)
			{
				if (!def.nonlocal && def.naturallyHealed)
				{
					yield return def;
				}
			}
		}
	}

	public float Pain
	{
		get
		{
			if (!pawn.RaceProps.isFlesh)
			{
				return 0f;
			}
			if (pawn.healthTracker.Health == 0)
			{
				return 0f;
			}
			float num = 0f;
			for (int i = 0; i < injuries.Count; i++)
			{
				num += injuries[i].Pain;
			}
			float value = num / (80f * maxPainLevelMultiplier * pawn.RaceProps.healthScale) + (float)extraPain / (80f * maxPainLevelMultiplier);
			return Mathf.Clamp(value, 0f, 1f);
		}
	}

	public int ExtraPain
	{
		get
		{
			return extraPain;
		}
		set
		{
			if (extraPain != value)
			{
				extraPain = value;
				if (extraPain < 0)
				{
					extraPain = 0;
				}
				CacheActivitiesEfficiency();
			}
		}
	}

	public float BleedingRate
	{
		get
		{
			if (!pawn.RaceProps.isFlesh)
			{
				return 0f;
			}
			if (pawn.healthTracker.Health == 0)
			{
				return 0f;
			}
			float num = 0f;
			for (int i = 0; i < injuries.Count; i++)
			{
				num += injuries[i].Bleeding;
			}
			if (cachedMissingPartsCommonAncestors == null)
			{
				CacheMissingPartsCommonAncestors();
			}
			for (int j = 0; j < cachedMissingPartsCommonAncestors.Count; j++)
			{
				num += cachedMissingPartsCommonAncestors[j].GetBleeding(pawn);
			}
			float value = num / (80f * pawn.RaceProps.healthScale);
			return Mathf.Clamp(value, 0f, 1f);
		}
	}

	public BodyModel(Pawn newPawn)
	{
		pawn = newPawn;
	}

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref injuries, "injuries", LookMode.Deep);
		Scribe_Collections.LookList(ref nonlocalInjuries, "nonlocalInjuries", LookMode.Deep);
		Scribe_Collections.LookList(ref missingParts, "missingParts", LookMode.Deep);
		Scribe_Values.LookValue(ref extraPain, "extraPain", 0);
		Scribe_Values.LookValue(ref maxPainLevelMultiplier, "maxPainLevelMultiplier", 0f);
		if (Scribe.mode == LoadSaveMode.ResolvingCrossRefs)
		{
			CacheActivitiesEfficiency();
			CacheMissingPartsCommonAncestors();
		}
	}

	public BodyDefPart GetBrain()
	{
		foreach (BodyDefPart notMissingPart in GetNotMissingParts())
		{
			foreach (Pair<PawnActivity, string> activity in notMissingPart.def.Activities)
			{
				if (activity.First == PawnActivity.Consciousness)
				{
					return notMissingPart;
				}
			}
		}
		return null;
	}

	public bool ShouldBeDead()
	{
		if (pawn.healthTracker.Health == 0)
		{
			return true;
		}
		if (pawn.def.race.isFlesh)
		{
			bool flag = false;
			foreach (NonlocalInjury nonlocalInjury in GetNonlocalInjuries())
			{
				if (nonlocalInjury.damage >= 30)
				{
					flag = true;
					break;
				}
			}
			if (!IsCapableOf(PawnActivity.Consciousness) || !IsCapableOf(PawnActivity.BloodFiltration) || !IsCapableOf(PawnActivity.BloodPumping) || !IsCapableOf(PawnActivity.Breathing) || !IsCapableOf(PawnActivity.Metabolism) || flag)
			{
				return true;
			}
		}
		else if (!IsCapableOf(PawnActivity.Consciousness))
		{
			return true;
		}
		return false;
	}

	public float GetBloodLoss()
	{
		for (int i = 0; i < nonlocalInjuries.Count; i++)
		{
			if (nonlocalInjuries[i].def == InjuryDefOf.BloodLoss)
			{
				return (float)nonlocalInjuries[i].damage / 30f;
			}
		}
		return 0f;
	}

	public bool IsCapableOf(PawnActivity activity)
	{
		return !Mathf.Approximately(GetEfficiency(activity), 0f);
	}

	public float GetEfficiency(PawnActivity activity)
	{
		if (pawn.healthTracker.Health == 0)
		{
			return 0f;
		}
		if (cachedActivitiesEfficiency == null)
		{
			CacheActivitiesEfficiency();
		}
		return cachedActivitiesEfficiency[(int)activity];
	}

	public float GetEfficiency(BodyDefPart part)
	{
		return (float)GetHealth(part) / (float)part.def.GetMaxHealth(pawn);
	}

	private float GetWorstEfficiencyOfActivityRequiredToLive()
	{
		float num = GetEfficiency(PawnActivity.Consciousness);
		if (pawn.def.race.isFlesh)
		{
			float efficiency = GetEfficiency(PawnActivity.BloodFiltration);
			if (efficiency < num)
			{
				num = efficiency;
			}
			efficiency = GetEfficiency(PawnActivity.BloodPumping);
			if (efficiency < num)
			{
				num = efficiency;
			}
			efficiency = GetEfficiency(PawnActivity.Breathing);
			if (efficiency < num)
			{
				num = efficiency;
			}
			efficiency = GetEfficiency(PawnActivity.Metabolism);
			if (efficiency < num)
			{
				num = efficiency;
			}
		}
		float efficiency2 = GetEfficiency(pawn.def.race.body.corePart);
		if (efficiency2 < num)
		{
			num = efficiency2;
		}
		foreach (NonlocalInjury nonlocalInjury in GetNonlocalInjuries())
		{
			float num2 = 1f - (float)nonlocalInjury.damage / 30f;
			if (num2 < num)
			{
				num = num2;
			}
		}
		if (!Mathf.Approximately(num, 0f) && !GetMissingParts().Any() && !(from x in GetNonlocalInjuries()
			where x.damage > 0
			select x).Any() && !(from x in GetInjuries()
			where !x.isOld
			select x).Any())
		{
			num = 1f;
		}
		return Mathf.Clamp(num, 0f, 1f);
	}

	private void CacheActivitiesEfficiency()
	{
		cachedActivitiesEfficiency = new List<float>();
		foreach (int value in Enum.GetValues(typeof(PawnActivity)))
		{
			cachedActivitiesEfficiency.Add(GetEfficiency_noCache((PawnActivity)value));
		}
		pawn.healthTracker.HealthNormalized = GetWorstEfficiencyOfActivityRequiredToLive();
	}

	private float GetEfficiency_noCache(PawnActivity activity)
	{
		BodyDef body = pawn.def.race.body;
		if (body == null)
		{
			return 1f;
		}
		float num = 0f;
		bool flag = true;
		foreach (string activityGroup in body.GetActivityGroups(activity))
		{
			float num2 = 0f;
			int num3 = 0;
			foreach (BodyDefPart part in body.GetParts(activity, activityGroup))
			{
				float efficiency = GetEfficiency(part);
				num2 += efficiency;
				num3++;
			}
			float num4 = num2 / (float)num3;
			if (num4 < num || flag)
			{
				flag = false;
				num = num4;
			}
		}
		if (num < 0f)
		{
			num = 0f;
		}
		return num;
	}

	public int GetHealth(BodyDefPart part)
	{
		if (part == null)
		{
			return 0;
		}
		for (int i = 0; i < missingParts.Count; i++)
		{
			if (missingParts[i].Part == part)
			{
				return 0;
			}
		}
		int num = part.def.GetMaxHealth(pawn);
		for (int j = 0; j < injuries.Count; j++)
		{
			if (injuries[j].Part == part)
			{
				num -= injuries[j].damage;
			}
		}
		if (num < 0)
		{
			num = 0;
		}
		return num;
	}

	public IEnumerable<NonlocalInjury> GetNonlocalInjuries()
	{
		for (int i = 0; i < nonlocalInjuries.Count; i++)
		{
			yield return nonlocalInjuries[i];
		}
	}

	public IEnumerable<Injury> GetInjuries()
	{
		for (int i = 0; i < injuries.Count; i++)
		{
			yield return injuries[i];
		}
	}

	public IEnumerable<Injury> GetInjuries(BodyDefPart part)
	{
		for (int i = 0; i < injuries.Count; i++)
		{
			if (injuries[i].Part == part)
			{
				yield return injuries[i];
			}
		}
	}

	public IEnumerable<Injury> GetTreatedInjuries()
	{
		return from x in GetInjuries()
			where x.isTreated
			select x;
	}

	public IEnumerable<Injury> GetTreatedAndHealingInjuries()
	{
		return from x in GetInjuries()
			where x.IsTreatedAndHealing
			select x;
	}

	public IEnumerable<Injury> GetTreatableInjuries()
	{
		foreach (Injury inj in GetInjuries())
		{
			if (!inj.isTreated && !inj.isOld)
			{
				yield return inj;
			}
		}
	}

	public bool AnyTreatedAndHealingInjury()
	{
		for (int i = 0; i < injuries.Count; i++)
		{
			if (injuries[i].IsTreatedAndHealing)
			{
				return true;
			}
		}
		return false;
	}

	public bool AnyTreatableInjury()
	{
		for (int i = 0; i < injuries.Count; i++)
		{
			if (!injuries[i].isTreated && !injuries[i].isOld)
			{
				return true;
			}
		}
		return false;
	}

	public void AddOrHealInjury(Injury injury, DamageTypeDef damage = null, Pawn pawn = null, bool involveApparel = false, int heal = 0)
	{
		if (injury.Part == null)
		{
			return;
		}
		if (damage == DamageTypeDefOf.Healing)
		{
			if (heal < 0)
			{
				heal = 0;
			}
			if (!injury.isOld && injury.oldDamageThreshold <= injury.damage && injury.oldDamageThreshold >= injury.damage - heal)
			{
				bool flag = false;
				if (injury.IsTreatedWell && Rand.Value <= 1f)
				{
					flag = true;
				}
				if (injury.isTreated && !injury.IsTreatedWell && Rand.Value <= 0.4f)
				{
					flag = true;
				}
				if (flag)
				{
					injury.damage -= heal;
					injury.oldDamageThreshold = 9999;
				}
				else
				{
					injury.damage = injury.oldDamageThreshold;
					injury.isOld = true;
				}
			}
			else
			{
				injury.damage -= heal;
			}
			if (injury.damage <= 0)
			{
				injury.damage = 0;
				injuries.Remove(injury);
			}
			CacheActivitiesEfficiency();
			return;
		}
		if (damage != null)
		{
			injury.def = damage.injury;
			if (injury.Part.def.skinCovered && damage.skinInjury != null)
			{
				injury.def = damage.skinInjury;
			}
			if (injury.Part.def.isSolid && damage.solidInjury != null)
			{
				injury.def = damage.solidInjury;
			}
		}
		if (injury.def == null)
		{
			injury.def = InjuryDefOf.Misc;
		}
		if ((injury.isOld && Mathf.Approximately(injury.def.becomeOldChance, 0f)) || (injury.isOld && Mathf.Approximately(injury.Part.def.oldInjuryBaseChance, 0f)))
		{
			return;
		}
		if (involveApparel && pawn != null && pawn.apparel != null)
		{
			float num = injury.damage;
			if (pawn.apparel != null)
			{
				num *= 1f - pawn.apparel.GetDamageAbsorption(injury.Part, injury.def);
			}
			if (num < 1f)
			{
				num = 1f;
			}
			injury.damage = Mathf.RoundToInt(num);
		}
		int startTicks = 0;
		if (Find.Map != null && Find.Map.tickManager != null)
		{
			startTicks = Find.Map.tickManager.tickCount;
		}
		injury.startTicks = startTicks;
		bool flag2 = false;
		if (injury.def.combine && !injury.isOld && !injury.isTreated)
		{
			Injury injury2 = (from x in GetInjuries()
				where x.Part == injury.Part && x.def == injury.def && !x.isTreated && !x.isOld
				select x).LastOrDefault();
			if (injury2 != null)
			{
				injury2.damage += injury.damage;
				injury2.startTicks = startTicks;
				flag2 = true;
			}
		}
		if (!flag2)
		{
			injuries.Add(injury);
		}
		CacheActivitiesEfficiency();
		if (GetHealth(injury.Part) == 0)
		{
			if (injury.Part != pawn.def.race.body.corePart)
			{
				RemovePart(injury.Part, injury.def);
				CacheMissingPartsCommonAncestors();
			}
			extraPain += injury.Part.def.GetMaxHealth(pawn);
			CacheActivitiesEfficiency();
		}
	}

	public void AddOrHealNonlocalInjury(InjuryDef def, int damage, int heal = 0)
	{
		if (damage < 0)
		{
			damage = 0;
		}
		if (heal < 0)
		{
			heal = 0;
		}
		NonlocalInjury nonlocalInjury = nonlocalInjuries.Where((NonlocalInjury x) => x.def == def).FirstOrDefault();
		if (nonlocalInjury != null)
		{
			nonlocalInjury.damage += damage;
		}
		else
		{
			nonlocalInjury = new NonlocalInjury();
			nonlocalInjury.damage = damage;
			nonlocalInjury.def = def;
			nonlocalInjury.ticksToNextHeal = 1000;
			nonlocalInjuries.Add(nonlocalInjury);
		}
		nonlocalInjury.damage -= heal;
		if (nonlocalInjury.damage <= 0)
		{
			nonlocalInjuries.Remove(nonlocalInjury);
		}
		CacheActivitiesEfficiency();
	}

	public bool AnyNaturallyHealedInjuredParts()
	{
		for (int i = 0; i < injuries.Count; i++)
		{
			if (!injuries[i].def.nonlocal && injuries[i].def.naturallyHealed && !injuries[i].isOld)
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<BodyDefPart> GetInjuredParts()
	{
		return injuries.Select((Injury x) => x.Part).Distinct();
	}

	public IEnumerable<BodyDefPart> GetNaturallyHealedInjuredParts()
	{
		foreach (BodyDefPart part in GetInjuredParts())
		{
			foreach (Injury injury in GetInjuries(part))
			{
				if (!injury.def.nonlocal && injury.def.naturallyHealed && !injury.isOld)
				{
					yield return part;
					break;
				}
			}
		}
	}

	public IEnumerable<BodyDefPart> GetTreatedInjuredParts()
	{
		return (from x in GetTreatedInjuries()
			select x.Part).Distinct();
	}

	public IEnumerable<BodyDefPart> GetTreatedAndHealingInjuredParts()
	{
		return (from x in GetTreatedAndHealingInjuries()
			select x.Part).Distinct();
	}

	public IEnumerable<MissingBodyPart> GetMissingParts()
	{
		for (int i = 0; i < missingParts.Count; i++)
		{
			yield return missingParts[i];
		}
	}

	public IEnumerable<MissingBodyPart> GetMissingPartsCommonAncestors()
	{
		if (cachedMissingPartsCommonAncestors == null)
		{
			CacheMissingPartsCommonAncestors();
		}
		foreach (MissingBodyPart cachedMissingPartsCommonAncestor in cachedMissingPartsCommonAncestors)
		{
			yield return cachedMissingPartsCommonAncestor;
		}
	}

	public IEnumerable<BodyDefPart> GetNotMissingParts(BodyPartHeight? height = null, BodyPartDepth? depth = null)
	{
		foreach (BodyDefPart part in pawn.def.race.body.GetParts())
		{
			bool OK = true;
			if (GetMissingParts().Any((MissingBodyPart x) => x.Part == part))
			{
				OK = false;
			}
			if (height.HasValue && (part.height != height.GetValueOrDefault() || !height.HasValue))
			{
				OK = false;
			}
			if (depth.HasValue && (part.depth != depth.GetValueOrDefault() || !depth.HasValue))
			{
				OK = false;
			}
			if (OK)
			{
				yield return part;
			}
		}
	}

	public BodyDefPart GetRandomNotMissingPart(BodyPartHeight? height = null, BodyPartDepth? depth = null)
	{
		IEnumerable<BodyDefPart> enumerable = Enumerable.Empty<BodyDefPart>();
		if (GetNotMissingParts(height, depth).Any())
		{
			enumerable = GetNotMissingParts(height, depth);
		}
		else if (GetNotMissingParts(null, depth).Any())
		{
			enumerable = GetNotMissingParts(null, depth);
		}
		if (!enumerable.Any())
		{
			return null;
		}
		float max = enumerable.Sum((BodyDefPart x) => x.absoluteFleshCoverage);
		float num = Rand.Range(0f, max);
		float num2 = 0f;
		foreach (BodyDefPart item in enumerable)
		{
			num2 += item.absoluteFleshCoverage;
			if (num <= num2)
			{
				return item;
			}
		}
		return enumerable.Last();
	}

	public bool AnyFreshMissingPartsCommonAncestor()
	{
		if (cachedMissingPartsCommonAncestors == null)
		{
			CacheMissingPartsCommonAncestors();
		}
		for (int i = 0; i < cachedMissingPartsCommonAncestors.Count; i++)
		{
			if (cachedMissingPartsCommonAncestors[i].IsFresh)
			{
				return true;
			}
		}
		return false;
	}

	private void RemovePart(BodyDefPart part, InjuryDef lastInjury)
	{
		if (!missingParts.Any((MissingBodyPart x) => x.Part == part))
		{
			MissingBodyPart missingBodyPart = new MissingBodyPart();
			missingBodyPart.Part = part;
			missingBodyPart.IsFresh = true;
			missingBodyPart.body = pawn.def.race.body;
			missingBodyPart.lastInjury = lastInjury;
			missingBodyPart.startTicks = Find.TickManager.tickCount;
			missingParts.Add(missingBodyPart);
		}
		for (int i = 0; i < injuries.Count; i++)
		{
			if (injuries[i].Part == part)
			{
				injuries.Remove(injuries[i]);
				i--;
			}
		}
		for (int j = 0; j < part.parts.Count; j++)
		{
			RemovePart(part.parts[j], lastInjury);
		}
	}

	private void CacheMissingPartsCommonAncestors()
	{
		if (cachedMissingPartsCommonAncestors == null)
		{
			cachedMissingPartsCommonAncestors = new List<MissingBodyPart>();
		}
		else
		{
			cachedMissingPartsCommonAncestors.Clear();
		}
		Queue<BodyDefPart> queue = new Queue<BodyDefPart>();
		queue.Enqueue(pawn.def.race.body.corePart);
		while (queue.Count != 0)
		{
			BodyDefPart node = queue.Dequeue();
			MissingBodyPart missingBodyPart = (from x in GetMissingParts()
				where x.Part == node
				select x).FirstOrDefault();
			if (missingBodyPart != null)
			{
				cachedMissingPartsCommonAncestors.Add(missingBodyPart);
				continue;
			}
			for (int i = 0; i < node.parts.Count; i++)
			{
				queue.Enqueue(node.parts[i]);
			}
		}
	}
}
