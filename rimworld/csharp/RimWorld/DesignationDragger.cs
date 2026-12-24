using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.Sound;
using VerseBase;

namespace RimWorld;

public class DesignationDragger
{
	private const int MaxSquareWidth = 50;

	public bool dragging;

	private IntVec3 startDragCell;

	private int lastFrameDragCellsDrawn;

	private Sustainer sustainer;

	private float lastDragRealTime = -1000f;

	private static readonly Material DragHighlightCellMat = MaterialPool.MatFrom("UI/Overlays/DragHighlightCell", MatBases.MetaOverlay);

	private Designator SelOption
	{
		get
		{
			return Find.UIMapRoot.mainTabsRoot.tabArchitect.selectedDesPanel.selectedDesignator;
		}
		set
		{
			Find.UIMapRoot.mainTabsRoot.tabArchitect.selectedDesPanel.selectedDesignator = value;
		}
	}

	public IEnumerable<IntVec3> DragCells => DragCellsBetween(startDragCell, Gen.MouseWorldCell(), SelOption.DraggableDimensions);

	public void DraggerOnGUI()
	{
		if (SelOption == null)
		{
			return;
		}
		if (Event.current.type == EventType.MouseDown && Event.current.button == 0)
		{
			if (SelOption != null && SelOption.DraggableDimensions == 0)
			{
				AcceptanceReport acceptanceReport = SelOption.CanDesignateAt(Gen.MouseWorldCell());
				if (acceptanceReport.accepted)
				{
					SelOption.DesignateAtSingle(Gen.MouseWorldCell());
					SelOption.FinalizeDesignationSucceeded();
				}
				else
				{
					Messages.Message(acceptanceReport.reasonText, MessageSound.Reject);
					SelOption.FinalizeDesignationFailed();
				}
			}
			else
			{
				dragging = true;
				startDragCell = Gen.MouseWorldCell();
			}
			Event.current.Use();
		}
		if (Event.current.type == EventType.MouseDown && Event.current.button == 1 && SelOption != null)
		{
			SoundDef.Named("OptionDeselected").PlayOneShotOnCamera();
			SelOption = null;
			dragging = false;
			Event.current.Use();
		}
		if (Event.current.type == EventType.MouseUp && Event.current.button == 0 && dragging)
		{
			dragging = false;
			SelOption.DesignateAtCells(DragCells);
			Event.current.Use();
		}
	}

	public void DraggerUpdate()
	{
		if (!dragging)
		{
			return;
		}
		foreach (IntVec3 dragCell in DragCells)
		{
			Graphics.DrawMesh(MeshPool.plane10, dragCell.ToVector3Shifted() + 10f * Vector3.up, Quaternion.identity, DragHighlightCellMat, 0);
		}
		if (sustainer == null || sustainer.Ended)
		{
			SoundInfo info = SoundInfo.OnCamera(MaintenanceType.PerFrame);
			sustainer = SelOption.dragSound.TrySpawnSustainer(info);
			return;
		}
		if (DragCells.Count() != lastFrameDragCellsDrawn)
		{
			lastDragRealTime = Time.realtimeSinceStartup;
			lastFrameDragCellsDrawn = DragCells.Count();
		}
		sustainer.externalParams["TimeSinceDrag"] = Time.realtimeSinceStartup - lastDragRealTime;
		sustainer.Maintain();
	}

	public void CancelDrag()
	{
		dragging = false;
	}

	private IEnumerable<IntVec3> DragCellsBetween(IntVec3 start, IntVec3 end, int numDimensions)
	{
		if (numDimensions == 1)
		{
			bool horizontal = true;
			if (Math.Abs(start.x - end.x) < Math.Abs(start.z - end.z))
			{
				horizontal = false;
			}
			if (horizontal)
			{
				int StartZ = start.z;
				if (start.x > end.x)
				{
					IntVec3 temp4 = start;
					start = end;
					end = temp4;
				}
				for (int k = start.x; k <= end.x; k++)
				{
					IntVec3 candidate3 = new IntVec3(k, start.y, StartZ);
					if (SelOption.CanDesignateAt(candidate3).accepted)
					{
						yield return candidate3;
					}
				}
			}
			else
			{
				int StartX = start.x;
				if (start.z > end.z)
				{
					IntVec3 temp3 = start;
					start = end;
					end = temp3;
				}
				for (int j = start.z; j <= end.z; j++)
				{
					IntVec3 candidate2 = new IntVec3(StartX, start.y, j);
					if (SelOption.CanDesignateAt(candidate2).accepted)
					{
						yield return candidate2;
					}
				}
			}
		}
		if (numDimensions != 2)
		{
			yield break;
		}
		IntVec3 locStart = start;
		IntVec3 locEnd = end;
		if (locEnd.x > locStart.x + 50)
		{
			locEnd.x = locStart.x + 50;
		}
		if (locEnd.z > locStart.z + 50)
		{
			locEnd.z = locStart.z + 50;
		}
		if (locEnd.x < locStart.x)
		{
			if (locEnd.x < locStart.x - 50)
			{
				locEnd.x = locStart.x - 50;
			}
			int temp2 = locStart.x;
			locStart = new IntVec3(locEnd.x, locStart.y, locStart.z);
			locEnd = new IntVec3(temp2, locEnd.y, locEnd.z);
		}
		if (locEnd.z < locStart.z)
		{
			if (locEnd.z < locStart.z - 50)
			{
				locEnd.z = locStart.z - 50;
			}
			int temp = locStart.z;
			locStart = new IntVec3(locStart.x, locStart.y, locEnd.z);
			locEnd = new IntVec3(locEnd.x, locEnd.y, temp);
		}
		for (int i = locStart.x; i <= locEnd.x; i++)
		{
			for (int l = locStart.z; l <= locEnd.z; l++)
			{
				IntVec3 candidate = new IntVec3(i, locStart.y, l);
				if (SelOption.CanDesignateAt(candidate).accepted)
				{
					yield return candidate;
				}
			}
		}
	}
}
