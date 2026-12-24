using Verse;

namespace RimWorld;

public static class ForbiddableUtility
{
	public static void SetForbidden(this Thing t, bool value, bool warnOnFail = true)
	{
		if (t == null)
		{
			if (warnOnFail)
			{
				Log.Error("Tried to SetForbidden on null Thing.");
			}
			return;
		}
		if (!(t is ThingWithComponents thingWithComponents))
		{
			if (warnOnFail)
			{
				Log.Error("Tried to SetForbidden on non-ThingWithComponents Thing " + t);
			}
			return;
		}
		CompForbiddable comp = thingWithComponents.GetComp<CompForbiddable>();
		if (comp == null)
		{
			if (warnOnFail)
			{
				Log.Error("Tried to SetForbidden on non-Forbiddable Thing " + t);
			}
		}
		else
		{
			comp.forbidden = value;
		}
	}

	public static bool IsForbidden(this Thing t, Faction fac)
	{
		if (fac == null)
		{
			return false;
		}
		if (fac != Faction.OfColony)
		{
			return false;
		}
		if (!(t is ThingWithComponents thingWithComponents))
		{
			return false;
		}
		CompForbiddable comp = thingWithComponents.GetComp<CompForbiddable>();
		if (comp == null)
		{
			return false;
		}
		if (comp.forbidden)
		{
			return true;
		}
		return false;
	}
}
