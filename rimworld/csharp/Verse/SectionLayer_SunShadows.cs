using UnityEngine;
using VerseBase;

namespace Verse;

internal class SectionLayer_SunShadows : SectionLayer
{
	private static Building[] buildingGrid;

	private static readonly Color32 LowVertexColor = new Color32(0, 0, 0, 0);

	public SectionLayer_SunShadows(Section section)
		: base(section)
	{
		relevantChangeTypes.Add(MapChangeType.Buildings);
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
		buildingGrid = Find.BuildingGrid.buildingGrid;
		float y = Altitudes.AltitudeFor(AltitudeLayer.Shadows);
		IntRect intRect = new IntRect(section.botLeft.x, section.botLeft.z, 17, 17);
		intRect.ClipInsideMap();
		LayerSubMesh subMesh = GetSubMesh(MatBases.SunShadow);
		subMesh.Clear(MeshParts.All);
		subMesh.verts.Capacity = intRect.Area * 2;
		subMesh.tris.Capacity = intRect.Area * 4;
		subMesh.colors.Capacity = intRect.Area * 2;
		for (int i = intRect.minX; i <= intRect.maxX; i++)
		{
			for (int j = intRect.minZ; j <= intRect.maxZ; j++)
			{
				Thing thing = buildingGrid[CellIndices.CellToIndex(i, j)];
				if (thing == null || !(thing.def.staticSunShadowHeight > 0f))
				{
					continue;
				}
				float staticSunShadowHeight = thing.def.staticSunShadowHeight;
				Color32 item = new Color32(0, 0, 0, (byte)(255f * staticSunShadowHeight));
				int count = subMesh.verts.Count;
				subMesh.verts.Add(new Vector3(i, y, j));
				subMesh.verts.Add(new Vector3(i, y, j + 1));
				subMesh.verts.Add(new Vector3(i + 1, y, j + 1));
				subMesh.verts.Add(new Vector3(i + 1, y, j));
				subMesh.colors.Add(LowVertexColor);
				subMesh.colors.Add(LowVertexColor);
				subMesh.colors.Add(LowVertexColor);
				subMesh.colors.Add(LowVertexColor);
				int count2 = subMesh.verts.Count;
				subMesh.tris.Add(count2 - 4);
				subMesh.tris.Add(count2 - 3);
				subMesh.tris.Add(count2 - 2);
				subMesh.tris.Add(count2 - 4);
				subMesh.tris.Add(count2 - 2);
				subMesh.tris.Add(count2 - 1);
				if (i > 0)
				{
					thing = buildingGrid[CellIndices.CellToIndex(i - 1, j)];
					if (thing == null || thing.def.staticSunShadowHeight < staticSunShadowHeight)
					{
						int count3 = subMesh.verts.Count;
						subMesh.verts.Add(new Vector3(i, y, j));
						subMesh.verts.Add(new Vector3(i, y, j + 1));
						subMesh.colors.Add(item);
						subMesh.colors.Add(item);
						subMesh.tris.Add(count + 1);
						subMesh.tris.Add(count);
						subMesh.tris.Add(count3);
						subMesh.tris.Add(count3);
						subMesh.tris.Add(count3 + 1);
						subMesh.tris.Add(count + 1);
					}
				}
				if (i < Find.Map.Size.x - 1)
				{
					thing = buildingGrid[CellIndices.CellToIndex(i + 1, j)];
					if (thing == null || thing.def.staticSunShadowHeight < staticSunShadowHeight)
					{
						int count4 = subMesh.verts.Count;
						subMesh.verts.Add(new Vector3(i + 1, y, j + 1));
						subMesh.verts.Add(new Vector3(i + 1, y, j));
						subMesh.colors.Add(item);
						subMesh.colors.Add(item);
						subMesh.tris.Add(count + 2);
						subMesh.tris.Add(count4);
						subMesh.tris.Add(count4 + 1);
						subMesh.tris.Add(count4 + 1);
						subMesh.tris.Add(count + 3);
						subMesh.tris.Add(count + 2);
					}
				}
				if (j > 0)
				{
					thing = buildingGrid[CellIndices.CellToIndex(i, j - 1)];
					if (thing == null || thing.def.staticSunShadowHeight < staticSunShadowHeight)
					{
						int count5 = subMesh.verts.Count;
						subMesh.verts.Add(new Vector3(i, y, j));
						subMesh.verts.Add(new Vector3(i + 1, y, j));
						subMesh.colors.Add(item);
						subMesh.colors.Add(item);
						subMesh.tris.Add(count);
						subMesh.tris.Add(count + 3);
						subMesh.tris.Add(count5);
						subMesh.tris.Add(count + 3);
						subMesh.tris.Add(count5 + 1);
						subMesh.tris.Add(count5);
					}
				}
			}
		}
		if (subMesh.verts.Count > 0)
		{
			subMesh.Cook(MeshParts.Verts | MeshParts.Tris | MeshParts.Colors);
		}
	}
}
