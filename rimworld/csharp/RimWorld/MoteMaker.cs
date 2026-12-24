using UnityEngine;
using Verse;

namespace RimWorld;

public static class MoteMaker
{
	public static void ThrowText(Vector3 spawnLoc, string text, Color color)
	{
		IntVec3 loc = spawnLoc.ToIntVec3();
		TextMote textMote = (TextMote)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_Text"));
		GenSpawn.Spawn(textMote, loc);
		textMote.exactPosition = spawnLoc;
		textMote.exactMoveDirection = Rand.Range(5, 35);
		textMote.exactPosition.y = Altitudes.AltitudeFor(AltitudeLayer.OverheadMote);
		textMote.exactVelocity = Rand.Range(0.007f, 0.0075f);
		textMote.text = text;
		textMote.textColor = color;
	}

	private static MoteThrown NewBaseAirPuff(IntVec3 spawnSq)
	{
		MoteThrown moteThrown = (MoteThrown)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_AirPuff"));
		GenSpawn.Spawn(moteThrown, spawnSq);
		moteThrown.ScaleUniform = 1.5f;
		moteThrown.exactRotationRate = Rand.RangeInclusive(-4, 4);
		return moteThrown;
	}

	public static void ThrowAirPuffUp(Vector3 spawnLoc, AltitudeLayer alt)
	{
		if (spawnLoc.ToIntVec3().ShouldSpawnMotesAt())
		{
			MoteThrown moteThrown = NewBaseAirPuff(spawnLoc.ToIntVec3());
			moteThrown.exactPosition = spawnLoc;
			moteThrown.exactPosition -= new Vector3(0.5f, 0f, 0.5f);
			moteThrown.exactPosition += new Vector3(Rand.Value, 0f, Rand.Value);
			moteThrown.exactMoveDirection = Rand.Range(0, 360);
			moteThrown.exactPosition.y = Altitudes.AltitudeFor(alt);
			moteThrown.exactVelocity = Rand.Range(0.02f, 0.025f);
		}
	}

	public static void TryThrowSmoke(Vector3 spawnLoc, float size)
	{
		if (spawnLoc.ShouldSpawnMotesAt())
		{
			IntVec3 loc = spawnLoc.ToIntVec3();
			if (!MoteCounter.SaturatedLowPriority)
			{
				MoteThrown moteThrown = (MoteThrown)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_Smoke"));
				GenSpawn.Spawn(moteThrown, loc);
				moteThrown.ScaleUniform = Rand.Range(1.5f, 2.5f) * size;
				moteThrown.exactRotationRate = Rand.Range(-0.5f, 0.5f);
				moteThrown.exactPosition = spawnLoc;
				moteThrown.exactMoveDirection = Rand.Range(30, 40);
				moteThrown.exactPosition.y = Altitudes.AltitudeFor(AltitudeLayer.OverheadMote);
				moteThrown.exactVelocity = Rand.Range(0.008f, 0.012f);
			}
		}
	}

	public static void TryThrowFireGlow(Vector3 spawnLoc, float size)
	{
		if (spawnLoc.ShouldSpawnMotesAt())
		{
			IntVec3 loc = spawnLoc.ToIntVec3();
			if (!MoteCounter.Saturated)
			{
				spawnLoc.y = Altitudes.AltitudeFor(AltitudeLayer.Weather);
				MoteThrown moteThrown = (MoteThrown)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_FireGlow"));
				GenSpawn.Spawn(moteThrown, loc);
				moteThrown.ScaleUniform = Rand.Range(4f, 6f) * size;
				moteThrown.exactRotationRate = Rand.Range(-0.05f, 0.05f);
				moteThrown.exactPosition = spawnLoc;
				moteThrown.exactMoveDirection = Rand.Range(0, 360);
				moteThrown.exactVelocity = Rand.Range(0.0002f, 0.0002f);
			}
		}
	}

	public static void TryThrowMicroSparks(Vector3 spawnLoc)
	{
		if (spawnLoc.ShouldSpawnMotesAt())
		{
			IntVec3 loc = spawnLoc.ToIntVec3();
			if (!MoteCounter.Saturated)
			{
				spawnLoc.y = Altitudes.AltitudeFor(AltitudeLayer.Weather);
				MoteThrown moteThrown = (MoteThrown)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_MicroSparks"));
				GenSpawn.Spawn(moteThrown, loc);
				moteThrown.ScaleUniform = Rand.Range(0.8f, 1.2f);
				moteThrown.exactRotationRate = Rand.Range(-0.2f, 0.2f);
				moteThrown.exactPosition = spawnLoc;
				moteThrown.exactPosition -= new Vector3(0.5f, 0f, 0.5f);
				moteThrown.exactPosition += new Vector3(Rand.Value, 0f, Rand.Value);
				moteThrown.exactMoveDirection = Rand.Range(35, 45);
				moteThrown.exactVelocity = Rand.Range(0.02f, 0.02f);
			}
		}
	}

