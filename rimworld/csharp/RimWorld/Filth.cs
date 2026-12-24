using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Filth : Thing
{
	private const int MaxThickness = 5;

	private const float PositionVariance = 0.45f;

	private const float SizeVariance = 0.2f;

	private const int MinAgeToPickUp = 400;

	private const int MaxNumSources = 3;

	public int thickness = 1;

	public List<string> sources = new List<string>();

	private int spawnTick;

	public bool CanFilthAttachNow => def.filth.canFilthAttach && thickness > 1 && Find.TickManager.tickCount - spawnTick > 400;

	public bool CanBeThickened => thickness < 5;

	public override string Label
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.Label);
			if (sources.Count > 0)
			{
				stringBuilder.Append(" " + "OfLower".Translate() + " ");
				for (int i = 0; i < sources.Count; i++)
				{
					stringBuilder.Append(sources[i]);
					if (i < sources.Count - 2)
					{
						stringBuilder.Append(", ");
					}
					if (i == sources.Count - 2)
					{
						stringBuilder.Append(" " + "And".Translate() + " ");
					}
				}
			}
			stringBuilder.Append(" x" + thickness);
			return stringBuilder.ToString();
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref thickness, "thickness", 0);
		Scribe_Collections.LookList(ref sources, "sources", LookMode.Value);
	}

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		spawnTick = Find.TickManager.tickCount;
		if (!Find.TerrainGrid.TerrainAt(base.Position).acceptFilth)
		{
			Destroy();
		}
	}

	public override void PrintOnto(SectionLayer layer)
	{
		Vector3 vector = this.TrueCenter();
		Rand.Seed = base.Position.GetHashCode();
		for (int i = 0; i < thickness; i++)
		{
			Material mat = def.folderDrawMats.RandomListElement();
			Vector3 center = vector + new Vector3(Rand.Range(-0.45f, 0.45f), 0f, Rand.Range(-0.45f, 0.45f));
			Vector2 size = new Vector2(Rand.Range(0.8f, 1.2f), Rand.Range(0.8f, 1.2f));
			float rot = Rand.RangeInclusive(0, 360);
			bool flipUv = Rand.Value < 0.5f;
			Printer_Plane.PrintPlane(layer, center, size, mat, rot, flipUv);
		}
	}

	public void AddSource(string newSource)
	{
		foreach (string source in sources)
		{
			if (source == newSource)
			{
				return;
			}
		}
		while (sources.Count > 3)
		{
			sources.RemoveAt(0);
		}
		sources.Add(newSource);
	}

	public void AddSources(IEnumerable<string> sources)
	{
		if (sources == null)
		{
			return;
		}
		foreach (string source in sources)
		{
			AddSource(source);
		}
	}

	public void ThickenFilth()
	{
		thickness++;
		UpdateMesh();
	}

	public void ThinFilth()
	{
		thickness--;
		if (base.SpawnedInWorld)
		{
			if (thickness == 0)
			{
				Destroy();
			}
			else
			{
				UpdateMesh();
			}
		}
	}

	private void UpdateMesh()
	{
		Find.MapDrawer.MapChanged(base.Position, MapChangeType.Things);
	}

	public bool CanDropAt(IntVec3 sq)
	{
		TerrainDef terrainDef = Find.TerrainGrid.TerrainAt(sq);
		if (!terrainDef.acceptFilth)
		{
			return false;
		}
		if (def.filth.terrainSourced && !terrainDef.acceptTerrainSourceFilth)
		{
			return false;
		}
		return true;
	}
}
