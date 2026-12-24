using UnityEngine;

namespace Verse;

public struct DamageInfo
{
	private DamageTypeDef defInt;

	private int amountInt;

	private Thing instigatorInt;

	private float directionInt;

	private BodyPartDamageInfo? partInt;

	private ThingDef sourceInt;

	public DamageTypeDef Def => defInt;

	public float Direction => directionInt;

	public Thing Instigator => instigatorInt;

	public BodyPartDamageInfo? Part => partInt;

	public ThingDef Source => sourceInt;

	public int Amount
	{
		get
		{
			if (!DebugSettings.damageEnabled)
			{
				return 0;
			}
			return amountInt;
		}
	}

	public DamageInfo(DamageTypeDef def, int amount, Thing instigator, BodyPartDamageInfo? part = null, ThingDef source = null)
	{
		defInt = def;
		amountInt = amount;
		instigatorInt = instigator;
		directionInt = Rand.RangeInclusive(0, 359);
		partInt = part;
		sourceInt = source;
	}

	public DamageInfo(DamageTypeDef def, int amount, Thing instigator, float direction, BodyPartDamageInfo? part = null, ThingDef source = null)
	{
		defInt = def;
		amountInt = amount;
		instigatorInt = instigator;
		directionInt = direction;
		partInt = part;
		sourceInt = source;
	}

	public DamageInfo(DamageTypeDef def, int amount, Thing instigator, Vector3 direction, BodyPartDamageInfo? part = null, ThingDef source = null)
	{
		defInt = def;
		amountInt = amount;
		instigatorInt = instigator;
		partInt = part;
		sourceInt = source;
		if (direction.x != 0f || direction.z != 0f)
		{
			directionInt = Quaternion.LookRotation(direction).eulerAngles.y;
		}
		else
		{
			directionInt = Rand.RangeInclusive(0, 359);
		}
	}

	public DamageInfo(DamageInfo cloneSource)
	{
		defInt = cloneSource.defInt;
		amountInt = cloneSource.amountInt;
		instigatorInt = cloneSource.instigatorInt;
		directionInt = cloneSource.directionInt;
		partInt = cloneSource.partInt;
		sourceInt = cloneSource.sourceInt;
	}

	public void ForceSetAmount(int newAmount)
	{
		amountInt = newAmount;
	}

	public void ForceSetPart(BodyPartDamageInfo info)
	{
		partInt = info;
	}

	public override string ToString()
	{
		return string.Concat("(def=", defInt, ", amount= ", amountInt, ", instigator=", instigatorInt, ", dir=", directionInt.ToString("####.0"), ")");
	}
}