	public static void TryThrowElectricalSpark(Vector3 spawnLoc)
	{
		if (spawnLoc.ShouldSpawnMotesAt())
		{
			IntVec3 loc = spawnLoc.ToIntVec3();
			if (!MoteCounter.SaturatedLowPriority)
			{
				MoteThrown moteThrown = (MoteThrown)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_ElectricalSpark"));
				GenSpawn.Spawn(moteThrown, loc);
				moteThrown.ScaleUniform = Rand.Range(3f, 4.5f);
				moteThrown.exactRotationRate = Rand.Range(-0.5f, 0.5f);
				moteThrown.exactPosition = spawnLoc;
				moteThrown.exactMoveDirection = Rand.Range(0, 360);
				moteThrown.exactPosition.y = Altitudes.AltitudeFor(AltitudeLayer.OverheadMote);
				moteThrown.exactVelocity = Rand.Range(0.008f, 0.012f);
			}
		}
	}

	public static void ThrowLightningGlow(Vector3 spawnLoc, float size)
	{
		if (spawnLoc.ShouldSpawnMotesAt())
		{
			spawnLoc.y = Altitudes.AltitudeFor(AltitudeLayer.Weather);
			MoteThrown moteThrown = (MoteThrown)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_LightningGlow"));
			GenSpawn.Spawn(moteThrown, spawnLoc.ToIntVec3());
			moteThrown.ScaleUniform = Rand.Range(4f, 6f) * size;
			moteThrown.exactRotationRate = Rand.Range(-0.05f, 0.05f);
			moteThrown.exactPosition = spawnLoc + size * new Vector3(Rand.Value - 0.5f, 0f, Rand.Value - 0.5f);
			moteThrown.exactMoveDirection = Rand.Range(0, 360);
			moteThrown.exactVelocity = Rand.Range(0.0002f, 0.0002f);
		}
	}

	public static void PlaceFootprint(Vector3 spawnLoc, float rot)
	{
		if (spawnLoc.ShouldSpawnMotesAt())
		{
			MoteThrown moteThrown = (MoteThrown)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_Footprint"));
			GenSpawn.Spawn(moteThrown, spawnLoc.ToIntVec3());
			moteThrown.ScaleUniform = 0.5f;
			moteThrown.exactRotation = rot;
			moteThrown.exactPosition = spawnLoc;
			moteThrown.exactPosition.y = Altitudes.AltitudeFor(AltitudeLayer.LowMote);
		}
	}

	public static Mote MakeShotHitSpark(Vector3 spawnLoc)
	{
		if (!spawnLoc.ShouldSpawnMotesAt())
		{
			return null;
		}
		MoteThrown moteThrown = (MoteThrown)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_ShotHit_Spark"));
		GenSpawn.Spawn(moteThrown, spawnLoc.ToIntVec3());
		moteThrown.exactPosition = spawnLoc;
		return moteThrown;
	}

	public static Mote MakeShotHitDirt(Vector3 spawnLoc)
	{
		if (!spawnLoc.ShouldSpawnMotesAt())
		{
			return null;
		}
		MoteThrown moteThrown = (MoteThrown)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_ShotHit_Dirt"));
		GenSpawn.Spawn(moteThrown, spawnLoc.ToIntVec3());
		moteThrown.exactPosition = spawnLoc;
		return moteThrown;
	}

	public static MoteAttached MakeStunOverlay(Thing stunnedThing)
	{
		MoteAttached moteAttached = (MoteAttached)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_Stun"));
		GenSpawn.Spawn(moteAttached, stunnedThing.Position);
		moteAttached.AttachTo(stunnedThing);
		return moteAttached;
	}

	public static void MakeSpeechOverlay(Pawn talker)
	{
		MoteAttached moteAttached = (MoteAttached)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_Speech"));
		GenSpawn.Spawn(moteAttached, talker.Position);
		moteAttached.ScaleUniform = 1.25f;
		moteAttached.AttachTo(talker);
	}

	public static MoteAttached MakeInteractionOverlay(string moteName, Thing A, Thing B)
	{
		MoteAttached moteAttached = (MoteAttached)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_" + moteName));
		GenSpawn.Spawn(moteAttached, A.Position);
		moteAttached.ScaleUniform = 0.5f;
		moteAttached.AttachTo(A, B);
		return moteAttached;
	}

	public static void ThrowDustPuff(IntVec3 spawnSq, float scale)
	{
		Vector3 spawnLoc = spawnSq.ToVector3() + new Vector3(Rand.Value, 0f, Rand.Value);
		ThrowDustPuff(spawnLoc, scale);
	}

