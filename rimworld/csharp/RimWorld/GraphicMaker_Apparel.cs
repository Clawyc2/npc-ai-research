using Verse;

namespace RimWorld;

public static class GraphicMaker_Apparel
{
	public static Graphic_Apparel GetGraphicApparel(Apparel apparel, BodyType bodyType)
	{
		if (bodyType == BodyType.Undefined)
		{
			Log.Error("Getting apparel graphic with undefined body type.");
			bodyType = BodyType.Male;
		}
		string graphicPath = ((apparel.def.apparel.Layer != ApparelLayer.Overhead) ? (apparel.def.apparel.graphicPath + "_" + bodyType) : apparel.def.apparel.graphicPath);
		Graphic_Apparel graphic_Apparel = new Graphic_Apparel(graphicPath, apparel.color);
		graphic_Apparel.sourceApparel = apparel;
		return graphic_Apparel;
	}
}
