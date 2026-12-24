namespace Verse;

public struct ThingRequest
{
	public ThingDef singleDef;

	public ThingRequestGroup group;

	public static ThingRequest ForDef(ThingDef singleDef)
	{
		ThingRequest result = default(ThingRequest);
		result.singleDef = singleDef;
		result.group = ThingRequestGroup.Everything;
		return result;
	}

	public static ThingRequest ForGroup(ThingRequestGroup group)
	{
		ThingRequest result = default(ThingRequest);
		result.singleDef = null;
		result.group = group;
		return result;
	}

	public bool Accepts(Thing t)
	{
		if (singleDef != null)
		{
			return t.def == singleDef;
		}
		if (group != ThingRequestGroup.Everything)
		{
			return group.Includes(t.def);
		}
		return true;
	}

	public override string ToString()
	{
		string text = ((singleDef == null) ? ("group " + group) : ("singleDef " + singleDef.defName));
		return "ThingRequest(" + text + ")";
	}
}
