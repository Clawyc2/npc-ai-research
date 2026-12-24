using System;
using System.Collections.Generic;
using UnityEngine;
using VerseBase;

namespace Verse;

public static class GenDraw
{
	public struct FillableBarRequest
	{
		public Vector3 center;

		public Vector2 size;

		public float fillPercent;

		public Material filledMat;

		public Material unfilledMat;

		public float margin;

		public IntRot rotation;

		public Vector2 preRotationOffset;
	}

	private const float TargetPulseFrequency = 8f;

	private const float LineWidth = 0.2f;

	private static readonly Material TargetSquareMatSingle = MaterialPool.MatFrom("UI/Overlays/TargetHighlight_Square", MatBases.Transparent);

	private static readonly Material LineMat = MaterialPool.MatFrom("UI/Overlays/ThingLine", MatBases.Transparent);

	private static List<IntVec3> ringDrawCells = new List<IntVec3>();

	private static bool maxRadiusMessaged = false;

	private static bool[,] fieldGrid = null;

	private static readonly Material AimPieMaterial = MaterialMaker.NewSolidColorMaterial(new Color(1f, 1f, 1f, 0.3f));

	private static Material CurTargetingMat
	{
		get
		{
			float num = (float)Math.Sin(Time.time * 8f);
			num *= 0.2f;
			num += 0.8f;
			Color color = new Color(1f, num, num);
			TargetSquareMatSingle.color = color;
			return TargetSquareMatSingle;
		}
	}

	public static void DrawNoBuildEdgeRegion()
	{
		float y = Altitudes.AltitudeFor(AltitudeLayer.MetaOverlays);
		IntVec3 size = Find.Map.Size;
		Vector3 vector = new Vector3(10f, y, 10f);
		Vector3 vector2 = new Vector3(10f, y, size.z - 10);
		Vector3 vector3 = new Vector3(size.x - 10, y, size.z - 10);
		Vector3 vector4 = new Vector3(size.x - 10, y, 10f);
		DrawLineBetween(vector, vector2);
		DrawLineBetween(vector2, vector3);
		DrawLineBetween(vector3, vector4);
		DrawLineBetween(vector4, vector);
	}

	public static void DrawLineBetween(Vector3 A, Vector3 B)
	{
		Vector3 pos = (A + B) / 2f;
		if (!(A == B))
		{
			float z = (A - B).MagnitudeHorizontal();
			Quaternion q = Quaternion.LookRotation(A - B);
			Vector3 s = new Vector3(0.2f, 1f, z);
			Matrix4x4 matrix = default(Matrix4x4);
			matrix.SetTRS(pos, q, s);
			Graphics.DrawMesh(MeshPool.plane10, matrix, LineMat, 0);
		}
	}

	public static void DrawTargetHighlight(TargetPack targ)
	{
		if (targ.Thing != null)
		{
			DrawTargetingHighlight_Thing(targ.Thing);
		}
		else
		{
			DrawTargetingHighlight_Square(targ.Loc);
		}
	}

	private static void DrawTargetingHighlight_Square(IntVec3 sq)
	{
		Vector3 position = sq.ToVector3ShiftedWithAltitude(AltitudeLayer.Waist);
		Graphics.DrawMesh(MeshPool.plane10, position, Quaternion.identity, CurTargetingMat, 0);
	}

	private static void DrawTargetingHighlight_Thing(Thing t)
	{
		Graphics.DrawMesh(MeshPool.plane10, t.TrueCenter() + Altitudes.AltIncVect, t.rotation.AsQuat, CurTargetingMat, 0);
	}

	public static void DrawTargetingHightlight_Explosion(IntVec3 Sq, float Radius)
	{
		DrawRadiusRing(Sq, Radius);
	}

	public static void DrawRadiusRing(IntVec3 center, float radius)
	{
		if (radius > GenRadial.MaxRadialPatternRadius)
		{
			if (!maxRadiusMessaged)
			{
				Log.Error("Cannot draw radius ring of radius " + radius + ": not enough squares in the precalculated list.");
				maxRadiusMessaged = true;
			}
			return;
		}
		ringDrawCells.Clear();
		int num = GenRadial.NumCellsInRadius(radius);
		for (int i = 0; i < num; i++)
		{
			ringDrawCells.Add(center + GenRadial.RadialPattern[i]);
		}
		DrawFieldEdges(ringDrawCells);
	}

	public static void DrawFieldEdges(List<IntVec3> squares)
	{
		DrawFieldEdges(squares, Color.white);
	}

