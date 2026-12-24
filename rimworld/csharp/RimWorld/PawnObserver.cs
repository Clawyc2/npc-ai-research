using Verse;

namespace RimWorld;

public class PawnObserver
{
	private const int IntervalsBetweenObservations = 4;

	private const float SampleNumCells = 100f;

	private Pawn pawn;

	private int intervalsUntilObserve;

	public PawnObserver(Pawn pawn)
	{
		this.pawn = pawn;
		intervalsUntilObserve = Rand.Range(0, 4);
	}

	public void ObserverInterval()
	{
		intervalsUntilObserve--;
		if (intervalsUntilObserve <= 0)
		{
			ObserveSurroundingThings();
			intervalsUntilObserve = 4 + Rand.RangeInclusive(-1, 1);
		}
	}

	private void ObserveSurroundingThings()
	{
		ThingGrid thingGrid = Find.ThingGrid;
		Room room = RoomQuery.RoomAt(pawn.Position);
		for (int i = 0; (float)i < 100f; i++)
		{
			IntVec3 intVec = pawn.Position + GenRadial.RadialPattern[i];
			if (!intVec.InBounds() || RoomQuery.RoomAt(intVec) != room)
			{
				continue;
			}
			foreach (Thing item in thingGrid.ThingsAt(intVec))
			{
				if (item is ThoughtGiver thoughtGiver)
				{
					Thought thought = thoughtGiver.GiveObservedThought();
					if (thought != null)
					{
						pawn.psychology.thoughts.TryGainThought(thought);
					}
				}
			}
		}
	}
}
