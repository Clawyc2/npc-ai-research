using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_RegionNoRoofRemove : Designator_RegionNoRoof
{
	public Designator_RegionNoRoofRemove()
		: base(DesignateMode.Remove)
	{
		defaultLabel = "DesignatorRegionNoRoofRemove".Translate();
		defaultDesc = "DesignatorRegionNoRoofRemoveDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/NoRoofRegionOff");
	}
}
