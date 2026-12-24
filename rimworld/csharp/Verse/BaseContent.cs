using UnityEngine;
using VerseBase;

namespace Verse;

public static class BaseContent
{
	public static readonly string BadTexPath = "UI/Misc/BadTexture";

	public static readonly Material BadMat = MaterialPool.MatFrom(BadTexPath, MatBases.Cutout);

	public static readonly Texture2D BadTex = ContentFinder<Texture2D>.Get(BadTexPath);

	public static readonly Texture2D BlackTex = MaterialMaker.NewSolidColorTexture(Color.black);

	public static readonly Texture2D WhiteTex = MaterialMaker.NewSolidColorTexture(Color.white);

	public static readonly Texture2D ClearTex = MaterialMaker.NewSolidColorTexture(Color.clear);

	public static readonly Material BlackMat = MaterialMaker.NewSolidColorMaterial(Color.black);

	public static readonly Material WhiteMat = MaterialMaker.NewSolidColorMaterial(Color.white);

	public static readonly Material ClearMat = MaterialMaker.NewSolidColorMaterial(Color.clear);
}
