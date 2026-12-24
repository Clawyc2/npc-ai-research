using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace VerseBase;

public static class MaterialPool
{
	private class GeneratedMaterialDatabase
	{
		private Dictionary<MaterialRequest, Material> innerDict = new Dictionary<MaterialRequest, Material>();

		public Material this[MaterialRequest req]
		{
			get
			{
				if (innerDict.TryGetValue(req, out var value))
				{
					return value;
				}
				return null;
			}
		}

		public void Add(MaterialRequest req, Material outMat)
		{
			if (innerDict.ContainsKey(req))
			{
				Log.Error("Hash collision in GeneratedMaterialDatabase when adding " + req);
			}
			else
			{
				innerDict.Add(req, outMat);
			}
		}
	}

	private static GeneratedMaterialDatabase matDatabase = new GeneratedMaterialDatabase();

	public static Material MatFrom(string texPath, bool reportFailure)
	{
		if (texPath == null || texPath == "null")
		{
			return null;
		}
		MaterialRequest req = new MaterialRequest(ContentFinder<Texture2D>.Get(texPath, reportFailure));
		return MatFrom(req);
	}

	public static Material MatFrom(string texPath)
	{
		if (texPath == null || texPath == "null")
		{
			return null;
		}
		MaterialRequest req = new MaterialRequest(ContentFinder<Texture2D>.Get(texPath));
		return MatFrom(req);
	}

	public static Material MatFrom(Texture2D srcTex)
	{
		MaterialRequest req = new MaterialRequest(srcTex);
		return MatFrom(req);
	}

	public static Material MatFrom(string texPath, Material baseMat)
	{
		MaterialRequest req = new MaterialRequest(ContentFinder<Texture2D>.Get(texPath), baseMat);
		return MatFrom(req);
	}

	public static Material MatFrom(MaterialRequest req)
	{
		if (req.baseTex == null)
		{
			Log.Error("MatFrom with null sourceTex");
			return BaseContent.BadMat;
		}
		if (req.baseMat == null)
		{
			Log.Warning("Matfrom with null baseMat ");
			return BaseContent.BadMat;
		}
		Material material = matDatabase[req];
		if (material != null)
		{
			return material;
		}
		Material material2 = new Material(req.baseMat);
		material2.mainTexture = req.baseTex;
		material2.color = req.color;
		material2.name = req.baseMat.name + "_" + req.baseTex.name;
		material2.renderQueue = req.baseMat.renderQueue;
		matDatabase.Add(req, material2);
		if (req.baseMat == MatBases.PlantCutout)
		{
			WindManager.Notify_PlantMaterialCreated(material2);
		}
		return material2;
	}

	public static IEnumerable<Material> MatsFromFolder(string texturesFolderPath, Material baseMat)
	{
		foreach (Texture2D tex in ContentFinder<Texture2D>.GetAllInFolder(texturesFolderPath))
		{
			MaterialRequest req = new MaterialRequest(tex, baseMat);
			yield return MatFrom(req);
		}
	}
}
