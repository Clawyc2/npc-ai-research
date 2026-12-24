using System.Collections.Generic;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public abstract class CompPower : ThingComp
{
	public PowerNet transNet;

	public CompPower connectParent;

	public List<CompPower> connectChildren;

	private static List<PowerNet> recentlyConnectedNets = new List<PowerNet>();

	private static CompPower lastManualReconnector = null;

	public static readonly float WattsToWattDaysPerTick = 4.6296296E-05f;

	public PowerNet PowerNet
	{
		get
		{
			if (transNet != null)
			{
				return transNet;
			}
			if (connectParent != null)
			{
				return connectParent.transNet;
			}
			return null;
		}
	}

	public override void CompExposeData()
	{
		Thing refee = null;
		if (Scribe.mode == LoadSaveMode.Saving && connectParent != null)
		{
			refee = connectParent.parent;
		}
		Scribe_References.LookReference(ref refee, "parentThing");
		if (refee != null)
		{
			connectParent = ((ThingWithComponents)refee).GetComp<CompPower>();
		}
		if (Scribe.mode == LoadSaveMode.PostLoadInit && connectParent != null)
		{
			ConnectToTransmitter(connectParent);
		}
	}

	public override void CompSpawnSetup()
	{
		base.CompSpawnSetup();
		if (def.transmitsPower || parent.def.ConnectToPower)
		{
			Find.MapDrawer.MapChanged(parent.Position, MapChangeType.PowerGrid, regenAdjacentSquares: true, regenAdjacentSections: false);
			if (def.transmitsPower)
			{
				PowerNetManager.Notify_TransmitterSpawned(parent);
			}
			if (parent.def.ConnectToPower)
			{
				PowerNetManager.Notify_ConnectorSpawned(parent);
			}
		}
	}

	public override void CompDestroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.CompDestroy(mode);
		if (def.transmitsPower || parent.def.ConnectToPower)
		{
			if (def.transmitsPower)
			{
				PowerNetManager.Notify_TransmitterDespawned(parent);
			}
			if (parent.def.ConnectToPower)
			{
				PowerNetManager.Notify_ConnectorDespawned(parent);
			}
			Find.MapDrawer.MapChanged(parent.Position, MapChangeType.PowerGrid, regenAdjacentSquares: true, regenAdjacentSections: false);
		}
	}

	public override void CompPrintOnto(SectionLayer layer)
	{
		base.CompPrintOnto(layer);
		if (connectParent != null)
		{
			PowerNetGraphics.PrintWirePieceConnecting(layer, parent, connectParent.parent, forPowerOverlay: false);
		}
	}

	public override void CompPrintForPowerGrid(SectionLayer layer)
	{
		if (def.transmitsPower)
		{
			foreach (IntVec3 item in GenAdj.CellsOccupiedBy(parent))
			{
				LinkDrawers.transmitterOverlay.PrintOnto(layer, parent, item);
			}
		}
		if (parent.def.ConnectToPower)
		{
			PowerNetGraphics.PrintOverlayConnectorBaseFor(layer, parent);
		}
		if (connectParent != null)
		{
			PowerNetGraphics.PrintWirePieceConnecting(layer, parent, connectParent.parent, forPowerOverlay: true);
		}
	}

	public override IEnumerable<Command> CompGetCommands()
	{
		foreach (Command item in base.CompGetCommands())
		{
			yield return item;
		}
		if (connectParent != null && parent.Faction == Faction.OfColony)
		{
			yield return new Command_Action
			{
				action = delegate
				{
					SoundDef.Named("TickTiny").PlayOneShotOnCamera();
					TryManualReconnect();
				},
				hotKey = KeyCode.R,
				defaultDesc = "CommandTryReconnectDesc".Translate(),
				icon = ContentFinder<Texture2D>.Get("UI/Commands/TryReconnect"),
				defaultLabel = "CommandTryReconnectLabel".Translate(),
				groupKey = 9912511
			};
		}
	}

	private void TryManualReconnect()
	{
		if (lastManualReconnector != this)
		{
			recentlyConnectedNets.Clear();
			lastManualReconnector = this;
		}
		if (PowerNet != null)
		{
			recentlyConnectedNets.Add(PowerNet);
		}
		CompPower compPower = PowerConnectionMaker.BestTransmitterForConnector(parent.Position, recentlyConnectedNets);
		if (compPower == null)
		{
			recentlyConnectedNets.Clear();
			compPower = PowerConnectionMaker.BestTransmitterForConnector(parent.Position);
		}
		if (compPower != null)
		{
			PowerConnectionMaker.DisconnectFromPowerNet(this);
			ConnectToTransmitter(compPower);
			for (int i = 0; i < 5; i++)
			{
				MoteMaker.ThrowDustPuff(compPower.parent.Position, 1f);
			}
			Find.MapDrawer.MapChanged(parent.Position, MapChangeType.PowerGrid);
			Find.MapDrawer.MapChanged(parent.Position, MapChangeType.Things);
		}
	}

	public void ConnectToTransmitter(CompPower transmitter)
	{
		connectParent = transmitter;
		if (connectParent.connectChildren == null)
		{
			connectParent.connectChildren = new List<CompPower>();
		}
		transmitter.connectChildren.Add(this);
		PowerNet?.RegisterConnector(this);
	}

	public override string CompInspectString()
	{
		if (PowerNet == null)
		{
			return "PowerNotConnected".Translate();
		}
		string text = "PowerConnectedRate".Translate((PowerNet.CurrentEnergyGainRate() / WattsToWattDaysPerTick).ToString("F0"));
		return text + "\n" + "PowerConnectedStored".Translate(PowerNet.CurrentStoredEnergy().ToString("F0"));
	}
}
