using UnityEngine;

namespace Verse;

public class PawnTweener
{
	private const float SpringTightness = 0.09f;

	private Pawn pawn;

	private Vector3 springPos = new Vector3(0f, 0f, 0f);

	public Vector3 TweenedPos => springPos;

	public Vector3 TweenedPosRoot
	{
		get
		{
			if (pawn.Destroyed)
			{
				return pawn.Position.ToVector3Shifted();
			}
			float num = ((!pawn.pather.Moving) ? 0f : ((pawn.pather.BuildingBlockingNextPathCell() != null) ? 0f : ((pawn.pather.NextCellDoorToOpen() == null) ? (1f - (float)pawn.pather.ticksUntilMove / (float)pawn.pather.totalMoveDuration) : 0f)));
			if (pawn.stances.FullBodyBusy)
			{
				num = 0f;
			}
			return pawn.pather.nextCell.ToVector3Shifted() * num + pawn.Position.ToVector3Shifted() * (1f - num);
		}
	}

	public PawnTweener(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public void TweenerTick()
	{
		Vector3 vector = TweenedPosRoot - springPos;
		springPos += vector * 0.09f;
	}

	public void ResetToPosition()
	{
		springPos = TweenedPosRoot;
	}
}
