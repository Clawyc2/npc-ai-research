using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public class CompPowerTrader : CompPower
{
	public Action powerStartedAction;

	public Action powerStoppedAction;

	public float powerOutput;

	private Sustainer sustainerPowered;

	private static readonly Texture2D ButtonIconDesirePower = ContentFinder<Texture2D>.Get("UI/Commands/DesirePower");

	private bool powerOnInt;

	private bool desirePowerOnInt = true;

	public float EnergyOutputPerTick => powerOutput * CompPower.WattsToWattDaysPerTick;

	public bool PowerOn
	{
		get
		{
			return powerOnInt;
		}
		set
		{
			if (powerOnInt == value)
			{
				return;
			}
			powerOnInt = value;
			if (powerOnInt)
			{
				if (!DesirePowerOn)
				{
					Log.Warning(string.Concat("Tried to power on ", parent, " which did not desire it."));
					return;
				}
				if (powerStartedAction != null)
				{
					powerStartedAction();
				}
				parent.BroadcastCompSignal("PowerTurnedOn");
				SoundDef soundDef = parent.def.CompDefFor<CompPowerTrader>().soundPowerOn;
				if (soundDef.NullOrUndefined())
				{
					soundDef = SoundDef.Named("PowerOnSmall");
				}
				soundDef.PlayOneShot(parent.Position);
				StartSustainerPoweredIfInactive();
			}
			else
			{
				if (powerStoppedAction != null)
				{
					powerStoppedAction();
				}
				parent.BroadcastCompSignal("PowerTurnedOff");
				SoundDef soundDef2 = parent.def.CompDefFor<CompPowerTrader>().soundPowerOff;
				if (soundDef2.NullOrUndefined())
				{
					soundDef2 = SoundDef.Named("PowerOffSmall");
				}
				soundDef2.PlayOneShot(parent.Position);
				EndSustainerPoweredIfActive();
			}
		}
	}

	public bool DesirePowerOn
	{
		get
		{
			return desirePowerOnInt;
		}
		set
		{
			if (desirePowerOnInt != value)
			{
				desirePowerOnInt = value;
				if (!desirePowerOnInt)
				{
					PowerOn = false;
				}
			}
		}
	}

	public string DebugString
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine(parent.Label + " CompPower:");
			stringBuilder.AppendLine("   PowerOn: " + PowerOn);
			stringBuilder.AppendLine("   energyProduction: " + powerOutput);
			return stringBuilder.ToString();
		}
	}

	public override void CompSpawnSetup()
	{
		base.CompSpawnSetup();
		powerOutput = -1f * parent.def.comps.First((CompProperties c) => typeof(CompPower).IsAssignableFrom(c.compClass)).basePowerConsumption;
	}

	public override void CompDeSpawn()
	{
		base.CompDeSpawn();
		EndSustainerPoweredIfActive();
	}

	public override void CompExposeData()
	{
		base.CompExposeData();
		Scribe_Values.LookValue(ref powerOnInt, "powerOn", defaultValue: false);
		Scribe_Values.LookValue(ref desirePowerOnInt, "desirePowerOn", defaultValue: false);
	}

	public override void CompDraw()
	{
		base.CompDraw();
		if (!DesirePowerOn)
		{
			OverlayDrawer.DrawOverlay(parent, OverlayTypes.PowerOff);
		}
		else if (!PowerOn)
		{
			OverlayDrawer.DrawOverlay(parent, OverlayTypes.NeedsPower);
		}
	}

	public override IEnumerable<Command> CompGetCommands()
	{
		foreach (Command item in base.CompGetCommands())
		{
			yield return item;
		}
		if (parent.Faction == Faction.OfColony)
		{
			yield return new Command_Toggle
			{
				hotKey = KeyCode.V,
				icon = ButtonIconDesirePower,
				defaultLabel = "CommandTogglePowerLabel".Translate(),
				defaultDesc = "CommandTogglePowerDesc".Translate(),
				isActive = () => DesirePowerOn,
				toggleAction = delegate
				{
					DesirePowerOn = !DesirePowerOn;
				},
				groupKey = 755232
			};
		}
	}

	public override string CompInspectString()
	{
		string text = ((!(powerOutput <= 0f)) ? ("PowerOutput".Translate() + ": " + powerOutput.ToString("#####0") + " W") : ("PowerNeeded".Translate() + ": " + (0f - powerOutput).ToString("#####0") + " W"));
		return text + "\n" + base.CompInspectString();
	}

	private void StartSustainerPoweredIfInactive()
	{
		if (!def.soundAmbientPowered.NullOrUndefined() && sustainerPowered == null)
		{
			SoundInfo info = SoundInfo.InWorld(parent);
			sustainerPowered = def.soundAmbientPowered.TrySpawnSustainer(info);
		}
	}

	private void EndSustainerPoweredIfActive()
	{
		if (sustainerPowered != null)
		{
			sustainerPowered.End();
			sustainerPowered = null;
		}
	}
}
