using RimWorld;
using UnityEngine;

namespace Verse;

public static class GraphicGetter_NakedPawn
{
	private const string NakedBodyTextureFolderPath = "Things/Pawn/Humanoid/Bodies/";

	public static Graphic GetNakedBodyGraphic(BodyType bodyType, Color skinColor, Material baseMat)
	{
		if (bodyType == BodyType.Undefined)
		{
			Log.Error("Getting naked body graphic with undefined body type.");
			bodyType = BodyType.Male;
		}
		string text = "Naked_" + bodyType;
		string graphicPath = "Things/Pawn/Humanoid/Bodies/" + text;
		return GraphicDatabase<Graphic>.GetGraphic(graphicPath, skinColor, baseMat);
	}
}
