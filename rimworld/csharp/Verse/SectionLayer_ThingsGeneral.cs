namespace Verse;

public class SectionLayer_ThingsGeneral : SectionLayer_Things
{
	public SectionLayer_ThingsGeneral(Section section)
		: base(section)
	{
		relevantChangeTypes.Add(MapChangeType.Things);
		requireAddToMapMesh = true;
	}

	protected override void TakePrintFrom(Thing t)
	{
		t.PrintOnto(this);
	}
}
