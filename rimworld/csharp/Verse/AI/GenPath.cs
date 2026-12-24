using RimWorld;

namespace Verse.AI;

public static class GenPath
{
	public static bool IsGoodWorkSpotFor(this IntVec3 sq, Pawn pawn)
	{
		return sq.IsUsableWorkSpotFor(pawn) && sq.Standable();
	}

	public static bool IsUsableWorkSpotFor(this IntVec3 sq, Pawn pawn)
	{
		return sq.Walkable() && !Find.PawnDestinationManager.DestinationIsReserved(sq, pawn) && !sq.IsBurning();
	}

	public static void ResolvePathMode(ref TargetPack dest, ref PathMode pathMode)
	{
		if (pathMode == PathMode.InteractionSquare)
		{
			if (!(dest.Thing is Building))
			{
				Log.Error("Trying to path to interaction square of non-building " + dest.Thing);
				pathMode = PathMode.Touch;
			}
			else
			{
				dest = ((Building)dest.Thing).InteractionCell;
				pathMode = PathMode.OnSquare;
			}
		}
		else if (pathMode == PathMode.ClosestTouch)
		{
			if (Find.PathGrid.PerceivedPathCostAt(dest.Loc) > 30 || !dest.Loc.Walkable())
			{
				pathMode = PathMode.Touch;
			}
			else
			{
				pathMode = PathMode.OnSquare;
			}
		}
	}

	private static PawnPath PathFromTo(Pawn pathingPawn, IntVec3 A, TargetPack B)
	{
		PathRequest pathRequest = new PathRequest();
		pathRequest.start = A;
		pathRequest.dest = B;
		pathRequest.pathParams = PathParameters.smart;
		pathRequest.pawn = pathingPawn;
		return PathFinder.FindPath(pathRequest);
	}
}
