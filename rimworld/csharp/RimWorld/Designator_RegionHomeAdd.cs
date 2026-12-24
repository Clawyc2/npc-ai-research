using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_RegionHomeAdd : Designator_RegionHome
{
	public Designator_RegionHomeAdd()
		: base(DesignateMode.Add)
	{
		defaultLabel = "DesignatorHomeRegionAdd".Translate();
		defaultDesc = "DesignatorHomeRegionAddDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/HomeRegionOn");
	}
}
