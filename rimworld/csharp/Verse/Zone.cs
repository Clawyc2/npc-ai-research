using System.Collections.Generic;
using UnityEngine;
using VerseBase;

namespace Verse;

public abstract class Zone : Saveable, Selectable
{
	public string zoneName = "Unnamed zone";

	public List<IntVec3> cells = new List<IntVec3>();

	public Color zoneColor = Color.white;

	private Material zoneMaterialInt;

	public bool hidden;

	public Material ZoneMaterial
	{
		get
		{
			if (zoneMaterialInt == null)
			{
				zoneMaterialInt = MaterialMaker.NewSolidColorMaterial(zoneColor);
				zoneMaterialInt.renderQueue = 3600;
			}
			return zoneMaterialInt;
		}
	}

	public List<IntVec3> Cells => cells;

	public IEnumerable<Thing> AllContainedThings
	{
		get
		{
			ThingGrid grids = Find.ThingGrid;
			foreach (IntVec3 sq in cells)
			{
				foreach (Thing item in grids.ThingsAt(sq))
				{
					yield return item;
				}
			}
		}
	}

	public Zone()
	{
	}

	public Zone(string baseName)
	{
		zoneName = Find.ZoneManager.NewZoneName(baseName);
		zoneColor = ZoneColorUtility.NextZoneColor();
		Find.ZoneManager.RegisterZone(this);
	}

	public IEnumerator<IntVec3> GetEnumerator()
	{
		foreach (IntVec3 cell in cells)
		{
			yield return cell;
		}
	}

	public virtual void ExposeData()
	{
		Scribe_Values.LookValue(ref zoneName, "zoneName");
		Scribe_Values.LookValue(ref zoneColor, "zoneColor");
		Scribe_Values.LookValue(ref hidden, "hidden", defaultValue: false);
		Scribe_Collections.LookList(ref cells, "squares");
	}

	public virtual void AddCell(IntVec3 c)
	{
		if (cells.Contains(c))
		{
			Log.Error(string.Concat("Adding remove square to zone which already has it. sq=", c, ", zone=", this));
			return;
		}
		foreach (Thing item in Find.ThingGrid.ThingsAt(c))
		{
			if (!item.def.CanOverlapZones)
			{
				Log.Error("Added zone over zone-incompatible thing " + item);
				return;
			}
		}
		cells.Add(c);
		Find.ZoneManager.AddZoneGridCell(this, c);
		Find.MapDrawer.MapChanged(c, MapChangeType.Zone);
	}

	public virtual void RemoveCell(IntVec3 c)
	{
		if (!cells.Contains(c))
		{
			Log.Error(string.Concat("Cannot remove square from zone which doesn't have it. sq=", c, ", zone=", this));
			return;
		}
		cells.Remove(c);
		Find.ZoneManager.ClearZoneGridCell(c);
		Find.MapDrawer.MapChanged(c, MapChangeType.Zone);
		if (cells.Count == 0)
		{
			Deregister();
		}
	}

	public virtual void Delete()
	{
		while (cells.Count > 0)
		{
			RemoveCell(cells[cells.Count - 1]);
		}
		Find.Selector.Deselect(this);
	}

	public virtual void Deregister()
	{
		Find.ZoneManager.DeregisterZone(this);
	}

	public bool ContainsSquare(IntVec3 sq)
	{
		foreach (IntVec3 cell in cells)
		{
			if (sq == cell)
			{
				return true;
			}
		}
		return false;
	}

	public abstract IEnumerable<ITab> GetInspectionTabs();

	public virtual IEnumerable<Command> GetCommands()
	{
		yield return new Command_Action
		{
			icon = ContentFinder<Texture2D>.Get("UI/Commands/RenameZone"),
			defaultDesc = "CommandRenameZoneDesc".Translate(),
			action = delegate
			{
				Find.LayerStack.Add(new Dialog_NameZone(this));
			},
			defaultLabel = "CommandRenameZoneLabel".Translate(),
			hotKey = KeyCode.R,
			groupKey = 21582
		};
		Command_Toggle hide = new Command_Toggle
		{
			icon = ContentFinder<Texture2D>.Get("UI/Commands/HideZone"),
			defaultDesc = "CommandHideZoneDesc".Translate(),
			isActive = () => hidden,
			toggleAction = delegate
			{
				hidden = !hidden;
				foreach (IntVec3 cell in Cells)
				{
					Find.MapDrawer.MapChanged(cell, MapChangeType.Zone);
				}
			}
		};
		if (hidden)
		{
			hide.defaultLabel = "CommandUnhideZoneLabel".Translate();
		}
		else
		{
			hide.defaultLabel = "CommandHideZoneLabel".Translate();
		}
		hide.groupKey = 99882;
		hide.hotKey = KeyCode.H;
		yield return hide;
		yield return new Command_Action
		{
			icon = ContentFinder<Texture2D>.Get("UI/Designators/Cancel"),
			defaultDesc = "CommandDeleteZoneDesc".Translate(),
			action = Delete,
			defaultLabel = "CommandDeleteZoneLabel".Translate(),
			groupKey = 753821,
			hotKey = KeyCode.X
		};
	}

	public override string ToString()
	{
		return zoneName;
	}
}