	public static void ThrowDustPuff(Vector3 spawnLoc, float scale)
	{
		if (spawnLoc.ShouldSpawnMotesAt())
		{
			MoteThrown moteThrown = (MoteThrown)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_DustPuff"));
			GenSpawn.Spawn(moteThrown, spawnLoc.ToIntVec3());
			moteThrown.ScaleUniform = 1.9f * scale;
			moteThrown.exactRotationRate = Rand.Range(-1, 1);
			moteThrown.exactVelocity = Rand.Range(0.01f, 0.013f);
			moteThrown.exactPosition = spawnLoc;
			moteThrown.exactPosition.y = Altitudes.AltitudeFor(AltitudeLayer.Projectile);
			moteThrown.exactMoveDirection = Rand.Range(0, 360);
		}
	}

	public static void PlaceTempRoof(IntVec3 spawnSq)
	{
		if (spawnSq.ShouldSpawnMotesAt())
		{
			Mote mote = (Mote)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_TempRoof"));
			GenSpawn.Spawn(mote, spawnSq);
			mote.exactPosition = spawnSq.ToVector3Shifted();
			mote.exactPosition.y = Altitudes.AltitudeFor(AltitudeLayer.MetaOverlays);
		}
	}

	public static void ThrowExplosionCell(IntVec3 spawnSq)
	{
		if (spawnSq.ShouldSpawnMotesAt())
		{
			Mote mote = (Mote)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_Blast"));
			GenSpawn.Spawn(mote, spawnSq);
			mote.exactRotation = 90 * Rand.Range(0, 4);
			mote.exactPosition = spawnSq.ToVector3Shifted();
			mote.exactPosition.y = Altitudes.AltitudeFor(AltitudeLayer.MetaOverlays);
			if (Rand.Value < 0.7f)
			{
				ThrowDustPuff(spawnSq, 1.2f);
			}
		}
	}

	public static void ThrowEMPExplosionCell(IntVec3 spawnSq)
	{
		if (spawnSq.ShouldSpawnMotesAt())
		{
			Mote mote = (Mote)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_EMPBlast"));
			GenSpawn.Spawn(mote, spawnSq);
			mote.exactRotation = 90 * Rand.RangeInclusive(0, 3);
			mote.exactPosition = spawnSq.ToVector3Shifted();
			mote.exactPosition.y = Altitudes.AltitudeFor(AltitudeLayer.MetaOverlays);
			if (Rand.Value < 0.7f)
			{
				ThrowDustPuff(spawnSq, 1.2f);
			}
		}
	}

	private static Mote ThrowIcon(IntVec3 spawnSq, string defName)
	{
		if (!spawnSq.ShouldSpawnMotesAt())
		{
			return null;
		}
		MoteThrown moteThrown = (MoteThrown)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed(defName));
		GenSpawn.Spawn(moteThrown, spawnSq);
		moteThrown.ScaleUniform = 0.7f;
		moteThrown.exactRotationRate = Rand.Range(-0.05f, 0.05f);
		moteThrown.exactVelocity = Rand.Range(0.007f, 0.007f);
		moteThrown.exactPosition = spawnSq.ToVector3Shifted();
		moteThrown.exactPosition += new Vector3(0.35f, 0f, 0.35f);
		moteThrown.exactPosition += new Vector3(Rand.Value, 0f, Rand.Value) * 0.1f;
		moteThrown.exactPosition.y = Altitudes.AltitudeFor(AltitudeLayer.MetaOverlays);
		moteThrown.exactMoveDirection = Rand.Range(30, 60);
		return moteThrown;
	}

	public static void ThrowHealingCross(IntVec3 spawnSq)
	{
		ThrowIcon(spawnSq, "Mote_HealingCross");
	}

	public static void ThrowSleepZ(IntVec3 spawnSq)
	{
		ThrowIcon(spawnSq, "Mote_SleepZ");
	}

	public static void ThrowIncapIcon(IntVec3 spawnSq)
	{
		ThrowIcon(spawnSq, "Mote_IncapIcon");
	}

	public static void ThrowFeedback(IntVec3 spawnSq, string feedbackName)
	{
		Mote mote = (Mote)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_" + feedbackName));
		GenSpawn.Spawn(mote, spawnSq);
		mote.exactPosition = spawnSq.ToVector3Shifted();
		mote.exactPosition.y = Altitudes.AltitudeFor(AltitudeLayer.MetaOverlays);
	}

	public static void ThrowFlash(IntVec3 spawnSq, string flashName, float scale)
	{
		Mote mote = (Mote)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_" + flashName));
		GenSpawn.Spawn(mote, spawnSq);
		mote.ScaleUniform = scale;
		mote.exactPosition = spawnSq.ToVector3Shifted();
		mote.exactPosition.y = Altitudes.AltitudeFor(AltitudeLayer.MetaOverlays);
	}
}
