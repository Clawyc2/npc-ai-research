using UnityEngine;

namespace Verse;

public class CurvePoint
{
	public Vector2 loc;

	public float x
	{
		get
		{
			return loc.x;
		}
		set
		{
			loc.x = value;
		}
	}

	public float y
	{
		get
		{
			return loc.y;
		}
		set
		{
			loc.y = value;
		}
	}

	public CurvePoint()
	{
		loc = new Vector2(0f, 0f);
	}

	public CurvePoint(float x, float y)
	{
		loc = new Vector2(x, y);
	}

	public CurvePoint(Vector2 loc)
	{
		this.loc = loc;
	}

	public override string ToString()
	{
		return loc.ToStringTwoDigits();
	}

	public static implicit operator Vector2(CurvePoint pt)
	{
		return pt.loc;
	}
}
