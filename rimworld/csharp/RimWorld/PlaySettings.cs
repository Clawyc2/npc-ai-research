using UnityEngine;
using Verse;

namespace RimWorld;

public class PlaySettings : Saveable
{
	public bool useWorkPriorities;

	public bool showZones = true;

	public bool autoHomeRegion = true;

	private static readonly Texture2D TexZonesOn = ContentFinder<Texture2D>.Get("UI/Buttons/ToggleShowZones");

	private static readonly Texture2D TexAutoHomeRegion = ContentFinder<Texture2D>.Get("UI/Buttons/ToggleAutoHomeRegion");

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref useWorkPriorities, "useWorkPriorities", defaultValue: false);
		Scribe_Values.LookValue(ref showZones, "showZones", defaultValue: false);
		Scribe_Values.LookValue(ref autoHomeRegion, "autoHomeRegion", defaultValue: false);
	}

	public void DoVisibilityControls(WidgetRow row)
	{
		row.DoIconToggle(ref showZones, TexZonesOn, "ZoneVisibilityToggleButton".Translate());
		row.DoIconToggle(ref autoHomeRegion, TexAutoHomeRegion, "AutoHomeRegionToggleButton".Translate());
	}
}
