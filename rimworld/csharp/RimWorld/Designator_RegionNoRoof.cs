using System.Collections.Generic;
using Verse;

namespace RimWorld;

public abstract class Designator_RegionNoRoof : Designator
{
	private DesignateMode mode;

	private static List<IntVec3> justRemovedCells = new List<IntVec3>();

	private static List<Room> requestedRooms = new List<Room>();

	public Designator_RegionNoRoof(DesignateMode mode)
	{
		this.mode = mode;
		dragSound = SoundDefOf.Drag_Standard;
		useMouseIcon = true;
		designateSucceededSound = SoundDef.Named("DesignateHomeRegionSucceeded");
		designateFailedSound = SoundDef.Named("DesignateHomeRegionFailed");
		hotKey = KeyBinds.designatorRegionHomeOff;
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 sq)
	{
		if (!sq.InBounds())
		{
			return false;
		}
		RoofDef roofDef = Find.RoofGrid.RoofDefAt(sq);
		if (roofDef != null && roofDef.isThickRoof)
		{
			return "Nothing can remove thick roofs.";
		}
		bool flag = Find.NoRoofRegionGrid.Get(sq);
		if (mode == DesignateMode.Add)
		{
			return !flag;
		}
		return flag;
	}

	public override void DesignateAtSingle(IntVec3 c)
	{
		Find.NoRoofRegionGrid.Set(c, mode == DesignateMode.Add);
		if (mode == DesignateMode.Add)
		{
			RoofDef roofDef = Find.RoofGrid.RoofDefAt(c);
			if (roofDef != null && roofDef == DefDatabase<RoofDef>.GetNamed("RoofConstructed"))
			{
				Find.RoofGrid.SetRoof(c, null);
			}
		}
		else if (mode == DesignateMode.Remove)
		{
			justRemovedCells.Add(c);
		}
	}

	public override void FinalizeDesignationSucceeded()
	{
		base.FinalizeDesignationSucceeded();
		if (mode != DesignateMode.Remove)
		{
			return;
		}
		foreach (IntVec3 justRemovedCell in justRemovedCells)
		{
			Room room = justRemovedCell.GetRoom();
			if (room != null && !requestedRooms.Contains(room))
			{
				RoofMaker.TryGenerateRoofFor(room);
				requestedRooms.Add(room);
			}
		}
		justRemovedCells.Clear();
		requestedRooms.Clear();
	}

	public override void DesignatorUpdate()
	{
		GenUI.RenderMouseoverBracket();
		OverlayDrawHandler.DrawNoRoofRegionOverlayThisFrame();
	}
}
