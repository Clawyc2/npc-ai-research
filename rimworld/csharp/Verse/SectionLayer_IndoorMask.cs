using UnityEngine;
using VerseBase;

namespace Verse;

internal class SectionLayer_IndoorMask : SectionLayer
{
	public SectionLayer_IndoorMask(Section section)
		: base(section)
	{
		relevantChangeTypes.Add(MapChangeType.Roofs);
		relevantChangeTypes.Add(MapChangeType.FogOfWar);
	}

	public override void DrawLayer()
	{
		if (DebugDrawSettings.drawShadows)
		{
			base.DrawLayer();
		}
	}

	public override void Regenerate()
	{
		if (!DebugDrawSettings.drawShadows || !MatBases.SunShadow.shader.isSupported)
		{
			return;
		}
		LayerSubMesh subMesh = GetSubMesh(MatBases.IndoorMask);
		subMesh.Clear(MeshParts.All);
		RoofGrid roofGrid = Find.RoofGrid;
		Building[] buildingGrid = Find.BuildingGrid.buildingGrid;
		IntRect intRect = new IntRect(section.botLeft.x, section.botLeft.z, 17, 17);
		intRect.ClipInsideMap();
		subMesh.verts.Capacity = intRect.Area * 2;
		subMesh.tris.Capacity = intRect.Area * 4;
		float y = Altitudes.AltitudeFor(AltitudeLayer.MetaOverlays);
		for (int i = intRect.minX; i <= intRect.maxX; i++)
		{
			for (int j = intRect.minZ; j <= intRect.maxZ; j++)
			{
				if (roofGrid.Roofed(i, j) && !Find.FogGrid.IsFogged(new IntVec3(i, 0, j)))
				{
					Thing thing = buildingGrid[CellIndices.CellToIndex(i, j)];
					float num = ((thing == null || (thing.def.passability != Traversability.Impassable && thing.def.eType != EntityType.Door)) ? 0.16f : 0f);
					subMesh.verts.Add(new Vector3((float)i - num, y, (float)j - num));
					subMesh.verts.Add(new Vector3((float)i - num, y, (float)(j + 1) + num));
					subMesh.verts.Add(new Vector3((float)(i + 1) + num, y, (float)(j + 1) + num));
					subMesh.verts.Add(new Vector3((float)(i + 1) + num, y, (float)j - num));
					int count = subMesh.verts.Count;
					subMesh.tris.Add(count - 4);
					subMesh.tris.Add(count - 3);
					subMesh.tris.Add(count - 2);
					subMesh.tris.Add(count - 4);
					subMesh.tris.Add(count - 2);
					subMesh.tris.Add(count - 1);
				}
			}
		}
		if (subMesh.verts.Count > 0)
		{
			subMesh.Cook(MeshParts.Verts | MeshParts.Tris);
		}
	}
}
