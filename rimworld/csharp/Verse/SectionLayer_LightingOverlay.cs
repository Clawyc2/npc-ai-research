using System.Text;
using UnityEngine;
using VerseBase;

namespace Verse;

public class SectionLayer_LightingOverlay : SectionLayer
{
	private const byte RoofedAreaMinSkyCover = 150;

	private static Color32[] glowGrid;

	private int firstCenterInd;

	private IntRect sectRect;

	private static readonly IntVec3[] CheckSquareOffsets = new IntVec3[4]
	{
		new IntVec3(0, 0, -1),
		new IntVec3(-1, 0, -1),
		new IntVec3(-1, 0, 0),
		new IntVec3(0, 0, 0)
	};

	public SectionLayer_LightingOverlay(Section section)
		: base(section)
	{
		relevantChangeTypes.Add(MapChangeType.GroundGlow);
	}

	public override void DrawLayer()
	{
		if (DebugDrawSettings.drawLightingOverlay)
		{
			base.DrawLayer();
		}
	}

	public string GlowReportAt(IntVec3 sq)
	{
		Color32[] colors = GetSubMesh(MatBases.LightOverlay).mesh.colors32;
		CalculateVertexIndices(sq.x, sq.z, out var botLeft, out var topLeft, out var topRight, out var botRight, out var center);
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BL=" + colors[botLeft]);
		stringBuilder.Append("\nTL=" + colors[topLeft]);
		stringBuilder.Append("\nTR=" + colors[topRight]);
		stringBuilder.Append("\nBR=" + colors[botRight]);
		stringBuilder.Append("\nCenter=" + colors[center]);
		return stringBuilder.ToString();
	}

	public override void Regenerate()
	{
		if (!DebugDrawSettings.drawLightingOverlay)
		{
			return;
		}
		LayerSubMesh subMesh = GetSubMesh(MatBases.LightOverlay);
		if (subMesh.verts.Count == 0)
		{
			MakeBaseGeometry(subMesh);
		}
		Color32[] array = new Color32[subMesh.verts.Count];
		int maxX = sectRect.maxX;
		int maxZ = sectRect.maxZ;
		bool[] array2 = new bool[4];
		Thing[] buildingGrid = Find.BuildingGrid.buildingGrid;
		RoofGrid roofGrid = Find.RoofGrid;
		for (int i = sectRect.minX; i <= maxX + 1; i++)
		{
			for (int j = sectRect.minZ; j <= maxZ + 1; j++)
			{
				CalculateVertexIndices(i, j, out var botLeft, out var _, out var _, out var _, out var _);
				IntVec3 intVec = new IntVec3(i, 0, j);
				bool flag = false;
				for (int k = 0; k < 4; k++)
				{
					IntVec3 intVec2 = intVec + CheckSquareOffsets[k];
					if (!intVec2.InBounds())
					{
						array2[k] = true;
						continue;
					}
					Thing thing = buildingGrid[CellIndices.CellToIndex(intVec2)];
					if (roofGrid.Roofed(intVec2.x, intVec2.z) && (thing == null || !thing.def.holdsRoof))
					{
						flag = true;
					}
					if (thing != null && thing.def.blockLight)
					{
						array2[k] = true;
					}
					else
					{
						array2[k] = false;
					}
				}
				ColorInt colorInt = new ColorInt(0, 0, 0, 0);
				int num = 0;
				if (!array2[0])
				{
					colorInt += glowGrid[CellIndices.CellToIndex(i, j - 1)].AsColorInt();
					num++;
				}
				if (!array2[1])
				{
					colorInt += glowGrid[CellIndices.CellToIndex(i - 1, j - 1)].AsColorInt();
					num++;
				}
				if (!array2[2])
				{
					colorInt += glowGrid[CellIndices.CellToIndex(i - 1, j)].AsColorInt();
					num++;
				}
				if (!array2[3])
				{
					colorInt += glowGrid[CellIndices.CellToIndex(i, j)].AsColorInt();
					num++;
				}
				if (num > 0)
				{
					colorInt /= (float)num;
					ref Color32 reference = ref array[botLeft];
					reference = colorInt.ToColor32;
				}
				else
				{
					ref Color32 reference2 = ref array[botLeft];
					reference2 = new Color32(0, 0, 0, 0);
				}
				if (flag && array[botLeft].a < 150)
				{
					array[botLeft].a = 150;
				}
			}
		}
		for (int l = sectRect.minX; l <= maxX; l++)
		{
			for (int m = sectRect.minZ; m <= maxZ; m++)
			{
				CalculateVertexIndices(l, m, out var botLeft2, out var topLeft2, out var topRight2, out var botRight2, out var center2);
				ColorInt colorInt2 = default(ColorInt);
				colorInt2 += array[botLeft2];
				colorInt2 += array[topLeft2];
				colorInt2 += array[topRight2];
				colorInt2 += array[botRight2];
				ref Color32 reference3 = ref array[center2];
				reference3 = (colorInt2 / 4f).ToColor32;
				Thing thing = buildingGrid[CellIndices.CellToIndex(l, m)];
				if (roofGrid.Roofed(l, m) && (thing == null || !thing.def.holdsRoof) && array[center2].a < 150)
				{
					array[center2].a = 150;
				}
			}
		}
		subMesh.mesh.colors32 = array;
	}

