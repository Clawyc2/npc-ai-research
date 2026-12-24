namespace Verse;

public class ThingAmount
{
	public ThingDef thingDef;

	public int count;

	public ThingAmount()
	{
	}

	public ThingAmount(ThingDef rDef, int amount)
	{
		thingDef = rDef;
		count = amount;
	}

	public override string ToString()
	{
		return "(" + count + "x " + ((thingDef == null) ? "null" : thingDef.defName) + ")";
	}
}
