using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace VerseBase;

public static class MaterialAtlasPool
{
	private class MaterialAtlas
	{
		protected Material[] SubMatList = new Material[16];

		public MaterialAtlas(Material newRootMat)
		{
			for (int i = 0; i < 16; i++)
			{
				Material material = new Material(newRootMat);
				material.SetTextureScale("_MainTex", new Vector2(0.24414062f, 0.24414062f));
				float x = (float)(i % 4) * 0.25f + 0.0029296875f;
				float y = (float)(i / 4) * 0.25f + 0.0029296875f;
				material.SetTextureOffset("_MainTex", new Vector2(x, y));
				SubMatList[i] = material;
			}
		}

		public Material SubMat(LinkDirections linkSet)
		{
			if ((int)linkSet >= SubMatList.Length)
			{
				Log.Warning("Cannot get submat of index " + (int)linkSet + ": out of range.");
				return BaseContent.BadMat;
			}
			return SubMatList[(int)linkSet];
		}
	}

	private static Dictionary<Material, MaterialAtlas> atlasDict = new Dictionary<Material, MaterialAtlas>();

	public static Material SubMaterialFromAtlas(Material mat, LinkDirections LinkSet)
	{
		if (!atlasDict.ContainsKey(mat))
		{
			atlasDict.Add(mat, new MaterialAtlas(mat));
		}
		return atlasDict[mat].SubMat(LinkSet);
	}
}
