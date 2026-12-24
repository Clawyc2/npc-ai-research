using UnityEngine;

namespace Verse;

public class LinkDrawer_CornerFiller : LinkDrawer
{
	private const float ShiftUp = 0.07f;

	private const float CoverSize = 0.45f;

	private static Vector2[] workingUvs = new Vector2[4]
	{
		new Vector2(0.5f, 0.6f),
		new Vector2(0.5f, 0.6f),
		new Vector2(0.5f, 0.6f),
		new Vector2(0.5f, 0.6f)
	};

	private static readonly float CoverSizeCornerCorner = new Vector2(0.45f, 0.45f).magnitude;

	private static readonly float DistCenterCorner = new Vector2(0.5f, 0.5f).magnitude;

	private static readonly float CoverOffsetDist = DistCenterCorner - CoverSizeCornerCorner * 0.5f;

	public override void PrintOnto(SectionLayer layer, Thing parent)
	{
		base.PrintOnto(layer, parent);
		IntVec3 position = parent.Position;
		for (int i = 0; i < 4; i++)
		{
			IntVec3 sq = parent.Position + GenAdj.CornerDirectionsAround[i];
			if (ShouldLinkWith(sq, parent) && (i != 0 || (ShouldLinkWith(position + IntVec3.west, parent) && ShouldLinkWith(position + IntVec3.south, parent))) && (i != 1 || (ShouldLinkWith(position + IntVec3.west, parent) && ShouldLinkWith(position + IntVec3.north, parent))) && (i != 2 || (ShouldLinkWith(position + IntVec3.east, parent) && ShouldLinkWith(position + IntVec3.north, parent))) && (i != 3 || (ShouldLinkWith(position + IntVec3.east, parent) && ShouldLinkWith(position + IntVec3.south, parent))))
			{
				Vector3 center = parent.DrawPos + GenAdj.CornerDirectionsAround[i].ToVector3().normalized * CoverOffsetDist + Altitudes.AltIncVect + new Vector3(0f, 0f, 0.07f);
				Vector2[] uvs = workingUvs;
				Printer_Plane.PrintPlane(layer, center, new Vector2(0.45f, 0.45f), LinkedDrawMatFrom(parent, parent.Position), 0f, flipUv: false, uvs);
			}
		}
	}
}
