using UnityEngine;
using Verse;

namespace VerseBase;

public static class MatLoader
{
	public static Material LoadMat(string matPath)
	{
		Material material = (Material)Resources.Load("Materials/" + matPath, typeof(Material));
		if (material == null)
		{
			Log.Warning("Could not load material " + matPath);
		}
		return new Material(material);
	}
}
