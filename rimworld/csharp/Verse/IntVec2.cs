using System;
using UnityEngine;

namespace Verse;

public struct IntVec2
{
	public int x;

	public int z;

	public bool IsInvalid => x < -500;

	public bool IsValid => x >= -500;

	public static IntVec2 zero => new IntVec2(0, 0);

	public static IntVec2 one => new IntVec2(1, 1);

	public static IntVec2 north => new IntVec2(0, 1);

	public static IntVec2 east => new IntVec2(1, 0);

	public static IntVec2 south => new IntVec2(0, -1);

	public static IntVec2 west => new IntVec2(-1, 0);

	public static IntVec2 Invalid => new IntVec2(-1000, -1000);

	public IntVec3 ToIntVec3 => new IntVec3(x, 0, z);

	public IntVec2(int newX, int newZ)
	{
		x = newX;
		z = newZ;
	}

	public IntVec2(Vector2 v2)
	{
		x = (int)v2.x;
		z = (int)v2.y;
	}

	public Vector2 ToVector2()
	{
		return new Vector2(x, z);
	}

	public Vector3 ToVector3()
	{
		return new Vector3(x, 0f, z);
	}

	public override string ToString()
	{
		return "(" + x + ", " + z + ")";
	}

	public string ToStringCross()
	{
		return x + " x " + z;
	}

	public static IntVec2 FromString(string str)
	{
		str = str.TrimStart('(');
		str = str.TrimEnd(')');
		string[] array = str.Split(',');
		int newX = Convert.ToInt32(array[0]);
		int newZ = Convert.ToInt32(array[1]);
		return new IntVec2(newX, newZ);
	}

	public override bool Equals(object o)
	{
		try
		{
			return this == (IntVec2)o;
		}
		catch
		{
			return false;
		}
	}

	public override int GetHashCode()
	{
		return x + z * 500;
	}

	public static IntVec2 operator +(IntVec2 a, IntVec2 b)
	{
		return new IntVec2(a.x + b.x, a.z + b.z);
	}

	public static IntVec2 operator -(IntVec2 a, IntVec2 b)
	{
		return new IntVec2(a.x - b.x, a.z - b.z);
	}

	public static IntVec2 operator *(IntVec2 a, int b)
	{
		return new IntVec2(a.x * b, a.z * b);
	}

	public static IntVec2 operator /(IntVec2 a, int b)
	{
		return new IntVec2(a.x / b, a.z / b);
	}

	public static bool operator ==(IntVec2 a, IntVec2 b)
	{
		if (a.x == b.x && a.z == b.z)
		{
			return true;
		}
		return false;
	}

	public static bool operator !=(IntVec2 a, IntVec2 b)
	{
		if (a.x != b.x || a.z != b.z)
		{
			return true;
		}
		return false;
	}
}
