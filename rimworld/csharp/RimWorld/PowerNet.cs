using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class PowerNet
{
	private const int MaxRestartTryInterval = 200;

	private const int MinRestartTryInterval = 30;

	private const int ShutdownInterval = 20;

	private const float MinStoredEnergyToTurnOn = 5f;

	public bool hasPowerSource;

	public List<CompPower> connectors = new List<CompPower>();

	public List<CompPower> transmitters = new List<CompPower>();

	public List<CompPowerTrader> powerComps = new List<CompPowerTrader>();

	public List<CompPowerBattery> batteryComps = new List<CompPowerBattery>();

	private float debugLastCreatedEnergy;

	private float debugLastRawStoredEnergy;

	private float debugLastApparentStoredEnergy;

	private static List<CompPowerTrader> partsWantingPowerOn = new List<CompPowerTrader>();

	private static List<CompPowerTrader> potentialShutdownParts = new List<CompPowerTrader>();

	private List<CompPowerBattery> givingBats = new List<CompPowerBattery>();

	public PowerNet(IEnumerable<CompPower> newTransmitters)
	{
		foreach (CompPower newTransmitter in newTransmitters)
		{
			transmitters.Add(newTransmitter);
			newTransmitter.transNet = this;
			RegisterAllComponentsOf(newTransmitter.parent);
			if (newTransmitter.connectChildren == null)
			{
				continue;
			}
			foreach (CompPower connectChild in newTransmitter.connectChildren)
			{
				RegisterConnector(connectChild);
			}
		}
		hasPowerSource = false;
		foreach (CompPower transmitter in transmitters)
		{
			if (IsPowerSource(transmitter))
			{
				hasPowerSource = true;
				break;
			}
		}
	}

	private bool IsPowerSource(CompPower cp)
	{
		if (cp is CompPowerBattery)
		{
			return true;
		}
		if (cp is CompPowerTrader && cp.def.basePowerConsumption < 0f)
		{
			return true;
		}
		return false;
	}

	public void RegisterConnector(CompPower b)
	{
		connectors.Add(b);
		RegisterAllComponentsOf(b.parent);
	}

	public void DeregisterConnector(CompPower b)
	{
		connectors.Remove(b);
		DeregisterAllComponentsOf(b.parent);
	}

	private void RegisterAllComponentsOf(ThingWithComponents parentThing)
	{
		CompPowerTrader comp = parentThing.GetComp<CompPowerTrader>();
		if (comp != null)
		{
			powerComps.Add(comp);
		}
		CompPowerBattery comp2 = parentThing.GetComp<CompPowerBattery>();
		if (comp2 != null)
		{
			batteryComps.Add(comp2);
		}
	}

	private void DeregisterAllComponentsOf(ThingWithComponents parentThing)
	{
		CompPowerTrader comp = parentThing.GetComp<CompPowerTrader>();
		if (comp != null)
		{
			powerComps.Remove(comp);
		}
		CompPowerBattery comp2 = parentThing.GetComp<CompPowerBattery>();
		if (comp2 != null)
		{
			batteryComps.Remove(comp2);
		}
	}

	public float CurrentEnergyGainRate()
	{
		if (DebugSettings.unlimitedPower)
		{
			return 9999999f;
		}
		return powerComps.Where((CompPowerTrader c) => c.PowerOn).Sum((CompPowerTrader c) => c.EnergyOutputPerTick);
	}

	public float CurrentStoredEnergy()
	{
		return batteryComps.Sum((CompPowerBattery c) => c.StoredEnergy);
	}

	public void PowerNetTick()
	{
		float num = CurrentEnergyGainRate();
		float num2 = CurrentStoredEnergy();
		if (num2 + num >= -1E-07f && !Find.MapConditionManager.ConditionIsActive(MapConditionDefOf.SolarFlare))
		{
			float num3 = ((batteryComps.Count <= 0 || !(num2 >= 0.1f)) ? num2 : (num2 - 5f));
			if (Debug.isDebugBuild)
			{
				debugLastApparentStoredEnergy = num3;
				debugLastCreatedEnergy = num;
				debugLastRawStoredEnergy = num2;
			}
			if (num3 + num >= 0f)
			{
				for (int i = 0; i < powerComps.Count; i++)
				{
					if (!powerComps[i].PowerOn && powerComps[i].DesirePowerOn)
					{
						partsWantingPowerOn.Add(powerComps[i]);
					}
				}
				if (partsWantingPowerOn.Count > 0)
				{
					int num4 = 200 / partsWantingPowerOn.Count;
					if (num4 < 30)
					{
						num4 = 30;
					}
					if (Find.TickManager.tickCount % num4 == 0)
					{
						CompPowerTrader compPowerTrader = partsWantingPowerOn.RandomListElement();
						if (num + num2 >= 0f - (compPowerTrader.EnergyOutputPerTick + 1E-07f))
						{
							compPowerTrader.PowerOn = true;
							num += compPowerTrader.EnergyOutputPerTick;
						}
					}
				}
				partsWantingPowerOn.Clear();
			}
			ChangeStoredEnergy(num);
		}
		else
		{
			if (Find.TickManager.tickCount % 20 != 0)
			{
				return;
			}
			for (int j = 0; j < powerComps.Count; j++)
			{
				if (powerComps[j].PowerOn && powerComps[j].EnergyOutputPerTick < 0f)
				{
					potentialShutdownParts.Add(powerComps[j]);
				}
			}
			if (potentialShutdownParts.Count > 0)
			{
				potentialShutdownParts.RandomListElement().PowerOn = false;
			}
			potentialShutdownParts.Clear();
		}
	}

	private void ChangeStoredEnergy(float extra)
	{
		if (extra > 0f)
		{
			float val = extra / (float)batteryComps.Count;
			{
				foreach (CompPowerBattery item in batteryComps.InRandomOrder())
				{
					float num = Math.Min(val, item.AmountCanAccept);
					item.AddEnergy(num);
					extra -= num;
					if (extra < 0.01f)
					{
						break;
					}
				}
				return;
			}
		}
		float num2 = 0f - extra;
		givingBats.Clear();
		for (int i = 0; i < batteryComps.Count; i++)
		{
			if (batteryComps[i].StoredEnergy > 1E-07f)
			{
				givingBats.Add(batteryComps[i]);
			}
		}
		float a = num2 / (float)givingBats.Count;
		int num3 = 0;
		while (num2 > 1E-07f)
		{
			for (int j = 0; j < givingBats.Count; j++)
			{
				float num4 = Mathf.Min(a, givingBats[j].StoredEnergy);
				givingBats[j].DrawPower(num4);
				num2 -= num4;
				if (num2 < 1E-07f)
				{
					return;
				}
			}
			num3++;
			if (num3 > 10)
			{
				break;
			}
		}
		if (num2 > 1E-07f)
		{
			Log.Warning("Drew energy from a PowerNet that didn't have it.");
		}
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("POWERNET:");
		stringBuilder.AppendLine("  Created energy: " + debugLastCreatedEnergy);
		stringBuilder.AppendLine("  Raw stored energy: " + debugLastRawStoredEnergy);
		stringBuilder.AppendLine("  Apparent stored energy: " + debugLastApparentStoredEnergy);
		stringBuilder.AppendLine("  Transmitters: ");
		foreach (CompPower transmitter in transmitters)
		{
			stringBuilder.AppendLine("      " + transmitter.parent);
		}
		stringBuilder.AppendLine("  Connectors: ");
		foreach (CompPower connector in connectors)
		{
			stringBuilder.AppendLine("      " + connector.parent);
		}
		return stringBuilder.ToString();
	}
}
