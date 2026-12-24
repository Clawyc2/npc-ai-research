using RimWorld;
using UnityEngine;
using VerseBase;

namespace Verse;

public class SectionLayer_HomeRegion : SectionLayer_BoolGrid
{
	protected override bool ShouldRender => OverlayDrawHandler.ShouldDrawHomeRegion;

	protected override bool[] Grid => Find.HomeRegionGrid.grid;

	public SectionLayer_HomeRegion(Section section)
		: base(section)
	{
		relevantChangeTypes.Add(MapChangeType.HomeRegion);
		material = MaterialMaker.NewSolidColorMaterial(new Color(0.3f, 0.3f, 0.9f, 0.4f));
		material.renderQueue = 3600;
	}
}
