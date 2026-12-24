using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld;

public class Graphic_Apparel : Graphic
{
	public Apparel sourceApparel;

	public Graphic_Apparel(string graphicPath, Color color)
		: base(graphicPath, color, MatBases.Cutout)
	{
	}
}
