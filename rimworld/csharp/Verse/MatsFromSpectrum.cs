using UnityEngine;
using VerseBase;

namespace Verse;

public static class MatsFromSpectrum
{
	public static Material Get(Color[] spectrum, float val)
	{
		Color col = ColorsFromSpectrum.Get(spectrum, val);
		return MaterialMaker.NewSolidColorMaterial(col, MatBases.MetaOverlay);
	}
}
