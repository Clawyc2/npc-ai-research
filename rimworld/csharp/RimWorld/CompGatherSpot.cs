using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public class CompGatherSpot : ThingComp
{
	private bool active = true;

	private static readonly Texture2D ButtonIconActive = ContentFinder<Texture2D>.Get("UI/Commands/GatherSpotActive");

	public bool Active
	{
		get
		{
			return active;
		}
		set
		{
			if (value != active)
			{
				active = value;
				if (active)
				{
					GatherSpotLister.RegisterActivated(this);
				}
				else
				{
					GatherSpotLister.RegisterDeactivated(this);
				}
			}
		}
	}

	public override void CompExposeData()
	{
		Scribe_Values.LookValue(ref active, "active", defaultValue: false);
	}

	public override void CompSpawnSetup()
	{
		base.CompSpawnSetup();
		if (active)
		{
			GatherSpotLister.RegisterActivated(this);
		}
	}

	public override void CompDeSpawn()
	{
		base.CompDeSpawn();
		if (Active)
		{
			Active = false;
		}
	}

	public override IEnumerable<Command> CompGetCommands()
	{
		Command_Toggle com = new Command_Toggle
		{
			hotKey = KeyCode.F,
			defaultLabel = "CommandGatherSpotToggleLabel".Translate(),
			icon = ButtonIconActive,
			isActive = () => Active,
			toggleAction = delegate
			{
				Active = !Active;
			},
			groupKey = 61733
		};
		if (Active)
		{
			com.defaultDesc = "CommandGatherSpotToggleDescActive".Translate();
		}
		else
		{
			com.defaultDesc = "CommandGatherSpotToggleDescInactive".Translate();
		}
		yield return com;
	}
}
