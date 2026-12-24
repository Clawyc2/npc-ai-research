namespace Verse;

public struct ShootLine
{
	public IntVec3 source;

	public IntVec3 dest;

	public ShootLine(IntVec3 source, IntVec3 dest)
	{
		this.source = source;
		this.dest = dest;
	}

	public void ChangeDestToMissWild()
	{
		if ((double)(dest - source).LengthHorizontal < 2.5)
		{
			IntVec3 intVec = IntVec3.FromVector3((dest - source).ToVector3().normalized * 2f);
			dest += intVec;
		}
		dest = dest.RandomAdjSquare8Way();
	}

	public override string ToString()
	{
		return string.Concat("(", source, "->", dest, ")");
	}
}
