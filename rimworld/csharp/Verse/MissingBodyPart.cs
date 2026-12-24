namespace Verse;

public class MissingBodyPart : Saveable
{
	private const int TicksAfterNoLongerFresh = 60000;

	public BodyDef body;

	public InjuryDef lastInjury;

	public int startTicks;

	private bool isFresh;

	private int partIndex;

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

	public bool IsFresh
	{
		get
		{
			if (!isFresh)
			{
				return false;
			}
			if (Part.def.isSolid)
			{
				return false;
			}
			if (Part.depth == BodyPartDepth.Inside)
			{
				return false;
			}
			if (startTicks + 60000 <= Find.TickManager.tickCount)
			{
				return false;
			}
			return true;
		}
		set
		{
			isFresh = value;
		}
	}

	public string Label => Part.def.label;

	public float GetBleeding(Pawn pawn)
	{
		if (!IsFresh)
		{
			return 0f;
		}
		return (float)Part.def.GetMaxHealth(pawn) * 0.75f;
	}

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref body, "body");
		Scribe_Defs.LookDef(ref lastInjury, "lastInjury");
		Scribe_Values.LookValue(ref startTicks, "startTicks", 0);
		Scribe_Values.LookValue(ref isFresh, "isFresh", defaultValue: false);
		Scribe_Values.LookValue(ref partIndex, "part", 0);
		if (Scribe.mode == LoadSaveMode.ResolvingCrossRefs)
		{
			part = body.GetPart(partIndex);
		}
	}
}
