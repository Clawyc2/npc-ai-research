using UnityEngine;
using Verse;

namespace RimWorld;

public class LinkDrawer_TransmitterOverlay : LinkDrawer
{
	protected override Material AtlasMat(Thing parent)
	{
		return PowerOverlayMats.MatTransmitterAtlas;
	}

	public override bool ShouldLinkWith(IntVec3 sq, Thing parent)
	{
		if (!sq.InBounds())
		{
			return false;
		}
		if (PowerNetGrid.TransmittedPowerNetAt(sq) != null)
		{
			return true;
		}
		return false;
	}

	public virtual void PrintOnto(SectionLayer layer, Thing parent, IntVec3 sq)
	{
		Vector3 center = sq.ToVector3ShiftedWithAltitude(AltitudeLayer.WorldDataOverlay);
		Printer_Plane.PrintPlane(layer, center, new Vector2(1f, 1f), LinkedDrawMatFrom(parent, sq), 0f);
	}
}
