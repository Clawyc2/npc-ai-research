using System.Runtime.InteropServices;
using UnityEngine;

namespace Verse;

public static class Scribe_Values
{
	public static void LookValue<T>(ref T value, string label, [Optional] T defaultValue, bool forceSave = false)
	{
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			if (typeof(T) == typeof(TargetPack))
			{
				Log.Error("TargetPacks must be saved with LookTarget.");
			}
			else if (typeof(Saveable).IsAssignableFrom(typeof(T)))
			{
				Debug.LogWarning(string.Concat("Using Look with a Saveable reference (", value, "). Use LookSaveable instead."));
			}
			else if (typeof(Thing).IsAssignableFrom(typeof(T)))
			{
				Debug.LogWarning(string.Concat("Using Look with a Thing reference (", value, "). Use LookThingRef instead."));
			}
			else if (forceSave || (value == null && defaultValue != null) || (value != null && !value.Equals(defaultValue)))
			{
				Scribe.WriteElement(label, value.ToString());
			}
		}
		else if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			value = ScribeExtractor.ValueFromNode(Scribe.curParent[label], defaultValue);
		}
	}
}
