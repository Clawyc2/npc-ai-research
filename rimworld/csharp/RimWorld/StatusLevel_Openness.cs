using Verse;

namespace RimWorld;

public class StatusLevel_Openness : StatusLevel
{
	private const float SampleNumCells = 100f;

	public override string Label => "Openness".Translate();

	public override int RateOfChange => 0;

	public EnvironmentOpenness CurOpenness
	{
		get
		{
			if (base.CurLevel <= 6f)
			{
				return EnvironmentOpenness.VeryCramped;
			}
			if (base.CurLevel <= 15f)
			{
				return EnvironmentOpenness.Cramped;
			}
			if (base.CurLevel > 26f)
			{
				return EnvironmentOpenness.Spacious;
			}
			return EnvironmentOpenness.Normal;
		}
	}

	public StatusLevel_Openness(Pawn pawn)
	{
		base.pawn = pawn;
	}

	public override TipSignal GetTooltip()
	{
		return null;
	}

	public override void StatusLevelInterval()
	{
		base.CurLevel = CurrentInstantOpenness();
	}

	public float CurrentInstantOpenness()
	{
		Room room = RoomQuery.RoomAt(pawn.Position);
		float num = 100f;
		IntVec3 position = pawn.Position;
		for (int i = 0; (float)i < 100f; i++)
		{
			IntVec3 intVec = position + GenRadial.RadialPattern[i];
			if (RoomQuery.RoomAt(intVec) != room)
			{
				num -= 1f;
			}
			else if (!intVec.Standable())
			{
				num -= 0.5f;
			}
			else if (!intVec.Walkable())
			{
				num -= 1f;
			}
		}
		return num * 1f;
	}
}
