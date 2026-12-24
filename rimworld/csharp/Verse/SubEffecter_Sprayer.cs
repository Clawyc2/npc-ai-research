using UnityEngine;

namespace Verse;

public abstract class SubEffecter_Sprayer : SubEffecter
{
	public SubEffecter_Sprayer(SubEffecterDef def)
		: base(def)
	{
	}

	protected void MakeMote(Thing A, Thing B)
	{
		Vector3 vector = Vector3.zero;
		switch (def.spawnLocType)
		{
		case MoteSpawnLocType.OnSource:
			vector = A.Position.ToVector3Shifted();
			break;
		case MoteSpawnLocType.BetweenPositions:
			vector = A.DrawPos * def.positionLerpFactor + B.DrawPos * (1f - def.positionLerpFactor);
			break;
		case MoteSpawnLocType.RandomSquareOnTarget:
			vector = GenAdj.CellsOccupiedBy(B).RandomElement().ToVector3Shifted();
			break;
		case MoteSpawnLocType.BetweenTouchingSquares:
			vector = A.Position.ToVector3Shifted() + (B.Position - A.Position).ToVector3().normalized * 0.5f;
			break;
		}
		if (!vector.ShouldSpawnMotesAt())
		{
			return;
		}
		int randomInRange = def.burstCount.RandomInRange;
		for (int i = 0; i < randomInRange; i++)
		{
			Mote mote = (Mote)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Mote_" + def.texName));
			GenSpawn.Spawn(mote, vector.ToIntVec3());
			mote.ScaleUniform = def.startScale.RandomInRange;
			mote.exactPosition = vector + Gen.RandomHorizontalVector(def.positionRadius);
			mote.exactPosition.y = Altitudes.AltitudeFor(def.altitude);
			mote.exactRotationRate = def.rotationRate.RandomInRange;
			float angleFlat = (B.Position - A.Position).AngleFlat;
			mote.exactRotation = def.rotation.RandomInRange + angleFlat;
			if (mote is MoteThrown moteThrown)
			{
				moteThrown.airTicksLeft = def.airTicks.RandomInRange;
				moteThrown.exactMoveDirection = def.moveDirection.RandomInRange + angleFlat;
				moteThrown.exactVelocity = def.velocity.RandomInRange;
			}
		}
	}
}
