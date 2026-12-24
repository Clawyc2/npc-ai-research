using RimWorld;
using UnityEngine;

namespace Verse;

internal class SectionLayer_Zones : SectionLayer
{
	public SectionLayer_Zones(Section section)
		: base(section)
	{
		relevantChangeTypes.Add(MapChangeType.Zone);
	}

	public override void DrawLayer()
	{
		if (OverlayDrawHandler.ShouldDrawZones)
		{
			base.DrawLayer();
		}
	}

	public override void Regenerate()
	{
		if (!DebugDrawSettings.drawWorldOverlays)
		{
			return;
		}
		float y = Altitudes.AltitudeFor(AltitudeLayer.Zone);
		ZoneManager zoneManager = Find.ZoneManager;
		IntRect intRect = new IntRect(section.botLeft.x, section.botLeft.z, 17, 17);
		intRect.ClipInsideMap();
		ClearSubMeshes(MeshParts.All);
		for (int i = intRect.minX; i <= intRect.maxX; i++)
		{
			for (int j = intRect.minZ; j <= intRect.maxZ; j++)
			{
				Zone zone = zoneManager.ZoneAt(new IntVec3(i, 0, j));
				if (zone != null && !zone.hidden)
				{
					LayerSubMesh subMesh = GetSubMesh(zone.ZoneMaterial);
					int count = subMesh.verts.Count;
					subMesh.verts.Add(new Vector3(i, y, j));
					subMesh.verts.Add(new Vector3(i, y, j + 1));
					subMesh.verts.Add(new Vector3(i + 1, y, j + 1));
					subMesh.verts.Add(new Vector3(i + 1, y, j));
					subMesh.tris.Add(count);
					subMesh.tris.Add(count + 1);
					subMesh.tris.Add(count + 2);
					subMesh.tris.Add(count);
					subMesh.tris.Add(count + 2);
					subMesh.tris.Add(count + 3);
				}
			}
		}
		CookAllNonEmpty(MeshParts.Verts | MeshParts.Tris);
	}
}
