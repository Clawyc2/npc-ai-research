using System.Collections.Generic;
using Verse;

namespace RimWorld;

public abstract class Designator_ZoneCreateStorage : Designator_ZoneCreate
{
	protected StorageSettingsPreset preset;

	protected override string NewZoneLabel => preset.PresetName();

	public Designator_ZoneCreateStorage()
	{
		zoneTypeToPlace = typeof(Zone_Stockpile);
	}

	protected override Zone MakeNewZone()
	{
		return new Zone_Stockpile(preset);
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 c)
	{
		AcceptanceReport result = base.CanDesignateAt(c);
		if (!result.accepted)
		{
			return result;
		}
		List<Thing> list = Find.ThingGrid.ThingsListAt(c);
		for (int i = 0; i < list.Count; i++)
		{
			if (!list[i].def.CanOverlapZones)
			{
				return false;
			}
		}
		return true;
	}
}
