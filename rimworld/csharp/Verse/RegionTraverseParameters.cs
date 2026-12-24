using System;

namespace Verse;

public struct RegionTraverseParameters
{
	public Pawn pawn;

	public TraverseMode mode;

	public bool canBash;

	public static RegionTraverseParameters For(Pawn pawn, bool canBash = true)
	{
		RegionTraverseParameters result = default(RegionTraverseParameters);
		result.pawn = pawn;
		result.mode = TraverseMode.ByPawn;
		result.canBash = canBash;
		return result;
	}

	public static RegionTraverseParameters For(TraverseMode doorMode)
	{
		RegionTraverseParameters result = default(RegionTraverseParameters);
		result.pawn = null;
		result.mode = doorMode;
		result.canBash = false;
		return result;
	}

	public void Validate()
	{
		if (mode == TraverseMode.ByPawn && pawn == null)
		{
			Log.Error("Invalid region traverse parameters: IfPawnAllowed but traverser = null.");
		}
	}

	public override string ToString()
	{
		if (mode == TraverseMode.ByPawn)
		{
			return string.Concat("RegionTraverseFor(", pawn, ")");
		}
		return string.Concat("RegionTraverseFor(", mode, ")");
	}

	public static implicit operator RegionTraverseParameters(TraverseMode m)
	{
		if (m == TraverseMode.ByPawn)
		{
			throw new InvalidOperationException("Cannot implicitly convert TraverseMode.ByPawn to RegionTraverseParameters.");
		}
		return For(m);
	}

	public static implicit operator RegionTraverseParameters(Pawn p)
	{
		if (p == null)
		{
			throw new InvalidOperationException("Cannot implicitly convert null to RegionTraverseParameters.");
		}
		return For(p);
	}
}
