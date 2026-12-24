using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public abstract class Designator_ZoneCreate : Designator_Zone
{
	protected Type zoneTypeToPlace;

	private Zone SelectedZone
	{
		get
		{
			return Find.Selector.SelectedZone;
		}
		set
		{
			Find.Selector.SelectedZone = value;
		}
	}

	protected abstract string NewZoneLabel { get; }

	public Designator_ZoneCreate()
	{
		dragSound = SoundDefOf.Drag_Standard;
		useMouseIcon = true;
		designateSucceededSound = SoundDef.Named("DesignateCreateZoneSucceeded");
		designateFailedSound = SoundDef.Named("DesignateCreateZoneFailed");
	}

	protected abstract Zone MakeNewZone();

	public override void DesignatorUpdate()
	{
		base.DesignatorUpdate();
		if (Find.Selector.SelectedZone != null && Find.Selector.SelectedZone.GetType() != zoneTypeToPlace)
		{
			Find.Selector.Deselect(Find.Selector.SelectedZone);
		}
	}

	public override void DesOptionOnGUI()
	{
		if (useMouseIcon)
		{
			string text = string.Empty;
			if (!Input.GetKey(KeyCode.Mouse0))
			{
				Zone selectedZone = Find.Selector.SelectedZone;
				text = ((selectedZone == null) ? "CreateNewZone".Translate(NewZoneLabel) : "ExpandOrCreateZone".Translate(selectedZone.zoneName, NewZoneLabel));
			}
			GenUI.DrawMouseAttachment(icon, text);
		}
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 c)
	{
		if (!c.InBounds())
		{
			return false;
		}
		if (c.Fogged() || !c.InBounds())
		{
			return false;
		}
		Zone zone = Find.ZoneManager.ZoneAt(c);
		if (zone != null && zone.GetType() != zoneTypeToPlace)
		{
			return false;
		}
		foreach (Thing item in Find.ThingGrid.ThingsAt(c))
		{
			if (!item.def.CanOverlapZones)
			{
				return false;
			}
		}
		return true;
	}

	public override void DesignateAtCells(IEnumerable<IntVec3> cells)
	{
		List<IntVec3> list = cells.ToList();
		if (list.Count == 1)
		{
			Zone zone = Find.ZoneManager.ZoneAt(list[0]);
			if (zone != null)
			{
				if (zone.GetType() == zoneTypeToPlace)
				{
					SelectedZone = zone;
				}
				return;
			}
		}
		if (SelectedZone == null)
		{
			Zone zone2 = null;
			foreach (IntVec3 cell in cells)
			{
				Zone zone3 = Find.ZoneManager.ZoneAt(cell);
				if (zone3 != null && zone3.GetType() == zoneTypeToPlace)
				{
					if (zone2 == null)
					{
						zone2 = zone3;
					}
					else if (zone3 != zone2)
					{
						zone2 = null;
						break;
					}
				}
			}
			SelectedZone = zone2;
		}
		list.RemoveAll((IntVec3 c) => Find.ZoneManager.ZoneAt(c) != null);
		if (list.Count == 0)
		{
			return;
		}
		if (SelectedZone == null)
		{
			SelectedZone = MakeNewZone();
			SelectedZone.AddCell(list[0]);
			list.RemoveAt(0);
		}
		while (true)
		{
			int count = list.Count;
			for (int num = list.Count - 1; num >= 0; num--)
			{
				bool flag = false;
				foreach (IntVec3 item in list[num].AdjacentSquaresCardinalInBounds())
				{
					if (Find.ZoneManager.ZoneAt(item) == SelectedZone)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					SelectedZone.AddCell(list[num]);
					list.RemoveAt(num);
				}
			}
			if (list.Count == 0)
			{
				break;
			}
			if (list.Count == count)
			{
				SelectedZone = MakeNewZone();
				SelectedZone.AddCell(list[0]);
				list.RemoveAt(0);
			}
		}
	}
}
