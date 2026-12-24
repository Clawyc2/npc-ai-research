using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public class LayerSubMesh
{
	public bool cooked;

	public bool disabled;

	public Material material;

	public Mesh mesh;

	public List<Vector3> verts = new List<Vector3>();

	public List<int> tris = new List<int>();

	public List<Color32> colors = new List<Color32>();

	public List<Vector2> uvs = new List<Vector2>();

	public LayerSubMesh(Mesh mesh, Material material)
	{
		this.mesh = mesh;
		this.material = material;
	}

	public void Clear(MeshParts parts)
	{
		if ((parts & MeshParts.Verts) != 0)
		{
			verts.Clear();
		}
		if ((parts & MeshParts.Tris) != 0)
		{
			tris.Clear();
		}
		if ((parts & MeshParts.Colors) != 0)
		{
			colors.Clear();
		}
		if ((parts & MeshParts.UVs) != 0)
		{
			uvs.Clear();
		}
		cooked = false;
	}

	public void Cook(MeshParts parts)
	{
		if ((parts & MeshParts.Verts) != 0 || (parts & MeshParts.Tris) != 0)
		{
			mesh.Clear();
		}
		if ((parts & MeshParts.Verts) != 0)
		{
			if (verts.Count > 0)
			{
				mesh.vertices = verts.ToArray();
			}
			else
			{
				Log.Error("Cannot cook Verts for " + material.ToString() + ": no ingredients data. If you want to not render this submesh, disable it.");
			}
		}
		if ((parts & MeshParts.Tris) != 0)
		{
			if (tris.Count > 0)
			{
				mesh.SetTriangles(tris.ToArray(), 0);
			}
			else
			{
				Log.Error("Cannot cook Tris for " + material.ToString() + ": no ingredients data.");
			}
		}
		if ((parts & MeshParts.Colors) != 0 && colors.Count > 0)
		{
			mesh.colors32 = colors.ToArray();
		}
		if ((parts & MeshParts.UVs) != 0 && uvs.Count > 0)
		{
			mesh.uv = uvs.ToArray();
		}
		cooked = true;
	}

	public override string ToString()
	{
		return "LayerSubMesh(" + material.ToString() + ")";
	}
}
