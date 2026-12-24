namespace Verse.AI;

public class PawnDuty : Saveable
{
	public DutyType type;

	public IntVec3 location = IntVec3.Invalid;

	public IntVec3 fallbackLocation = IntVec3.Invalid;

	public float defendRadius = 28f;

	public PawnDuty()
	{
	}

	public PawnDuty(DutyType type)
	{
		this.type = type;
	}

	public PawnDuty(DutyType type, IntVec3 location)
		: this(type)
	{
		this.location = location;
	}

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref type, "type", DutyType.Undefined, forceSave: true);
		Scribe_Values.LookValue(ref location, "location", IntVec3.Invalid);
		Scribe_Values.LookValue(ref fallbackLocation, "fallbackLocation", IntVec3.Invalid);
	}

	public override string ToString()
	{
		return string.Concat("(", type, " at ", location, ", fallback=", fallbackLocation, ", rad=", defendRadius, ")");
	}
}