	private void MakeBaseGeometry(LayerSubMesh sm)
	{
		glowGrid = Find.GlowGrid.glowGrid;
		sectRect = new IntRect(section.botLeft.x, section.botLeft.z, 17, 17);
		sectRect.ClipInsideMap();
		int capacity = (sectRect.Width + 1) * (sectRect.Height + 1) + sectRect.Area;
		float y = Altitudes.AltitudeFor(AltitudeLayer.LightingOverlay);
		sm.verts.Capacity = capacity;
		for (int i = sectRect.minZ; i <= sectRect.maxZ + 1; i++)
		{
			for (int j = sectRect.minX; j <= sectRect.maxX + 1; j++)
			{
				sm.verts.Add(new Vector3(j, y, i));
			}
		}
		firstCenterInd = sm.verts.Count;
		for (int k = sectRect.minZ; k <= sectRect.maxZ; k++)
		{
			for (int l = sectRect.minX; l <= sectRect.maxX; l++)
			{
				sm.verts.Add(new Vector3((float)l + 0.5f, y, (float)k + 0.5f));
			}
		}
		sm.tris.Capacity = sectRect.Area * 4 * 3;
		for (int m = sectRect.minZ; m <= sectRect.maxZ; m++)
		{
			for (int n = sectRect.minX; n <= sectRect.maxX; n++)
			{
				CalculateVertexIndices(n, m, out var botLeft, out var topLeft, out var topRight, out var botRight, out var center);
				sm.tris.Add(botLeft);
				sm.tris.Add(center);
				sm.tris.Add(botRight);
				sm.tris.Add(botLeft);
				sm.tris.Add(topLeft);
				sm.tris.Add(center);
				sm.tris.Add(topLeft);
				sm.tris.Add(topRight);
				sm.tris.Add(center);
				sm.tris.Add(topRight);
				sm.tris.Add(botRight);
				sm.tris.Add(center);
			}
		}
		sm.Cook(MeshParts.Verts | MeshParts.Tris);
	}

	private void CalculateVertexIndices(int worldX, int worldZ, out int botLeft, out int topLeft, out int topRight, out int botRight, out int center)
	{
		int num = worldX - sectRect.minX;
		int num2 = worldZ - sectRect.minZ;
		botLeft = num2 * (sectRect.Width + 1) + num;
		topLeft = (num2 + 1) * (sectRect.Width + 1) + num;
		topRight = (num2 + 1) * (sectRect.Width + 1) + (num + 1);
		botRight = num2 * (sectRect.Width + 1) + (num + 1);
		center = firstCenterInd + (num2 * sectRect.Width + num);
	}
}
