using System;
using UnityEngine;
using VerseBase;

namespace Verse;

internal class SectionLayer_EdgeShadows : SectionLayer
{
	private const float InDist = 0.45f;

	private const byte ShadowBrightness = 195;

	private static Building[] buildingGrid;

	private static readonly Color32 Shadowed = new Color32(195, 195, 195, byte.MaxValue);

	private static readonly Color32 Lit = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	public SectionLayer_EdgeShadows(Section section)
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
		if (!DebugDrawSettings.drawShadows)
		{
			return;
		}
		buildingGrid = Find.BuildingGrid.buildingGrid;
		float y = Altitudes.AltitudeFor(AltitudeLayer.Shadows);
		IntRect intRect = new IntRect(section.botLeft.x, section.botLeft.z, 17, 17);
		intRect.ClipInsideMap();
		LayerSubMesh sm = GetSubMesh(MatBases.EdgeShadow);
		sm.Clear(MeshParts.All);
		sm.verts.Capacity = intRect.Area * 4;
		sm.colors.Capacity = intRect.Area * 4;
		sm.tris.Capacity = intRect.Area * 8;
		bool[] array = new bool[4];
		bool[] array2 = new bool[4];
		bool[] array3 = new bool[4];
		float num = 0f;
		float num2 = 0f;
		for (int i = intRect.minX; i <= intRect.maxX; i++)
		{
			for (int j = intRect.minZ; j <= intRect.maxZ; j++)
			{
				Thing thing = buildingGrid[CellIndices.CellToIndex(i, j)];
				if (thing != null && thing.def.castEdgeShadows)
				{
					sm.verts.Add(new Vector3(i, y, j));
					sm.verts.Add(new Vector3(i, y, j + 1));
					sm.verts.Add(new Vector3(i + 1, y, j + 1));
					sm.verts.Add(new Vector3(i + 1, y, j));
					sm.colors.Add(Shadowed);
					sm.colors.Add(Shadowed);
					sm.colors.Add(Shadowed);
					sm.colors.Add(Shadowed);
					int count = sm.verts.Count;
					sm.tris.Add(count - 4);
					sm.tris.Add(count - 3);
					sm.tris.Add(count - 2);
					sm.tris.Add(count - 4);
					sm.tris.Add(count - 2);
					sm.tris.Add(count - 1);
					continue;
				}
				array[0] = false;
				array[1] = false;
				array[2] = false;
				array[3] = false;
				array2[0] = false;
				array2[1] = false;
				array2[2] = false;
				array2[3] = false;
				array3[0] = false;
				array3[1] = false;
				array3[2] = false;
				array3[3] = false;
				IntVec3 intVec = new IntVec3(i, 0, j);
				IntVec3[] cardinalDirectionsAround = GenAdj.CardinalDirectionsAround;
				for (int k = 0; k < 4; k++)
				{
					IntVec3 intVec2 = intVec + cardinalDirectionsAround[k];
					if (intVec2.InBounds())
					{
						thing = buildingGrid[CellIndices.CellToIndex(intVec2)];
						if (thing != null && thing.def.castEdgeShadows)
						{
							array2[k] = true;
							array[(k + 3) % 4] = true;
							array[k] = true;
						}
					}
				}
				IntVec3[] cornerDirectionsAround = GenAdj.CornerDirectionsAround;
				for (int l = 0; l < 4; l++)
				{
					if (array[l])
					{
						continue;
					}
					IntVec3 intVec2 = intVec + cornerDirectionsAround[l];
					if (intVec2.InBounds())
					{
						thing = buildingGrid[CellIndices.CellToIndex(intVec2)];
						if (thing != null && thing.def.castEdgeShadows)
						{
							array[l] = true;
							array3[l] = true;
						}
					}
				}
				Action<int> action = delegate(int idx)
				{
					sm.tris.Add(sm.verts.Count - 2);
					sm.tris.Add(idx);
					sm.tris.Add(sm.verts.Count - 1);
					sm.tris.Add(sm.verts.Count - 1);
					sm.tris.Add(idx);
					sm.tris.Add(idx + 1);
				};
				Action action2 = delegate
				{
					sm.colors.Add(Shadowed);
					sm.colors.Add(Lit);
					sm.colors.Add(Lit);
					sm.tris.Add(sm.verts.Count - 3);
					sm.tris.Add(sm.verts.Count - 2);
					sm.tris.Add(sm.verts.Count - 1);
				};
				int count2 = sm.verts.Count;
				if (array[0])
				{
					if (array2[0] || array2[1])
					{
						num = (num2 = 0f);
						if (array2[0])
						{
							num2 = 0.45f;
						}
						if (array2[1])
						{
							num = 0.45f;
						}
						sm.verts.Add(new Vector3(i, y, j));
						sm.colors.Add(Shadowed);
						sm.verts.Add(new Vector3((float)i + num, y, (float)j + num2));
						sm.colors.Add(Lit);
						if (array[1] && !array3[1])
						{
							action(sm.verts.Count);
						}
					}
					else
					{
						sm.verts.Add(new Vector3(i, y, j));
						sm.verts.Add(new Vector3(i, y, (float)j + 0.45f));
						sm.verts.Add(new Vector3((float)i + 0.45f, y, j));
						action2();
					}
				}
				if (array[1])
				{
					if (array2[1] || array2[2])
					{
						num = (num2 = 0f);
						if (array2[1])
						{
							num = 0.45f;
						}
						if (array2[2])
						{
							num2 = -0.45f;
						}
						sm.verts.Add(new Vector3(i, y, j + 1));
						sm.colors.Add(Shadowed);
						sm.verts.Add(new Vector3((float)i + num, y, (float)(j + 1) + num2));
						sm.colors.Add(Lit);
						if (array[2] && !array3[2])
						{
							action(sm.verts.Count);
						}
					}
					else
					{
						sm.verts.Add(new Vector3(i, y, j + 1));
						sm.verts.Add(new Vector3((float)i + 0.45f, y, j + 1));
						sm.verts.Add(new Vector3(i, y, (float)(j + 1) - 0.45f));
						action2();
					}
				}
				if (array[2])
				{
					if (array2[2] || array2[3])
					{
						num = (num2 = 0f);
						if (array2[2])
						{
							num2 = -0.45f;
						}
						if (array2[3])
						{
							num = -0.45f;
						}
						sm.verts.Add(new Vector3(i + 1, y, j + 1));
						sm.colors.Add(Shadowed);
						sm.verts.Add(new Vector3((float)(i + 1) + num, y, (float)(j + 1) + num2));
						sm.colors.Add(Lit);
						if (array[3] && !array3[3])
						{
							action(sm.verts.Count);
						}
					}
					else
					{
						sm.verts.Add(new Vector3(i + 1, y, j + 1));
						sm.verts.Add(new Vector3(i + 1, y, (float)(j + 1) - 0.45f));
						sm.verts.Add(new Vector3((float)(i + 1) - 0.45f, y, j + 1));
						action2();
					}
				}
				if (!array[3])
				{
					continue;
				}
				if (array2[3] || array2[0])
				{
					num = (num2 = 0f);
					if (array2[3])
					{
						num = -0.45f;
					}
					if (array2[0])
					{
						num2 = 0.45f;
					}
					sm.verts.Add(new Vector3(i + 1, y, j));
					sm.colors.Add(Shadowed);
					sm.verts.Add(new Vector3((float)(i + 1) + num, y, (float)j + num2));
					sm.colors.Add(Lit);
					if (array[0] && !array3[0])
					{
						action(count2);
					}
				}
				else
				{
					sm.verts.Add(new Vector3(i + 1, y, j));
					sm.verts.Add(new Vector3((float)(i + 1) - 0.45f, y, j));
					sm.verts.Add(new Vector3(i + 1, y, (float)j + 0.45f));
					action2();
				}
			}
		}
		if (sm.verts.Count > 0)
		{
			sm.Cook(MeshParts.Verts | MeshParts.Tris | MeshParts.Colors);
		}
	}
}
