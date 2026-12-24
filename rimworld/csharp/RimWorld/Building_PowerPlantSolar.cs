using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld;

public class Building_PowerPlantSolar : Building_PowerPlant
{
	private const float FullSunPower = 1700f;

	private const float NightPower = 0f;

	private static readonly Vector2 BarSize = new Vector2(2.3f, 0.14f);

	private static readonly Material BarFilledMat = MaterialMaker.NewSolidColorMaterial(new Color(0.5f, 0.475f, 0.1f));

	private static readonly Material BarUnfilledMat = MaterialMaker.NewSolidColorMaterial(new Color(0.15f, 0.15f, 0.15f));

	public override void Tick()
	{
		base.Tick();
		if (Find.RoofGrid.Roofed(base.Position))
		{
			powerComp.powerOutput = 0f;
		}
		else
		{
			powerComp.powerOutput = Mathf.Lerp(0f, 1700f, SkyManager.curSkyGlowPercent);
		}
	}

	public override void Draw()
	{
		base.Draw();
		GenDraw.FillableBarRequest r = default(GenDraw.FillableBarRequest);
		r.center = DrawPos + Vector3.up * 0.1f;
		r.size = BarSize;
		r.fillPercent = powerComp.powerOutput / 1700f;
		r.filledMat = BarFilledMat;
		r.unfilledMat = BarUnfilledMat;
		r.margin = 0.15f;
		IntRot intRot = rotation;
		intRot.Rotate(RotationDirection.Clockwise);
		r.rotation = intRot;
		GenDraw.DrawFillableBar(r);
	}
}
