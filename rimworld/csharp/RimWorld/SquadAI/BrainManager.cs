using System.Collections.Generic;
using Verse;

namespace RimWorld.SquadAI;

public class BrainManager : Saveable
{
	public List<Brain> allSquadBrains = new List<Brain>();

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref allSquadBrains, "allSquadBrains", LookMode.Deep);
	}

	public void SquadBrainManagerTick()
	{
		for (int i = 0; i < allSquadBrains.Count; i++)
		{
			allSquadBrains[i].SquadBrainTick();
		}
	}

	public void SquadBrainManagerUpdate()
	{
		for (int i = 0; i < allSquadBrains.Count; i++)
		{
			allSquadBrains[i].BrainUpdate();
		}
	}

	public void SquadBrainManagerOnGUI()
	{
		for (int i = 0; i < allSquadBrains.Count; i++)
		{
			allSquadBrains[i].BrainOnGUI();
		}
	}

	public void AddSquadBrain(Brain newBrain)
	{
		allSquadBrains.Add(newBrain);
	}

	public void RemoveSquadBrain(Brain oldBrain)
	{
		oldBrain.Cleanup();
		allSquadBrains.Remove(oldBrain);
	}

	public Brain SquadBrainFor(Pawn p)
	{
		for (int i = 0; i < allSquadBrains.Count; i++)
		{
			Brain brain = allSquadBrains[i];
			for (int j = 0; j < brain.ownedPawns.Count; j++)
			{
				if (brain.ownedPawns[j] == p)
				{
					return brain;
				}
			}
		}
		return null;
	}
}
