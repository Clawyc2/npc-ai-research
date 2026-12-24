using System;
using System.Collections.Generic;
using UnityEngine;
using Verse.Sound;
using VerseBase;

namespace Verse;

public class Equipment : ThingWithComponents
{
	public Verb verb;

	public IEnumerable<Verb> AllVerbs
	{
		get
		{
			yield return verb;
		}
	}

	public void InitVerb()
	{
		if (verb == null)
		{
			verb = (Verb)Activator.CreateInstance(def.verb.verbClass);
			verb.equipment = this;
			verb.verbProps = def.verb;
		}
	}

	public void TakenAndEquippedBy(Pawn p)
	{
		p.equipment.MakeRoomFor(this);
		p.equipment.AddEquipment(this);
		def.soundInteract.PlayOneShot(p.Position);
		DeSpawn();
	}

	public override void DrawAt(Vector3 drawLoc)
	{
		float angle = -40f + (float)(thingIDNumber * 542) % 80f;
		Graphics.DrawMesh(DrawMesh, drawLoc, Quaternion.AngleAxis(angle, Vector3.up), DrawMat(rotation), 0);
	}

	public void DrawAiming(Vector3 drawLoc, float aimAngle)
	{
		Mesh mesh = null;
		float num = aimAngle - 90f;
		if (aimAngle > 20f && aimAngle < 160f)
		{
			mesh = MeshPool.plane10;
		}
		else if (aimAngle > 200f && aimAngle < 340f)
		{
			mesh = MeshPool.plane10Flip;
			num -= 180f;
		}
		else
		{
			mesh = MeshPool.plane10;
		}
		num %= 360f;
		Graphics.DrawMesh(mesh, drawLoc, Quaternion.AngleAxis(num, Vector3.up), DrawMat(rotation), 0);
	}
}
