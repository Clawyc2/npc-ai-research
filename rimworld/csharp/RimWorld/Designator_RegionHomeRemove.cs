using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_RegionHomeRemove : Designator_RegionHome
{
	public Designator_RegionHomeRemove()
		: base(DesignateMode.Remove)
	{
		defaultLabel = "DesignatorHomeRegionRemove".Translate();
		defaultDesc = "DesignatorHomeRegionRemoveDesc".Translate();
		icon = ContentFinder<Texture2D>.Get("UI/Designators/HomeRegionOff");
	}
}
