using UnityEngine;
using Verse;
using Verse.Sound;
using VerseBase;

namespace RimWorld;

public class WeatherEvent_LightningStrike : WeatherEvent_Lightning
{
	private IntVec3 strikeLoc = IntVec3.Invalid;

	private Mesh boltMesh;

	private static readonly Material LightningMat = MatLoader.LoadMat("Weather/LightningBolt");

	public WeatherEvent_LightningStrike()
	{
	}

	public WeatherEvent_LightningStrike(IntVec3 forcedStrikeLoc)
		: this()
	{
		strikeLoc = forcedStrikeLoc;
	}

	public override void FireEvent()
	{
		base.FireEvent();
		if (!strikeLoc.IsValid)
		{
			strikeLoc = GenCellFinder.RandomCellWith((IntVec3 sq) => sq.Standable() && !Find.RoofGrid.Roofed(sq));
		}
		boltMesh = LightningBoltMeshPool.RandomBoltMesh;
		GenExplosion.DoExplosion(strikeLoc, 1.9f, DamageTypeDefOf.Flame, null);
		Vector3 spawnLoc = strikeLoc.ToVector3Shifted();
		for (int i = 0; i < 4; i++)
		{
			MoteMaker.TryThrowSmoke(spawnLoc, 1.5f);
			MoteMaker.TryThrowMicroSparks(spawnLoc);
			MoteMaker.ThrowLightningGlow(spawnLoc, 1.5f);
		}
		SoundInfo info = SoundInfo.InWorld(strikeLoc);
		SoundDef.Named("Thunder_OnMap").PlayOneShot(info);
	}

	public override void WeatherEventDraw()
	{
		Graphics.DrawMesh(boltMesh, strikeLoc.ToVector3ShiftedWithAltitude(AltitudeLayer.Weather), Quaternion.identity, FadedMaterialPool.FadedVersionOf(LightningMat, base.LightningBrightness), 0);
	}
}
