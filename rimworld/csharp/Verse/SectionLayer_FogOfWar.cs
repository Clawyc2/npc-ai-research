using System.Collections.Generic;
using UnityEngine;
using VerseBase;

namespace Verse;

public class SectionLayer_FogOfWar : SectionLayer
{
	private const byte FogBrightness = 35;

	private bool[] fogGrid;

	public SectionLayer_FogOfWar(Section section)
		: base(section)
	{
		relevantChangeTypes.Add(MapChangeType.FogOfWar);
	}

	public override void DrawLayer()
	{
		if (DebugDrawSettings.drawFog)
		{
			base.DrawLayer();
		}
	}

	public override void Regenerate()
	{
		if (!DebugDrawSettings.drawFog)
		{
			return;
		}
		LayerSubMesh subMesh = GetSubMesh(MatBases.FogOfWar);
		if (subMesh.mesh.vertexCount == 0)
		{
			MakeBaseGeometry(subMesh);
		}
		IntRect mapRect = section.MapRect;
		int num = Find.Map.Size.z - 1;
		int num2 = Find.Map.Size.x - 1;
		bool[] array = new bool[9];
		subMesh.colors = new List<Color32>(subMesh.mesh.vertexCount);
		int num3 = 0;
		bool flag = false;
		for (int i = mapRect.minX; i <= mapRect.maxX; i++)
		{
			for (int j = mapRect.minZ; j <= mapRect.maxZ; j++)
			{
				if (fogGrid[CellIndices.CellToIndex(i, j)])
				{
					for (int k = 0; k < 9; k++)
					{
						array[k] = true;
					}
				}
				else
				{
					for (int l = 0; l < 9; l++)
					{
						array[l] = false;
					}
					if (j < num && fogGrid[CellIndices.CellToIndex(i, j + 1)])
					{
						array[2] = true;
						array[3] = true;
						array[4] = true;
					}
					if (j > 0 && fogGrid[CellIndices.CellToIndex(i, j - 1)])
					{
						array[6] = true;
						array[7] = true;
						array[0] = true;
					}
					if (i < num2 && fogGrid[CellIndices.CellToIndex(i + 1, j)])
					{
						array[4] = true;
						array[5] = true;
						array[6] = true;
					}
					if (i > 0 && fogGrid[CellIndices.CellToIndex(i - 1, j)])
					{
						array[0] = true;
						array[1] = true;
						array[2] = true;
					}
					if (j > 0 && i > 0 && fogGrid[CellIndices.CellToIndex(i - 1, j - 1)])
					{
						array[0] = true;
					}
					if (j < num && i > 0 && fogGrid[CellIndices.CellToIndex(i - 1, j + 1)])
					{
						array[2] = true;
					}
					if (j < num && i < num2 && fogGrid[CellIndices.CellToIndex(i + 1, j + 1)])
					{
						array[4] = true;
					}
					if (j > 0 && i < num2 && fogGrid[CellIndices.CellToIndex(i + 1, j - 1)])
					{
						array[6] = true;
					}
				}
				for (int m = 0; m < 9; m++)
				{
					byte a;
					if (array[m])
					{
						a = byte.MaxValue;
						flag = true;
					}
					else
					{
						a = 0;
					}
					subMesh.colors.Add(new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, a));
				}
				num3 += 9;
			}
		}
		if (flag)
		{
			subMesh.Cook(MeshParts.Colors);
		}
		else
		{
			subMesh.disabled = true;
		}
	}

	private void MakeBaseGeometry(LayerSubMesh sm)
	{
		fogGrid = Find.FogGrid.fogGrid;
		IntRect intRect = new IntRect(section.botLeft.x, section.botLeft.z, 17, 17);
		intRect.ClipInsideMap();
		float y = Altitudes.AltitudeFor(AltitudeLayer.FogOfWar);
		sm.verts.Capacity = intRect.Area * 9;
		for (int i = intRect.minX; i <= intRect.maxX; i++)
		{
			for (int j = intRect.minZ; j <= intRect.maxZ; j++)
			{
				sm.verts.Add(new Vector3(i, y, j));
				sm.verts.Add(new Vector3(i, y, (float)j + 0.5f));
				sm.verts.Add(new Vector3(i, y, j + 1));
				sm.verts.Add(new Vector3((float)i + 0.5f, y, j + 1));
				sm.verts.Add(new Vector3(i + 1, y, j + 1));
				sm.verts.Add(new Vector3(i + 1, y, (float)j + 0.5f));
				sm.verts.Add(new Vector3(i + 1, y, j));
				sm.verts.Add(new Vector3((float)i + 0.5f, y, j));
				sm.verts.Add(new Vector3((float)i + 0.5f, y, (float)j + 0.5f));
			}
		}
		int num = intRect.Area * 8 * 3;
		sm.tris.Capacity = num;
		int num2 = 0;
		while (sm.tris.Count < num)
		{
			sm.tris.Add(num2 + 7);
			sm.tris.Add(num2);
			sm.tris.Add(num2 + 1);
			sm.tris.Add(num2 + 1);
			sm.tris.Add(num2 + 2);
			sm.tris.Add(num2 + 3);
			sm.tris.Add(num2 + 3);
			sm.tris.Add(num2 + 4);
			sm.tris.Add(num2 + 5);
			sm.tris.Add(num2 + 5);
			sm.tris.Add(num2 + 6);
			sm.tris.Add(num2 + 7);
			sm.tris.Add(num2 + 7);
			sm.tris.Add(num2 + 1);
			sm.tris.Add(num2 + 8);
			sm.tris.Add(num2 + 1);
			sm.tris.Add(num2 + 3);
			sm.tris.Add(num2 + 8);
			sm.tris.Add(num2 + 3);
			sm.tris.Add(num2 + 5);
			sm.tris.Add(num2 + 8);
			sm.tris.Add(num2 + 5);
			sm.tris.Add(num2 + 7);
			sm.tris.Add(num2 + 8);
			num2 += 9;
		}
		sm.Cook(MeshParts.Verts | MeshParts.Tris);
	}
}
