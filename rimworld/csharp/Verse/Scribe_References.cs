using UnityEngine;

namespace Verse;

public static class Scribe_References
{
	public static void LookReference<T>(ref T refee, string label) where T : LoadReferenceable
	{
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			if (refee == null)
			{
				Scribe.WriteElement(label, "null");
				return;
			}
			if (Debug.isDebugBuild && (object)refee is Thing thing)
			{
				if (thing.Destroyed)
				{
					Log.Error(string.Concat("Tried to save a thing reference to destroyed thing ", refee, ". Saving null ref."));
					Scribe.WriteElement(label, "null");
					return;
				}
				if (!thing.def.HasThingIDNumber)
				{
					Log.Error("Trying to cross-reference save Thing which lacks ID number: " + refee);
					Scribe.WriteElement(label, "null");
					return;
				}
				if (thing.IsSaveCompressible())
				{
					Log.Error("Trying to save a reference to a thing that will be compressed away: " + refee);
					Scribe.WriteElement(label, "null");
					return;
				}
			}
			string uniqueLoadID = refee.GetUniqueLoadID();
			Scribe.WriteElement(label, uniqueLoadID);
		}
		else if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			string targetLoadID = Scribe.curParent[label]?.InnerText;
			LoadIDsWantedBank.RegisterLoadIDReadFromXml(targetLoadID);
		}
		else if (Scribe.mode == LoadSaveMode.ResolvingCrossRefs)
		{
			refee = LoadCrossRefHandler.NextResolvedRef<T>();
		}
	}
}
