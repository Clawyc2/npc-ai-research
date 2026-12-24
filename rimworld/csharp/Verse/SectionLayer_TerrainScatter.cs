using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Verse;

public class SectionLayer_TerrainScatter : SectionLayer
{
	private class Scatterable
	{
		public ScatterableDef def;

		public Vector3 loc;

		public float size;

		public float rotation;

		public bool IsOnValidTerrain
		{
			get
			{
				TerrainDef terrainDef = Find.TerrainGrid.TerrainAt(loc.ToIntVec3());
				return def.scatterType == terrainDef.scatterType;
			}
		}

		public Scatterable(ScatterableDef def, Vector3 loc)
		{
			this.def = def;
			this.loc = loc;
			size = Rand.Range(def.minSize, def.maxSize);
			rotation = Rand.Range(0f, 360f);
		}

		public void PrintOnto(SectionLayer layer)
		{
			Printer_Plane.PrintPlane(layer, loc, Vector2.one * size, def.mat, rotation);
		}
	}

	private List<Scatterable> scats = new List<Scatterable>();

	public SectionLayer_TerrainScatter(Section section)
		: base(section)
	{
		relevantChangeTypes.Add(MapChangeType.Terrain);
	}

	public override void DrawLayer()
	{
		if (DebugDrawSettings.drawTerrain)
		{
			base.DrawLayer();
		}
	}

	public override void Regenerate()
	{
		if (!DebugDrawSettings.drawTerrain)
		{
			return;
		}
		ClearSubMeshes(MeshParts.All);
		scats.RemoveAll((Scatterable scat) => !scat.IsOnValidTerrain);
		int num = 0;
		TerrainDef[] grid = Find.TerrainGrid.grid;
		foreach (IntVec3 item in section.MapRect)
		{
			if (grid[CellIndices.CellToIndex(item)].scatterType != null)
			{
				num++;
			}
		}
		num /= 40;
		int num2 = 0;
		while (scats.Count < num && num2 < 200)
		{
			num2++;
			IntVec3 randomCell = section.MapRect.RandomCell;
			string terrScatType = Find.TerrainGrid.TerrainAt(randomCell).scatterType;
			if (terrScatType != null && DefDatabase<ScatterableDef>.AllDefs.Where((ScatterableDef def) => def.scatterType == terrScatType).TryRandomElement(out var foundItem))
			{
				Scatterable scatterable = new Scatterable(loc: new Vector3((float)randomCell.x + Rand.Value, randomCell.y, (float)randomCell.z + Rand.Value), def: foundItem);
				scats.Add(scatterable);
				scatterable.PrintOnto(this);
			}
		}
		foreach (Scatterable scat in scats)
		{
			scat.PrintOnto(this);
		}
		CookAllNonEmpty(MeshParts.All);
	}
}
