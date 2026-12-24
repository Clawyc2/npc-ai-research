using System;
using RimWorld;

namespace Verse;

public class CompProperties
{
	public Type compClass;

	public float explosiveRadius = 1.9f;

	public DamageTypeDef explosiveDamageType = DamageTypeDefOf.Bomb;

	public float startWickHealthPercent = 0.2f;

	public IntRange wickTicks = new IntRange(150, 150);

	public float wickScale = 1f;

	public float overlightRadius;

	public float glowRadius = 14f;

	public ColorInt glowColor = new ColorInt(255, 255, 255, 0) * 1.45f;

	public float storedEnergyMax = 1000f;

	public float efficiency = 0.5f;

	public bool transmitsPower;

	public float basePowerConsumption;

	public bool startElectricalFires;

	public SoundDef soundPowerOn;

	public SoundDef soundPowerOff;

	public SoundDef soundAmbientPowered;

	public static CompProperties Forbiddable
	{
		get
		{
			CompProperties compProperties = new CompProperties();
			compProperties.compClass = typeof(CompForbiddable);
			return compProperties;
		}
	}
}
