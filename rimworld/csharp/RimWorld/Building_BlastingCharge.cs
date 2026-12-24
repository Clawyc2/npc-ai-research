using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Building_BlastingCharge : Building
{
	public override IEnumerable<Command> GetCommands()
	{
		Command_Action com = new Command_Action
		{
			icon = ContentFinder<Texture2D>.Get("UI/Commands/Detonate"),
			defaultDesc = "CommandDetonateDesc".Translate(),
			hotKey = KeyCode.V,
			action = Command_Detonate
		};
		if (GetComp<CompExplosive>().wickStarted)
		{
			com.Disable();
		}
		com.defaultLabel = "CommandDetonateLabel".Translate();
		com.groupKey = 78722;
		yield return com;
	}

	private void Command_Detonate()
	{
		GetComp<CompExplosive>().StartWick();
	}
}
