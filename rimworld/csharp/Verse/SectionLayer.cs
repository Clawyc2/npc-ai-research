using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public abstract class SectionLayer
{
	protected Section section;

	public List<MapChangeType> relevantChangeTypes = new List<MapChangeType>();

	public List<LayerSubMesh> subMeshes = new List<LayerSubMesh>();

	public SectionLayer(Section section)
	{
		this.section = section;
	}

	public LayerSubMesh GetSubMesh(Material material)
	{
		foreach (LayerSubMesh subMesh in subMeshes)
		{
			if (subMesh.material == material)
			{
				return subMesh;
			}
		}
		LayerSubMesh layerSubMesh = new LayerSubMesh(new Mesh(), material);
		subMeshes.Add(layerSubMesh);
		return layerSubMesh;
	}

	protected void CookAll(MeshParts tags)
	{
		foreach (LayerSubMesh subMesh in subMeshes)
		{
			subMesh.Cook(tags);
		}
	}

	protected void CookAllNonEmpty(MeshParts tags)
	{
		foreach (LayerSubMesh subMesh in subMeshes)
		{
			if (subMesh.verts.Count > 0)
			{
				subMesh.Cook(MeshParts.All);
			}
		}
	}

	public virtual void DrawLayer()
	{
		int count = subMeshes.Count;
		for (int i = 0; i < count; i++)
		{
			LayerSubMesh layerSubMesh = subMeshes[i];
			if (layerSubMesh.cooked && !layerSubMesh.disabled)
			{
				Graphics.DrawMesh(layerSubMesh.mesh, Vector3.zero, Quaternion.identity, layerSubMesh.material, 0);
			}
		}
	}

	public abstract void Regenerate();

	protected void ClearSubMeshes(MeshParts parts)
	{
		foreach (LayerSubMesh subMesh in subMeshes)
		{
			subMesh.Clear(parts);
		}
	}
}
