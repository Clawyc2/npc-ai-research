using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class PowerNetManager
{
	private static List<PowerNet> allNets = new List<PowerNet>();

	private static List<ThingWithComponents> newTransmitters = new List<ThingWithComponents>();

	private static List<ThingWithComponents> destroyedTransmitters = new List<ThingWithComponents>();

	private static List<ThingWithComponents> newConnectors = new List<ThingWithComponents>();

	private static List<ThingWithComponents> oldConnectors = new List<ThingWithComponents>();

	public static void Reinit()
	{
		allNets.Clear();
		newTransmitters.Clear();
		destroyedTransmitters.Clear();
		newConnectors.Clear();
		oldConnectors.Clear();
	}

	public static void Notify_TransmitterSpawned(ThingWithComponents newTransmitter)
	{
		newTransmitters.Add(newTransmitter);
		NotifyDrawersForWireUpdate(newTransmitter.Position);
	}

	public static void Notify_TransmitterDespawned(ThingWithComponents oldTransmitter)
	{
		destroyedTransmitters.Add(oldTransmitter);
		NotifyDrawersForWireUpdate(oldTransmitter.Position);
	}

	public static void Notify_ConnectorSpawned(ThingWithComponents newCon)
	{
		if (Scribe.mode == LoadSaveMode.Inactive)
		{
			newConnectors.Add(newCon);
		}
		NotifyDrawersForWireUpdate(newCon.Position);
	}

	public static void Notify_ConnectorDespawned(ThingWithComponents oldCon)
	{
		oldConnectors.Add(oldCon);
		NotifyDrawersForWireUpdate(oldCon.Position);
	}

	public static void NotifyDrawersForWireUpdate(IntVec3 root)
	{
		Find.MapDrawer.MapChanged(root, MapChangeType.Things);
	}

	public static void RegisterPowerNet(PowerNet newNet)
	{
		allNets.Add(newNet);
		PowerNetGrid.Notify_PowerNetCreated(newNet);
		PowerNetMaker.UpdateVisualLinkagesFor(newNet);
	}

	public static void DeletePowerNet(PowerNet oldNet)
	{
		allNets.Remove(oldNet);
		PowerNetGrid.Notify_PowerNetDeleted(oldNet);
	}

	public static void PowerNetsTick()
	{
		foreach (PowerNet allNet in allNets)
		{
			allNet.PowerNetTick();
		}
	}

	public static void UpdatePowerNetsAndConnections_First()
	{
		foreach (Building newTransmitter in newTransmitters)
		{
			foreach (IntVec3 item in GenAdj.AdjacentSquaresCardinal(newTransmitter))
			{
				if (item.InBounds())
				{
					PowerNet powerNet = PowerNetGrid.TransmittedPowerNetAt(item);
					if (powerNet != null)
					{
						DeletePowerNet(powerNet);
					}
				}
			}
		}
		foreach (Building destroyedTransmitter in destroyedTransmitters)
		{
			PowerNet powerNet2 = PowerNetGrid.TransmittedPowerNetAt(destroyedTransmitter.Position);
			if (powerNet2 != null)
			{
				DeletePowerNet(powerNet2);
			}
		}
		foreach (Building newTransmitter2 in newTransmitters)
		{
			if (PowerNetGrid.TransmittedPowerNetAt(newTransmitter2.Position) == null)
			{
				RegisterPowerNet(PowerNetMaker.NewPowerNetStartingFrom(newTransmitter2));
			}
		}
		foreach (Building destroyedTransmitter2 in destroyedTransmitters)
		{
			foreach (IntVec3 item2 in GenAdj.AdjacentSquaresCardinal(destroyedTransmitter2))
			{
				if (item2.InBounds() && PowerNetGrid.TransmittedPowerNetAt(item2) == null)
				{
					Building building3 = Find.BuildingGrid.BuildingAt(item2);
					if (building3 != null && building3.TransmitsPower)
					{
						RegisterPowerNet(PowerNetMaker.NewPowerNetStartingFrom(building3));
					}
				}
			}
		}
		foreach (Building newConnector in newConnectors)
		{
			PowerConnectionMaker.TryConnectToAnyPowerNet(newConnector.PowerComp);
		}
		foreach (Building oldConnector in oldConnectors)
		{
			PowerConnectionMaker.DisconnectFromPowerNet(oldConnector.PowerComp);
		}
		foreach (Building newTransmitter3 in newTransmitters)
		{
			PowerConnectionMaker.ConnectAllConnectorsToTransmitter(newTransmitter3.PowerComp);
		}
		foreach (Building destroyedTransmitter3 in destroyedTransmitters)
		{
			PowerConnectionMaker.DisconnectAllFromTransmitterAndReConnect(destroyedTransmitter3.PowerComp);
		}
		newTransmitters.Clear();
		destroyedTransmitters.Clear();
		newConnectors.Clear();
		oldConnectors.Clear();
		if (DebugDrawSettings.drawReportPower)
		{
			DrawDebugPowerNets();
		}
	}

	private static void DrawDebugPowerNets()
	{
		int num = 0;
		foreach (PowerNet allNet in allNets)
		{
			foreach (CompPower item in allNet.transmitters.Concat(allNet.connectors))
			{
				foreach (IntVec3 item2 in GenAdj.CellsOccupiedBy(item.parent))
				{
					DebugRender.RenderSquare(item2, num);
				}
			}
			num++;
		}
	}
}
