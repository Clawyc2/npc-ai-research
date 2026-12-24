using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Verse;

public class Section
{
	public const int Size = 17;

	public IntVec3 botLeft;

	public MapChangeType changesThisFrame = MapChangeType.None;

	private List<SectionLayer> sectionLayers = new List<SectionLayer>();

	private bool foundRect;

	private IntRect calculatedRect;

	public IntRect MapRect
	{
		get
		{
			if (!foundRect)
			{
				calculatedRect = new IntRect(botLeft.x, botLeft.z, 17, 17);
				calculatedRect.ClipInsideMap();
				foundRect = true;
			}
			return calculatedRect;
		}
	}

	public Section(IntVec3 sectCoords)
	{
		botLeft = sectCoords * 17;
		foreach (Type item in typeof(SectionLayer).AllLeafSubclasses())
		{
			sectionLayers.Add((SectionLayer)Activator.CreateInstance(item, this));
		}
	}

	public void DrawSection()
	{
		int count = sectionLayers.Count;
		for (int i = 0; i < count; i++)
		{
			sectionLayers[i].DrawLayer();
		}
		if (DebugDrawSettings.drawSectionEdges)
		{
			GenDraw.DrawLineBetween(botLeft.ToVector3(), botLeft.ToVector3() + new Vector3(0f, 0f, 17f));
			GenDraw.DrawLineBetween(botLeft.ToVector3(), botLeft.ToVector3() + new Vector3(17f, 0f, 0f));
		}
	}

	public void RegenerateAllLayers()
	{
		foreach (SectionLayer sectionLayer in sectionLayers)
		{
			sectionLayer.Regenerate();
		}
	}

	public void RegenerateLayers(MapChangeType changeType)
	{
		foreach (SectionLayer sectionLayer in sectionLayers)
		{
			if (sectionLayer.relevantChangeTypes.Contains(changeType))
			{
				sectionLayer.Regenerate();
			}
		}
	}

	public SectionLayer GetLayer(Type type)
	{
		return sectionLayers.Where((SectionLayer sect) => sect.GetType() == type).FirstOrDefault();
	}
}
