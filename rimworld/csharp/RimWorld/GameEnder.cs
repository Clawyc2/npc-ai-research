using Verse;
using Verse.AI;

namespace RimWorld;

public class GameEnder : Saveable
{
	private const int GameEndCountdownDuration = 400;

	public bool gameEnding;

	private int ticksToGameOver = -1;

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref gameEnding, "gameEnding", defaultValue: false);
		Scribe_Values.LookValue(ref ticksToGameOver, "ticksToGameOver", -1);
	}

	public void CheckGameOver()
	{
		if (Find.TickManager.tickCount < 300 || gameEnding)
		{
			return;
		}
		foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
		{
			if (!freeColonist.Destroyed && freeColonist.MindState.Sanity == SanityState.Normal)
			{
				return;
			}
		}
		gameEnding = true;
		ticksToGameOver = 400;
	}

	public void GameEndTick()
	{
		if (gameEnding)
		{
			ticksToGameOver--;
			if (ticksToGameOver == 0)
			{
				GenGameEnd.EndGameWithMessage("GameOverEveryoneDead".Translate());
			}
		}
	}
}
