using System.Collections.Generic;
using UnityEngine;
using VerseBase;

namespace Verse;

public class TerrainDef : EntityDef
{
	public enum TerrainEdgeType
	{
		Hard,
		Fade
	}

	public TerrainEdgeType edgeType;

	public int renderPrecedence;

	public List<TerrainAffordance> affordances = new List<TerrainAffordance>();

	public string scatterType;

	public bool takeFootprints;

	public bool avoidWander;

	public bool changeable = true;

	public ThingDef terrainFilthDef;

	public bool acceptTerrainSourceFilth;

	public bool acceptFilth = true;

	public override void PostLoad()
	{
		base.PostLoad();
		category = EntityCategory.Terrain;
		placingDraggableDimensions = 2;
	}

	public override void ResolveReferences()
	{
		base.ResolveReferences();
		Material baseMat = null;
		if (edgeType == TerrainEdgeType.Hard)
		{
			baseMat = MatBases.TerrainHard;
		}
		if (edgeType == TerrainEdgeType.Fade)
		{
			baseMat = MatBases.TerrainFade;
		}
		drawMat = MaterialPool.MatFrom(texturePath, baseMat);
		drawMat.renderQueue = 2000 + renderPrecedence;
	}

	public override IEnumerable<string> ConfigErrors()
	{
		foreach (string item in base.ConfigErrors())
		{
			yield return item;
		}
		if (fertility < 0f)
		{
			yield return string.Concat("Terrain Def ", this, " has no fertility value set.");
		}
		if (renderPrecedence > 400)
		{
			yield return "Render order " + renderPrecedence + " is out of range (must be < 400)";
		}
		if (terrainFilthDef != null && acceptTerrainSourceFilth)
		{
			yield return defName + " makes terrain filth and also accepts it.";
		}
	}

	public static TerrainDef Named(string defName)
	{
		return DefDatabase<TerrainDef>.GetNamed(defName);
	}
}
