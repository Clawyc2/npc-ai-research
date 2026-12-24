using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public class DebugDrawer
{
	private List<DebugSquare> debugCells = new List<DebugSquare>();

	public void FlashCell(IntVec3 sq)
	{
		FlashCell(sq, string.Empty, 50, 50);
	}

	public void FlashCell(IntVec3 sq, string text, int colorValue)
	{
		FlashCell(sq, text, colorValue, 50);
	}

	public void FlashCell(IntVec3 sq, string text, int colorValue, int lifespanTicks)
	{
		DebugSquare debugSquare = new DebugSquare();
		debugSquare.sq = sq;
		debugSquare.displayString = text;
		debugSquare.spectrumIndex = (int)((float)colorValue / 100f * 100f);
		debugSquare.ticksLeft = lifespanTicks;
		debugCells.Add(debugSquare);
	}

	public void DebugDrawerUpdate()
	{
		foreach (DebugSquare debugCell in debugCells)
		{
			debugCell.DebugSquareDraw();
		}
	}

	public void DebugDrawerTick()
	{
		List<DebugSquare> list = new List<DebugSquare>();
		foreach (DebugSquare debugCell in debugCells)
		{
			debugCell.ticksLeft -= 1f;
			if (debugCell.ticksLeft <= 0f)
			{
				list.Add(debugCell);
			}
		}
		foreach (DebugSquare item in list)
		{
			debugCells.Remove(item);
		}
	}

	public void DebugDrawerOnGUI()
	{
		if (Find.CameraMap.CurrentZoom != 0)
		{
			return;
		}
		Text.Font = GameFont.Tiny;
		Text.Alignment = TextAnchor.MiddleCenter;
		GUI.color = new Color(1f, 1f, 1f, 0.5f);
		foreach (DebugSquare debugCell in debugCells)
		{
			debugCell.DebugSquareOnGUI();
		}
		GUI.color = Color.white;
		Text.Alignment = TextAnchor.UpperLeft;
	}
}
