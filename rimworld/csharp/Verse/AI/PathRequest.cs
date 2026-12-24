namespace Verse.AI;

public class PathRequest
{
	public Pawn pawn;

	public IntVec3 start;

	public TargetPack dest;

	public PathingParameters pathParams;

	public PathMode pathMode = PathMode.OnSquare;

	public bool Valid => pawn != null && start.IsValid && dest.Valid;

	public override string ToString()
	{
		return string.Concat(start, " to ", dest);
	}
}
