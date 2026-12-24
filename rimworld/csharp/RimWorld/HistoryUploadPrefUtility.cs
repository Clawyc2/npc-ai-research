using Verse;

namespace RimWorld;

public static class HistoryUploadPrefUtility
{
	public static string HumanName(this HistoryUploadPref pref)
	{
		return pref switch
		{
			HistoryUploadPref.Unspecified => "Unspecified".Translate(), 
			HistoryUploadPref.Always => "Always".Translate(), 
			HistoryUploadPref.Never => "Never".Translate(), 
			_ => "Error", 
		};
	}
}
