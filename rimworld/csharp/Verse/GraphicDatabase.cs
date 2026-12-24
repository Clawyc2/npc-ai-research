using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Verse;

public static class GraphicDatabase<T> where T : Graphic, new()
{
	private static Dictionary<int, T> loadedGraphics = new Dictionary<int, T>();

	private static T badGraphicInt = (T)null;

	private static T BadGraphic
	{
		get
		{
			if (badGraphicInt == null)
			{
				badGraphicInt = new T();
				badGraphicInt.TryInitWith(BaseContent.BadTexPath, Color.white);
			}
			return badGraphicInt;
		}
	}

	public static void Reinit()
	{
		loadedGraphics.Clear();
	}

	public static T GetGraphic(string graphicPath, Color color, Material baseMat)
	{
		T val = TryGetGraphic(graphicPath, color, baseMat);
		if (val != null)
		{
			return val;
		}
		Log.Error("Found no graphic at " + graphicPath);
		return loadedGraphics.Values.First();
	}

	public static T TryGetGraphic(string graphicPath, Color color, Material baseMat, bool reportFailure = true)
	{
		if (graphicPath.NullOrEmpty())
		{
			Log.Error("GetGraphic with null graphicPath.");
			return BadGraphic;
		}
		int key = HashOf(graphicPath, color);
		if (loadedGraphics.TryGetValue(key, out var value))
		{
			return value;
		}
		T val = new T();
		if (val.TryInitWith(graphicPath, color, baseMat, reportFailure))
		{
			loadedGraphics.Add(key, val);
			return val;
		}
		return (T)null;
	}

	private static int HashOf(string graphicPath, Color color)
	{
		return color.GetHashCode() * graphicPath.GetHashCode();
	}
}
