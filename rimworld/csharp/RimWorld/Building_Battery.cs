using System.Linq;
using UnityEngine;
using Verse;
using Verse.Sound;
using VerseBase;

namespace RimWorld;

public class Building_Battery : Building
{
	private const float MinEnergyToExplode = 500f;

	private const float EnergyToLoseWhenExplode = 400f;

	private const float ExplodeChancePerDamage = 0.05f;

	private int ticksToExplode;

	private Sustainer wickSustainer;

	private static readonly Vector2 BarSize = new Vector2(1.3f, 0.4f);

	private static readonly Material BarFilledMat = MaterialMaker.NewSolidColorMaterial(new Color(0.9f, 0.85f, 0.2f));

	private static readonly Material BarUnfilledMat = MaterialMaker.NewSolidColorMaterial(new Color(0.3f, 0.3f, 0.3f));

	private static readonly SoundDef WickSound = SoundDef.Named("HissSmall");

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref ticksToExplode, "ticksToExplode", 0);
	}

	public override void Draw()
	{
		base.Draw();
		CompPowerBattery comp = GetComp<CompPowerBattery>();
		GenDraw.FillableBarRequest r = default(GenDraw.FillableBarRequest);
		r.center = DrawPos + Vector3.up * 0.1f;
		r.size = BarSize;
		r.fillPercent = comp.StoredEnergy / comp.def.storedEnergyMax;
		r.filledMat = BarFilledMat;
		r.unfilledMat = BarUnfilledMat;
		r.margin = 0.15f;
		IntRot intRot = rotation;
		intRot.Rotate(RotationDirection.Clockwise);
		r.rotation = intRot;
		GenDraw.DrawFillableBar(r);
		if (ticksToExplode > 0)
		{
			OverlayDrawer.DrawOverlay(this, OverlayTypes.BurningWick);
		}
	}

	public override void Tick()
	{
		base.Tick();
		if (ticksToExplode > 0)
		{
			wickSustainer.Maintain();
			ticksToExplode--;
			if (ticksToExplode == 0)
			{
				IntVec3 loc = GenAdj.CellsOccupiedBy(this).ToList().RandomListElement();
				float radius = Rand.Range(0.5f, 1f) * 3f;
				GenExplosion.DoExplosion(loc, radius, DamageTypeDefOf.Flame, null);
				GetComp<CompPowerBattery>().DrawPower(400f);
			}
		}
	}

	protected override void ApplyDamage(DamageInfo dinfo)
	{
		base.ApplyDamage(dinfo);
		if (ticksToExplode == 0 && dinfo.Def == DamageTypeDefOf.Flame && Rand.Value < 0.05f && GetComp<CompPowerBattery>().StoredEnergy > 500f)
		{
			ticksToExplode = Rand.Range(70, 150);
			SoundInfo info = SoundInfo.InWorld(this, MaintenanceType.PerTick);
			wickSustainer = WickSound.TrySpawnSustainer(info);
		}
	}
}
