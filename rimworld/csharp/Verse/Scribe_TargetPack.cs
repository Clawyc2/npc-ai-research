namespace Verse;

public static class Scribe_TargetPack
{
	public static readonly IntVec3 PackShouldLoadThingRefValue = new IntVec3(-66666, 9001, 0);

	public static void LookTargetPack(ref TargetPack value, string label)
	{
		LookTargetPack(ref value, label, TargetPack.NullThing);
	}

	public static void LookTargetPack(ref TargetPack value, string label, TargetPack defaultValue)
	{
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			if (!value.Equals(defaultValue))
			{
				Scribe.WriteElement(label, value.ToString());
			}
		}
		else if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			value = ScribeExtractor.TargetPackFromNode(Scribe.curParent[label], defaultValue);
		}
		else if (Scribe.mode == LoadSaveMode.ResolvingCrossRefs)
		{
			Thing thing = LoadCrossRefHandler.NextResolvedRef<Thing>();
			if (value.Loc == PackShouldLoadThingRefValue)
			{
				value = new TargetPack(thing);
			}
		}
	}
}
