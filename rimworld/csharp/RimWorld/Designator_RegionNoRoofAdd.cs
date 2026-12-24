using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_RegionNoRoofAdd : Designator_RegionNoRoof
{
	public Designator_RegionNoRoofAdd()
		: base(DesignateMode.Add)
	{
		defaultLabel = "DesignatorRegionNoRoofAdd".Translate();
		defaultDesc = "DesignatorRegionNoRoofAddDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/NoRoofRegionOn");
	}
}
