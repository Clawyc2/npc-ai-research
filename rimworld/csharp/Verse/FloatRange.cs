using UnityEngine;

namespace Verse;

public struct FloatRange
{
	public float min;

	public float max;

	public static FloatRange zero => new FloatRange(0f, 0f);

	public static FloatRange one => new FloatRange(1f, 1f);

	public static FloatRange zeroOne => new FloatRange(0f, 1f);

	public float Average => (min + max) / 2f;

	public float RandomInRange => Rand.Range(min, max);

	public float TrueMin => Mathf.Min(min, max);

	public float TrueMax => Mathf.Max(min, max);

	public float Span => TrueMax - TrueMin;

	public FloatRange(float min, float max)
	{
		this.min = min;
		this.max = max;
	}

	public float LerpThroughRange(float lerpPct)
	{
		return (1f - lerpPct) * min + lerpPct * max;
	}

	public override string ToString()
	{
		return "FloatRange(" + min + "-" + max + ")";
	}

	public override int GetHashCode()
	{
		return (int)(min * 3975f + max * 12381272f);
	}

	public override bool Equals(object obj)
	{
		if (!(obj is FloatRange floatRange))
		{
			return false;
		}
		return floatRange.min == min && floatRange.max == max;
	}
}
