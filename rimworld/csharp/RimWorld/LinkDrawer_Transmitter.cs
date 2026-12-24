using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld;

public class LinkDrawer_Transmitter : LinkDrawer
{
	public override bool ShouldLinkWith(IntVec3 sq, Thing parent)
	{
		if (!sq.InBounds())
		{
			return false;
		}
		if (base.ShouldLinkWith(sq, parent) || PowerNetGrid.TransmittedPowerNetAt(sq) != null)
		{
			return true;
		}
		return false;
	}

	public override void PrintOnto(SectionLayer layer, Thing parent)
	{
		base.PrintOnto(layer, parent);
		int num = 0;
		foreach (IntVec3 item in parent.Position.AdjacentSquaresCardinalInBounds())
		{
			Building building = item.GetBuilding();
			if (building != null && building.TransmitsPower && building.def.linkDrawer == null)
			{
				LinkDirections linkSet = ((num != 0 && num != 2) ? (LinkDirections.Right | LinkDirections.Left) : (LinkDirections.Up | LinkDirections.Down));
				Material mat = MaterialAtlasPool.SubMaterialFromAtlas(parent.def.drawMat, linkSet);
				Printer_Plane.PrintPlane(layer, item.ToVector3ShiftedWithAltitude(parent.def.altitude), Vector2.one, mat, 0f);
			}
			num++;
		}
	}
}
