using UnityEngine;

namespace Verse;

public abstract class SectionLayer_BoolGrid : SectionLayer
{
	protected Material material;

	protected abstract bool ShouldRender { get; }

	protected abstract bool[] Grid { get; }

	public SectionLayer_BoolGrid(Section section)
		: base(section)
	{
	}

	public override void DrawLayer()
	{
		if (ShouldRender)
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
		bool[] grid = Grid;
		IntRect intRect = new IntRect(section.botLeft.x, section.botLeft.z, 17, 17);
		intRect.ClipInsideMap();
		LayerSubMesh subMesh = GetSubMesh(material);
		subMesh.Clear(MeshParts.All);
		subMesh.verts.Capacity = intRect.Area * 2;
		subMesh.tris.Capacity = intRect.Area * 4;
		float y = Altitudes.AltitudeFor(AltitudeLayer.WorldDataOverlay);
		for (int i = intRect.minX; i <= intRect.maxX; i++)
		{
			for (int j = intRect.minZ; j <= intRect.maxZ; j++)
			{
				if (grid[CellIndices.CellToIndex(i, j)])
				{
					subMesh.verts.Add(new Vector3(i, y, j));
					subMesh.verts.Add(new Vector3(i, y, j + 1));
					subMesh.verts.Add(new Vector3(i + 1, y, j + 1));
					subMesh.verts.Add(new Vector3(i + 1, y, j));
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
