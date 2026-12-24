using Verse;
using Verse.AI;

namespace RimWorld;

public class JobGiver_AITrashCloseBuildings : ThinkNode_JobGiver
{
	private const int SearchRadius = 5;

	public float searchRadius = 99999f;

	protected override Job TryGiveTerminalJob(Pawn pawn)
	{
		IntRect intRect = IntRect.CenteredOn(pawn.Position, 5);
		for (int i = 0; i < 50; i++)
		{
			IntVec3 randomCell = intRect.RandomCell;
			if (DebugDrawSettings.drawDestSearch)
			{
				Find.DebugDrawer.FlashCell(randomCell);
			}
			if (randomCell.InBounds())
			{
				Building building = randomCell.GetBuilding();
				if (building != null && BuildingTrashUtility.IsGoodTrashTargetFor(building, pawn) && GenSight.LineOfSight(pawn.Position, randomCell))
				{
					return BuildingTrashUtility.AttackJobOnFor(building, pawn);
				}
			}
		}
		return null;
	}
}
