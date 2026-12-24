using System;
using RimWorld;

namespace Verse;

public static class XmlLoadHelper
{
	public static Def GetDef(Type type, string targetDefName)
	{
		if (type == typeof(SoundDef))
		{
			return SoundDef.Named(targetDefName);
		}
		if (type == typeof(PawnOutfitDef))
		{
			return DefDatabase<PawnOutfitDef>.GetNamedSilentFail(targetDefName);
		}
		return (Def)GenGeneric.InvokeStaticMethodOnGenericType(typeof(DefDatabase<>), type, "GetNamedSilentFail", targetDefName);
	}

	public static T TryResolveDef<T>(string defName, FailMode failReportMode)
	{
		T val = (T)(object)GetDef(typeof(T), defName);
		if (val != null)
		{
			return val;
		}
		if (failReportMode == FailMode.LogErrors)
		{
			Log.Error(string.Concat("Could not resolve cross-reference to ", typeof(T), " named ", defName));
		}
		return default(T);
	}
}
