using UnityEngine;
using Verse;

namespace VerseBase;

public struct MaterialRequest
{
	public Texture2D baseTex;

	public Material baseMat;

	public Color color;

	public string BaseTexPath
	{
		set
		{
			baseTex = ContentFinder<Texture2D>.Get(value);
		}
	}

	public MaterialRequest(Texture2D tex)
	{
		baseTex = tex;
		baseMat = MatBases.Cutout;
		color = Color.white;
	}

	public MaterialRequest(Texture2D tex, Material baseMat)
	{
		baseTex = tex;
		this.baseMat = baseMat;
		color = Color.white;
	}

	public MaterialRequest(Texture2D tex, Material baseMat, Color color)
	{
		baseTex = tex;
		this.baseMat = baseMat;
		this.color = color;
	}

	public override int GetHashCode()
	{
		return baseTex.GetHashCode() ^ (baseMat.GetHashCode() * color.GetHashCode());
	}

	public override bool Equals(object obj)
	{
		if (!(obj is MaterialRequest materialRequest))
		{
			return false;
		}
		return materialRequest.baseTex == baseTex && materialRequest.baseMat == baseMat && materialRequest.color == color;
	}

	public override string ToString()
	{
		return "MaterialRequest(" + baseTex.ToString() + ", " + baseMat.ToString() + ", " + color.ToString() + ")";
	}
}
