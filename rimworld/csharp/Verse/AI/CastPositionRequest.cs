namespace Verse.AI;

public struct CastPositionRequest
{
	public Pawn caster;

	public Thing target;

	public Verb verb;

	public float maxRangeFromMover;

	public float maxRangeFromTarget;

	public float maxRangeFromFlag;

	public IntVec3 defendHome;

	public bool wantCoverFromTarget;
}
