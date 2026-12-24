using System;
using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public static class Gen
{
	public const float BigEpsilon = 1E-07f;

	public static int[,] EightWayRoundPattern;

	public static float[] SquareRootsByTenths;

	static Gen()
	{
		EightWayRoundPattern = new int[8, 2]
		{
			{ 0, -1 },
			{ 0, 1 },
			{ 1, 0 },
			{ -1, 0 },
			{ 1, -1 },
			{ 1, 1 },
			{ -1, 1 },
			{ -1, -1 }
		};
		SquareRootsByTenths = new float[25000];
		SetupSquareRootLookupTable();
	}

	private static void SetupSquareRootLookupTable()
	{
		for (int i = 0; i < SquareRootsByTenths.Length; i++)
		{
			SquareRootsByTenths[i] = (float)Math.Sqrt((float)i * 0.1f);
		}
	}

	public static Vector3 TrueCenter(this Thing t)
	{
		return TrueCenter(t.Position, t.rotation, t.def.size, t.def.altitude);
	}

	public static Vector3 TrueCenter(IntVec3 loc, IntRot rotation, IntVec2 thingSize, float altitude)
	{
		Vector3 result = loc.ToVector3ShiftedWithAltitude(altitude);
		if (thingSize.x != 1 || thingSize.z != 1)
		{
			if (rotation.IsHorizontal)
			{
				int x = thingSize.x;
				thingSize.x = thingSize.z;
				thingSize.z = x;
			}
			switch (rotation.AsInt)
			{
			case 0:
				if (thingSize.x % 2 == 0)
				{
					result.x += 0.5f;
				}
				if (thingSize.z % 2 == 0)
				{
					result.z += 0.5f;
				}
				break;
			case 1:
				if (thingSize.x % 2 == 0)
				{
					result.x += 0.5f;
				}
				if (thingSize.z % 2 == 0)
				{
					result.z -= 0.5f;
				}
				break;
			case 2:
				if (thingSize.x % 2 == 0)
				{
					result.x -= 0.5f;
				}
				if (thingSize.z % 2 == 0)
				{
					result.z -= 0.5f;
				}
				break;
			case 3:
				if (thingSize.x % 2 == 0)
				{
					result.x -= 0.5f;
				}
				if (thingSize.z % 2 == 0)
				{
					result.z += 0.5f;
				}
				break;
			}
		}
		return result;
	}

	public static bool WithinBoxRadius(IntVec3 A, IntVec3 B, float BoxRad)
	{
		int num = A.x - B.x;
		int num2 = A.z - B.z;
		if ((float)num > BoxRad || (float)num < 0f - BoxRad || (float)num2 > BoxRad || (float)num2 < 0f - BoxRad)
		{
			return false;
		}
		return true;
	}

	public static IntVec3 NeighborAtAngle(float angle)
	{
		if (angle < 0f || angle > 360f)
		{
			Log.Error("Angle out of range: + " + angle);
		}
		if (angle < 22.5f || angle > 337.5f)
		{
			return GenAdj.AdjacentSquaresAround[0];
		}
		return GenAdj.AdjacentSquaresAround[(int)Math.Floor((angle - 22.5f) / 45f) + 1];
	}

	public static float AngleReversed(float angle)
	{
		if (angle < 0f || angle > 360f)
		{
			Log.Error("Angle out of range: + " + angle);
		}
		angle += 180f;
		if (angle > 360f)
		{
			angle -= 360f;
		}
		return angle;
	}

	public static Vector3 RandomHorizontalVector(float max)
	{
		return new Vector3(Rand.Range(0f - max, max), 0f, Rand.Range(0f - max, max));
	}

	public static int GetBitCountOf(long lValue)
	{
		int num = 0;
		while (lValue != 0L)
		{
			lValue &= lValue - 1;
			num++;
		}
		return num;
	}

	public static int RandomRoundToInt(float f)
	{
		int num = Mathf.FloorToInt(f);
		if (Rand.Value < f % 1f)
		{
			num++;
		}
		return num;
	}

	public static IEnumerable<T> GetAllSelectedItems<T>(this Enum value)
	{
		int valueAsInt = Convert.ToInt32(value);
		foreach (object item in Enum.GetValues(typeof(T)))
		{
			int itemAsInt = Convert.ToInt32(item);
			if (itemAsInt == (valueAsInt & itemAsInt))
			{
				yield return (T)item;
			}
		}
	}

	public static IEnumerable<T> YieldSingle<T>(T val)
	{
		yield return val;
	}

	public static Vector3 ScreenToWorldPoint(Vector2 screenLoc)
	{
		Ray ray = Find.CameraMap.camera.ScreenPointToRay(screenLoc);
		Vector3 result = new Vector3(ray.origin.x, 0f, ray.origin.z);
		return result;
	}

	public static Vector3 InvertedWorldToScreen(Vector3 worldLoc)
	{
		return Find.CameraMap.InvertedWorldToScreenPoint(worldLoc);
	}

	public static Vector3 MouseWorldPosVector3()
	{
		return ScreenToWorldPoint(Input.mousePosition);
	}

	public static IntVec3 MouseWorldCell()
	{
		return ScreenToWorldPoint(Input.mousePosition).ToIntVec3();
	}

	public static Vector2 RotatedBy(this Vector2 v, float angle)
	{
		Vector3 vector = new Vector3(v.x, 0f, v.y);
		vector = Quaternion.AngleAxis(angle, Vector3.up) * vector;
		return new Vector2(vector.x, vector.z);
	}

	public static Vector3 RotatedBy(this Vector3 v3, float angle)
	{
		return Quaternion.AngleAxis(angle, Vector3.up) * v3;
	}

	public static IntVec3 RotatedBy(this IntVec3 orig, IntRot rot)
	{
		return rot.AsInt switch
		{
			0 => orig, 
			1 => new IntVec3(orig.z, orig.y, -orig.x), 
			2 => new IntVec3(-orig.x, orig.y, -orig.z), 
			3 => new IntVec3(-orig.z, orig.y, orig.x), 
			_ => orig, 
		};
	}

	public static int ManhattanDistanceFlat(IntVec3 A, IntVec3 B)
	{
		return Math.Abs(A.x - B.x) + Math.Abs(A.z - B.z);
	}

	public static float AngleFlat(this Vector3 v)
	{
		if (v.x == 0f && v.z == 0f)
		{
			return 0f;
		}
		return Quaternion.LookRotation(v).eulerAngles.y;
	}

	public static Quaternion ToQuat(this float Ang)
	{
		return Quaternion.AngleAxis(Ang, Vector3.up);
	}

	public static int Clamp(int value, int min, int max)
	{
		return (value < min) ? min : ((value <= max) ? value : max);
	}
}
