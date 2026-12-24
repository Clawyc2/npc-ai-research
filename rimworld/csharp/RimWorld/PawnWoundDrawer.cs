using System.Collections.Generic;
using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld;

public class PawnWoundDrawer
{
	private class Wound
	{
		private Dictionary<IntRot, Vector2> locsPerSide = new Dictionary<IntRot, Vector2>();

		private Material mat;

		private Quaternion quat;

		private static readonly Vector2 WoundSpan = new Vector2(0.18f, 0.3f);

		public Wound(Pawn pawn)
		{
			if (pawn.RaceProps.mechanoid)
			{
				mat = WoundOverlays_Mech.RandomListElement();
			}
			else
			{
				mat = WoundOverlays_Flesh.RandomListElement();
			}
			quat = Quaternion.AngleAxis(Rand.Range(0, 360), Vector3.up);
			for (int i = 0; i < 4; i++)
			{
				locsPerSide.Add(new IntRot(i), new Vector2(Rand.Value, Rand.Value));
			}
		}

		public void DrawWound(Vector3 bodyLoc, Quaternion bodyQuat, IntRot bodyRot)
		{
			Vector3 vector = bodyLoc + Altitudes.AltIncVect;
			Vector2 vector2 = locsPerSide[bodyRot];
			Vector3 vector3 = vector;
			float num = vector2.x - 0.5f;
			Vector2 woundSpan = WoundSpan;
			float x = num * woundSpan.x;
			float num2 = vector2.y - 0.5f;
			Vector2 woundSpan2 = WoundSpan;
			vector = vector3 + new Vector3(x, 0f, num2 * woundSpan2.y);
			vector.z -= 0.3f;
			Graphics.DrawMesh(MeshPool.plane03, vector, quat, mat, 0);
		}
	}

	protected Pawn pawn;

	private List<Wound> wounds = new List<Wound>();

	private static List<Material> WoundOverlays_Flesh;

	private static List<Material> WoundOverlays_Mech;

	private static float DamagePerWound = 15f;

	public PawnWoundDrawer(Pawn pawn)
	{
		this.pawn = pawn;
		if (WoundOverlays_Flesh == null)
		{
			WoundOverlays_Flesh = new List<Material>();
			WoundOverlays_Flesh.Add(MaterialPool.MatFrom("Things/Pawn/Wounds/WoundFleshA"));
			WoundOverlays_Flesh.Add(MaterialPool.MatFrom("Things/Pawn/Wounds/WoundFleshB"));
			WoundOverlays_Flesh.Add(MaterialPool.MatFrom("Things/Pawn/Wounds/WoundFleshC"));
		}
		if (WoundOverlays_Mech == null)
		{
			WoundOverlays_Mech = new List<Material>();
			WoundOverlays_Mech.Add(MaterialPool.MatFrom("Things/Pawn/Wounds/WoundMechA"));
			WoundOverlays_Mech.Add(MaterialPool.MatFrom("Things/Pawn/Wounds/WoundMechB"));
			WoundOverlays_Mech.Add(MaterialPool.MatFrom("Things/Pawn/Wounds/WoundMechC"));
		}
	}

	public void RenderOverBody(Vector3 bodyLoc, Mesh bodyMesh, Quaternion quat)
	{
		int num = Mathf.RoundToInt((float)(pawn.healthTracker.MaxHealth - pawn.health) / DamagePerWound);
		if (num < 0)
		{
			num = 0;
		}
		while (wounds.Count < num)
		{
			wounds.Add(new Wound(pawn));
		}
		while (wounds.Count > num)
		{
			wounds.Remove(wounds.RandomListElement());
		}
		for (int i = 0; i < wounds.Count; i++)
		{
			wounds[i].DrawWound(bodyLoc, quat, pawn.rotation);
		}
	}
}