	public static void DrawFieldEdges(List<IntVec3> squares, Color color)
	{
		MaterialRequest req = default(MaterialRequest);
		req.baseMat = MatBases.Transparent;
		req.color = color;
		req.BaseTexPath = "UI/Overlays/TargetHighlight_Side";
		Material material = MaterialPool.MatFrom(req);
		material.GetTexture("_MainTex").wrapMode = TextureWrapMode.Clamp;
		int x = Find.Map.Size.x;
		int z = Find.Map.Size.z;
		if (fieldGrid == null || fieldGrid.GetLength(0) != Find.Map.Size.x || fieldGrid.GetLength(1) != Find.Map.Size.z)
		{
			fieldGrid = new bool[x, z];
		}
		for (int i = 0; i < x; i++)
		{
			for (int j = 0; j < z; j++)
			{
				fieldGrid[i, j] = false;
			}
		}
		int count = squares.Count;
		for (int k = 0; k < count; k++)
		{
			if (squares[k].InBounds())
			{
				fieldGrid[squares[k].x, squares[k].z] = true;
			}
		}
		for (int l = 0; l < count; l++)
		{
			IntVec3 sq = squares[l];
			if (!sq.InBounds())
			{
				continue;
			}
			bool[] array = new bool[4]
			{
				sq.z < z - 1 && !fieldGrid[sq.x, sq.z + 1],
				sq.x < x - 1 && !fieldGrid[sq.x + 1, sq.z],
				sq.z > 0 && !fieldGrid[sq.x, sq.z - 1],
				sq.x > 0 && !fieldGrid[sq.x - 1, sq.z]
			};
			for (int m = 0; m < 4; m++)
			{
				if (array[m])
				{
					Graphics.DrawMesh(MeshPool.plane10, sq.ToVector3ShiftedWithAltitude(AltitudeLayer.MetaOverlays), new IntRot(m).AsQuat, material, 0);
				}
			}
		}
	}

	public static void DrawAimPie(Thing shooter, TargetPack target, int degreesWide, float offsetDist)
	{
		float facing = 0f;
		if (target.Loc != shooter.Position)
		{
			facing = ((target.Thing == null) ? (target.Loc - shooter.Position).AngleFlat : (target.Thing.DrawPos - shooter.Position.ToVector3Shifted()).AngleFlat());
		}
		DrawAimPieRaw(shooter.DrawPos + new Vector3(0f, offsetDist, 0f), facing, degreesWide);
	}

	public static void DrawAimPieRaw(Vector3 center, float facing, int degreesWide)
	{
		if (degreesWide > 0)
		{
			if (degreesWide > 360)
			{
				degreesWide = 360;
			}
			center += Quaternion.AngleAxis(facing, Vector3.up) * Vector3.forward * 0.8f;
			Graphics.DrawMesh(MeshPool.pies[degreesWide], center, Quaternion.AngleAxis(facing + (float)(degreesWide / 2) - 90f, Vector3.up), AimPieMaterial, 0);
		}
	}

	public static void DrawCooldownCircle(Vector3 center, float radius)
	{
		Vector3 s = new Vector3(radius, 1f, radius);
		Matrix4x4 matrix = default(Matrix4x4);
		matrix.SetTRS(center, Quaternion.identity, s);
		Graphics.DrawMesh(MeshPool.circle, matrix, AimPieMaterial, 0);
	}

	public static void DrawFillableBar(FillableBarRequest r)
	{
		Vector2 vector = r.preRotationOffset.RotatedBy(r.rotation.AsAngle);
		r.center += new Vector3(vector.x, 0f, vector.y);
		if (r.rotation == IntRot.south)
		{
			r.rotation = IntRot.north;
		}
		if (r.rotation == IntRot.west)
		{
			r.rotation = IntRot.east;
		}
		Vector3 s = new Vector3(r.size.x + r.margin, 1f, r.size.y + r.margin);
		Matrix4x4 matrix = default(Matrix4x4);
		matrix.SetTRS(r.center, r.rotation.AsQuat, s);
		Graphics.DrawMesh(MeshPool.plane10, matrix, r.unfilledMat, 0);
		if (r.fillPercent > 0.001f)
		{
			s = new Vector3(r.size.x * r.fillPercent, 1f, r.size.y);
			matrix = default(Matrix4x4);
			Vector3 pos = r.center + Vector3.up * 0.01f;
			if (!r.rotation.IsHorizontal)
			{
				pos.x -= r.size.x * 0.5f;
				pos.x += 0.5f * r.size.x * r.fillPercent;
			}
			else
			{
				pos.z -= r.size.x * 0.5f;
				pos.z += 0.5f * r.size.x * r.fillPercent;
			}
			matrix.SetTRS(pos, r.rotation.AsQuat, s);
			Graphics.DrawMesh(MeshPool.plane10, matrix, r.filledMat, 0);
		}
	}
}
