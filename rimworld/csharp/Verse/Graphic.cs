using UnityEngine;
using VerseBase;

namespace Verse;

public class Graphic
{
	public string graphicPath;

	private Material[] mats = new Material[3];

	public Material MatFront => mats[2];

	public Material MatSide => mats[1];

	public Material MatBack => mats[0];

	public Color Color => mats[0].color;

	public bool ShouldDrawRotated => MatSide == MatBack;

	public Graphic()
	{
	}

	public Graphic(string graphicPath, Color color)
	{
		TryInitWith(graphicPath, color);
	}

	public Graphic(string graphicPath, Color color, Material baseMat)
	{
		TryInitWith(graphicPath, color, baseMat);
	}

	public bool TryInitWith(string graphicPath, Color color)
	{
		return TryInitWith(graphicPath, color, MatBases.Cutout);
	}

	public bool TryInitWith(string graphicPath, Color color, Material baseMat, bool reportFailure = true)
	{
		this.graphicPath = graphicPath;
		MaterialRequest req = default(MaterialRequest);
		req.baseTex = ContentFinder<Texture2D>.Get(graphicPath + "_back", reportFailure);
		if (req.baseTex == null)
		{
			return false;
		}
		req.baseMat = baseMat;
		req.color = color;
		mats[0] = MaterialPool.MatFrom(req);
		req = default(MaterialRequest);
		req.baseTex = ContentFinder<Texture2D>.Get(graphicPath + "_side", reportFailure: false);
		if (req.baseTex == null)
		{
			mats[1] = mats[0];
		}
		else
		{
			req.baseMat = baseMat;
			req.color = color;
			mats[1] = MaterialPool.MatFrom(req);
		}
		req = default(MaterialRequest);
		req.baseTex = ContentFinder<Texture2D>.Get(graphicPath + "_front", reportFailure: false);
		if (req.baseTex == null)
		{
			mats[2] = mats[0];
		}
		else
		{
			req.baseMat = baseMat;
			req.color = color;
			mats[2] = MaterialPool.MatFrom(req);
		}
		return true;
	}

	public Material MatAt(IntRot rot)
	{
		int num = rot.AsInt;
		if (num == 3)
		{
			num = 1;
		}
		return mats[num];
	}

	public override string ToString()
	{
		return "Graphic graphicPath=" + graphicPath + " Color=" + Color;
	}

	public Mesh DrawMesh(IntRot rot, IntVec2 size, bool overdraw)
	{
		if (size.x == 1 && size.z == 1)
		{
			if (!overdraw)
			{
				if (rot == IntRot.west)
				{
					return MeshPool.plane10Flip;
				}
				return MeshPool.plane10;
			}
			if (rot == IntRot.west)
			{
				return MeshPool.plane30Flip;
			}
			return MeshPool.plane30;
		}
		if (ShouldDrawRotated)
		{
			IntVec2 intVec = size;
			if (overdraw)
			{
				intVec.x += 2;
				intVec.z += 2;
			}
			return MeshPool.gridPlanes[intVec.x, intVec.z];
		}
		IntVec2 intVec2 = ((rot.IsHorizontal || !(MatSide != MatBack)) ? new IntVec2(size.z, size.x) : size);
		if (overdraw)
		{
			intVec2.x += 2;
			intVec2.z += 2;
		}
		if (rot == IntRot.west)
		{
			return MeshPool.gridPlanesFlip[intVec2.x, intVec2.z];
		}
		return MeshPool.gridPlanes[intVec2.x, intVec2.z];
	}
}
