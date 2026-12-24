using System.Collections.Generic;
using Verse;

namespace RimWorld;

public static class PowerConnectionMaker
{
	private const float ConnectRadius = 5.9f;

	private static readonly int ConnectSearchNumCells;

	static PowerConnectionMaker()
	{
		ConnectSearchNumCells = GenRadial.NumCellsInRadius(5.9f);
	}

	public static void ConnectAllConnectorsToTransmitter(CompPower newTransmitter)
	{
		foreach (CompPower item in PotentialConnectorsForTransmitter(newTransmitter))
		{
			if (item.connectParent == null)
			{
				item.ConnectToTransmitter(newTransmitter);
			}
		}
	}

	private static IEnumerable<CompPower> PotentialConnectorsForTransmitter(CompPower b)
	{
		for (int i = 0; i < ConnectSearchNumCells; i++)
		{
			IntVec3 c = b.parent.Position + GenRadial.RadialPattern[i];
			List<Thing> thingList = Find.ThingGrid.ThingsListAt(c);
			for (int j = 0; j < thingList.Count; j++)
			{
				if (thingList[j].def.ConnectToPower)
				{
					yield return ((Building)thingList[j]).PowerComp;
				}
			}
		}
	}

	public static void DisconnectAllFromTransmitterAndReConnect(CompPower deadPc)
	{
		if (deadPc.connectChildren == null)
		{
			return;
		}
		foreach (CompPower connectChild in deadPc.connectChildren)
		{
			connectChild.connectParent = null;
			if (connectChild is CompPowerTrader compPowerTrader)
			{
				compPowerTrader.PowerOn = false;
			}
			TryConnectToAnyPowerNet(connectChild);
		}
	}

	public static void TryConnectToAnyPowerNet(CompPower pc, List<PowerNet> disallowedNets = null)
	{
		if (pc.connectParent == null)
		{
			CompPower compPower = BestTransmitterForConnector(pc.parent.Position, disallowedNets);
			if (compPower != null)
			{
				pc.ConnectToTransmitter(compPower);
			}
			else
			{
				pc.connectParent = null;
			}
		}
	}

	public static void DisconnectFromPowerNet(CompPower pc)
	{
		if (pc.connectParent == null)
		{
			return;
		}
		if (pc.PowerNet != null)
		{
			pc.PowerNet.DeregisterConnector(pc);
		}
		if (pc.connectParent.connectChildren != null)
		{
			pc.connectParent.connectChildren.Remove(pc);
			if (pc.connectParent.connectChildren.Count == 0)
			{
				pc.connectParent.connectChildren = null;
			}
		}
	}

	public static CompPower BestTransmitterForConnector(IntVec3 connectorLoc, List<PowerNet> disallowedNets = null)
	{
		for (int i = 0; i < ConnectSearchNumCells; i++)
		{
			IntVec3 intVec = connectorLoc + GenRadial.RadialPattern[i];
			if (!intVec.InBounds())
			{
				continue;
			}
			Building building = Find.BuildingGrid.BuildingAt(intVec);
			if (building != null && !building.Destroyed)
			{
				CompPower powerComp = building.PowerComp;
				if (powerComp != null && powerComp.def.transmitsPower && (disallowedNets == null || !disallowedNets.Contains(powerComp.transNet)))
				{
					return powerComp;
				}
			}
		}
		return null;
	}
}
