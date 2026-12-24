using RimWorld;
using UnityEngine;
using VerseBase;

namespace Verse;

public class SectionLayer_NoRoofRegion : SectionLayer_BoolGrid
{
	protected override bool ShouldRender => OverlayDrawHandler.ShouldDrawNoRoofRegion;

	protected override bool[] Grid => Find.NoRoofRegionGrid.grid;

	public SectionLayer_NoRoofRegion(Section section)
		: base(section)
	{
		relevantChangeTypes.Add(MapChangeType.NoRoofRegion);
		material = MaterialMaker.NewSolidColorMaterial(new Color(0.9f, 0.3f, 0.3f, 0.4f));
		material.renderQueue = 3600;
	}
}
