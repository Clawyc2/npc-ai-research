using System.Collections.Generic;
using UnityEngine;
using VerseBase;

namespace Verse;

public class ScatterableDef : Def
{
	public string texturePath = string.Empty;

	public List<string> relevantTerrains = new List<string>();

	public float minSize;

	public float maxSize;

	public float selectionWeight = 100f;

	public string scatterType = string.Empty;

	public Material mat;

	public override void PostLoad()
	{
		base.PostLoad();
		if (defName == "UnnamedDef")
		{
			defName = "Scatterable_" + texturePath;
		}
		mat = MaterialPool.MatFrom(texturePath, MatBases.Transparent);
	}
}
