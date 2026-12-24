using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public class GlowGrid
{
	public const int AlphaOfNotOverlit = 0;

	public const int AlphaOfOverlit = 1;

	private const int SkyGlowOverlitThreshold = 230;

	private const int GlowLitThreshold = 45;

	public Color32[] glowGrid;

	private bool glowGridDirty;

	private HashSet<CompGlower> litGlowers = new HashSet<CompGlower>();

	private List<IntVec3> initialGlowerLocs = new List<IntVec3>();

	public GlowGrid()
	{
		glowGrid = new Color32[CellIndices.NumGridCells];
	}

	public Color32 GlowAt(IntVec3 c)
	{
		return glowGrid[CellIndices.CellToIndex(c)];
	}

	public PsychGlow PsychGlowAt(IntVec3 c)
	{
		int num = 0;
		if (!Find.RoofGrid.Roofed(c))
		{
			num += Mathf.RoundToInt(255f * SkyManager.curSkyGlowPercent);
		}
		if (num >= 230)
		{
			return PsychGlow.Overlit;
		}
		Color32 color = glowGrid[CellIndices.CellToIndex(c)];
		if (color.a == 1)
		{
			return PsychGlow.Overlit;
		}
		int num2 = color.r;
		if (color.g > num2)
		{
			num2 = color.g;
		}
		if (color.b > num2)
		{
			num2 = color.b;
		}
		int num3 = num + num2;
		if (num3 < 45)
		{
			return PsychGlow.Dark;
		}
		return PsychGlow.Lit;
	}

	public void RegisterGlower(CompGlower newGlow)
	{
		litGlowers.Add(newGlow);
		MarkGlowGridDirty(newGlow.parent.Position);
		if (!Map.Initialized)
		{
			initialGlowerLocs.Add(newGlow.parent.Position);
		}
	}

	public void DeRegisterGlower(CompGlower oldGlow)
	{
		litGlowers.Remove(oldGlow);
		MarkGlowGridDirty(oldGlow.parent.Position);
	}

	public void MarkGlowGridDirty(IntVec3 loc)
	{
		glowGridDirty = true;
		Find.MapDrawer.MapChanged(loc, MapChangeType.GroundGlow);
	}

	public void GlowGridUpdate_First()
	{
		if (glowGridDirty)
		{
			RecalculateAllGlow();
			glowGridDirty = false;
		}
	}

	private void RecalculateAllGlow()
	{
		if (!Map.Initialized)
		{
			return;
		}
		if (initialGlowerLocs != null)
		{
			foreach (IntVec3 initialGlowerLoc in initialGlowerLocs)
			{
				MarkGlowGridDirty(initialGlowerLoc);
			}
			initialGlowerLocs = null;
		}
		foreach (int item in CellIndices.AllCellIndicesOnMap)
		{
			ref Color32 reference = ref glowGrid[item];
			reference = new Color32(0, 0, 0, 0);
		}
		foreach (CompGlower litGlower in litGlowers)
		{
			GlowFlooder.AddFloodGlowFor(litGlower);
		}
	}
}
