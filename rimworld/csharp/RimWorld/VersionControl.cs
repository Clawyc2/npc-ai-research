using System;
using System.Reflection;
using UnityEngine;
using Verse;

namespace RimWorld;

public static class VersionControl
{
	public static Version version;

	public static string versionStringFull;

	public static string versionStringShort;

	public static DateTime buildDate;

	public static int Build => version.Build;

	static VersionControl()
	{
		Version version = Assembly.GetExecutingAssembly().GetName().Version;
		buildDate = new DateTime(2000, 1, 1).AddDays(version.Build);
		int build = version.Build - 4805;
		VersionControl.version = new Version(version.Major, version.Minor, build, version.Revision);
		versionStringFull = VersionControl.version.Major + "." + VersionControl.version.Minor + "." + VersionControl.version.Build + " rev" + VersionControl.version.Revision;
		versionStringShort = VersionControl.version.Major + "." + VersionControl.version.Minor + "." + VersionControl.version.Build;
	}

	public static void DrawVersionInCorner()
	{
		Text.Font = GameFont.Small;
		GUI.color = new Color(1f, 1f, 1f, 0.5f);
		string text = "VersionIndicator".Translate(versionStringShort);
		if (Debug.isDebugBuild)
		{
			text = text + " (" + "DevelopmentBuildLower".Translate() + ")";
		}
		text = text + "\n" + "CompiledOn".Translate(buildDate.ToString("MMM d yyyy"));
		Widgets.Label(new Rect(10f, 10f, 330f, 999f), text);
		GUI.color = Color.white;
		LatestVersionGetter component = Find.RootRoot.gameObject.GetComponent<LatestVersionGetter>();
		Rect rect = new Rect(10f, 45f, 330f, 999f);
		component.DrawAt(rect);
	}

	public static void LogVersionNumber()
	{
		Log.Message("RimWorld " + versionStringFull);
	}

	public static int BuildFromVersionString(string str)
	{
		str = str.Split(' ')[0];
		int result = 0;
		if (!int.TryParse(str.Split('.')[2], out result))
		{
			Log.Warning("Could not get build from version string " + str);
		}
		return result;
	}
}
