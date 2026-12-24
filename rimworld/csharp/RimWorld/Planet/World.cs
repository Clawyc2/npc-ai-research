using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld.Planet;

public class World : Saveable
{
	public WorldInfo info = new WorldInfo();

	public WorldGrid grid;

	public List<Site> sites = new List<Site>();

	public WorldRenderer renderer = new WorldRenderer();

	public FactionManager factionManager = new FactionManager();

	public static readonly float MaxLatitude = 80f;

	public IntVec2 Size => info.size;

	public float DegreesPerSquare => MaxLatitude / (float)Size.z;

	public IEnumerable<IntVec2> AllSquares
	{
		get
		{
			for (int i = 0; i < Find.World.Size.x; i++)
			{
				for (int j = 0; j < Find.World.Size.z; j++)
				{
					yield return new IntVec2(i, j);
				}
			}
		}
	}

	public void ExposeData()
	{
		Scribe_Deep.LookDeep(ref info, "info");
		if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			WorldGenerator_Grid.GenerateGridIntoCurrentWorld(info.seedString);
		}
		Scribe_Collections.LookList(ref sites, "sites", LookMode.Deep);
		Scribe_Deep.LookDeep(ref factionManager, "factionManager");
	}

	public void WorldTick()
	{
		factionManager.FactionManagerTick();
	}

	public bool InBounds(IntVec2 sq)
	{
		return sq.x >= 0 && sq.z >= 0 && sq.x < Size.x && sq.z < Size.z;
	}

	public Vector2 LongLatOf(IntVec2 sq)
	{
		float x = (float)sq.x * DegreesPerSquare;
		float y = (float)sq.z * DegreesPerSquare;
		return new Vector2(x, y);
	}

	public IntRot CoastDirectionAt(IntVec2 sq)
	{
		WorldSquare worldSquare = grid.Get(sq);
		if (!worldSquare.biome.canLand)
		{
			return IntRot.Invalid;
		}
		IntRot[] array = new IntRot[4];
		int num = 0;
		for (int i = 0; i < 4; i++)
		{
			IntVec2 toIntVec = GenAdj.CardinalDirections[i].ToIntVec2;
			IntVec2 sq2 = sq + toIntVec;
			if (InBounds(sq2))
			{
				WorldSquare worldSquare2 = grid.Get(sq2);
				if (worldSquare2.biome == BiomeDefOf.Ocean)
				{
					ref IntRot reference = ref array[num];
					reference = IntRot.FromIntVec2(toIntVec);
					num++;
				}
			}
		}
		if (num == 0)
		{
			return IntRot.Invalid;
		}
		Rand.PushSeed();
		Rand.Seed = sq.GetHashCode();
		int num2 = Rand.Range(0, num);
		Rand.PopSeed();
		return array[num2];
	}
}
