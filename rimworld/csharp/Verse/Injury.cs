using System.Text;
using UnityEngine;

namespace Verse;

public class Injury : Saveable
{
	private const int BaseTicksAfterNoLongerBleeding = 40000;

	public InjuryDef def;

	public BodyDef body;

	public int damage;

	public ThingDef source;

	public bool isTreated;

	public float treatmentQuality;

	public bool isOld;

	public int oldDamageThreshold = 9999;

	public int startTicks;

	private int partIndex = -1;

	public static float TreatedWellThreshold = 0.8f;

	private BodyDefPart part;

	public BodyDefPart Part
	{
		get
		{
			if (part == null && partIndex >= 0)
			{
				part = body.GetPart(partIndex);
			}
			return part;
		}
		set
		{
			partIndex = value.index;
			part = value;
		}
	}

	public float Pain
	{
		get
		{
			if (isOld)
			{
				return (float)damage * def.oldPainPerDamage;
			}
			return (float)damage * def.painPerDamage;
		}
	}

	public float Bleeding
	{
		get
		{
			if (Part.def.isSolid || isTreated || isOld)
			{
				return 0f;
			}
			int num = 40000;
			float t = Mathf.Clamp(Mathf.InverseLerp(1f, 30f, damage), 0f, 1f);
			num += (int)Mathf.Lerp(0f, 40000f, t);
			if (startTicks + num <= Find.TickManager.tickCount)
			{
				return 0f;
			}
			return (float)damage * def.bleeding;
		}
	}

	public bool IsTreatedAndHealing => !isOld && isTreated;

	public bool IsTreatedWell => isTreated && treatmentQuality >= TreatedWellThreshold;

	public string Label
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (isOld)
			{
				stringBuilder.Append(def.oldLabel);
			}
			else
			{
				stringBuilder.Append(def.label);
			}
			if (source != null)
			{
				stringBuilder.Append(" (");
				stringBuilder.Append(source.label);
				stringBuilder.Append(")");
			}
			if (isTreated && !isOld)
			{
				stringBuilder.Append(" (");
				if (Part.def.isSolid)
				{
					if (IsTreatedWell)
					{
						stringBuilder.Append(def.solidTreatedWellLabel);
					}
					else
					{
						stringBuilder.Append(def.solidTreatedLabel);
					}
				}
				else if (Part.depth == BodyPartDepth.Inside)
				{
					if (IsTreatedWell)
					{
						stringBuilder.Append(def.innerTreatedWellLabel);
					}
					else
					{
						stringBuilder.Append(def.innerTreatedLabel);
					}
				}
				else if (IsTreatedWell)
				{
					stringBuilder.Append(def.treatedWellLabel);
				}
				else
				{
					stringBuilder.Append(def.treatedLabel);
				}
				stringBuilder.Append(")");
			}
			return stringBuilder.ToString();
		}
	}

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref def, "def");
		Scribe_Defs.LookDef(ref body, "body");
		Scribe_Values.LookValue(ref damage, "damage", 0);
		Scribe_Defs.LookDef(ref source, "source");
		Scribe_Values.LookValue(ref isTreated, "isTreated", defaultValue: false);
		Scribe_Values.LookValue(ref treatmentQuality, "treatmentQuality", 0f);
		Scribe_Values.LookValue(ref isOld, "isOld", defaultValue: false);
		Scribe_Values.LookValue(ref oldDamageThreshold, "oldDamageThreshold", 0);
		Scribe_Values.LookValue(ref partIndex, "part", 0);
		Scribe_Values.LookValue(ref startTicks, "startTicks", 0);
		if (Scribe.mode == LoadSaveMode.ResolvingCrossRefs)
		{
			part = body.GetPart(partIndex);
		}
	}
}
