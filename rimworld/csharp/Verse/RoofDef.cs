namespace Verse;

public class RoofDef : EntityDef
{
	public bool isThickRoof;

	public ThingDef collapseLeavingThingDef;

	public RoofDef()
	{
		category = EntityCategory.Roof;
	}
}
