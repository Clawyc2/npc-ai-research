using System.Collections.Generic;
using System.Linq;
using System.Text;
using Verse;

namespace RimWorld;

public class Pawn_FilthTracker : Saveable
{
	private const float FilthPickupChance = 0.25f;

	private const float FilthDropChance = 0.05f;

	private const int MaxCarriedTerrainFilthThickness = 1;

	private Pawn pawn;

	private List<Filth> carriedFilth = new List<Filth>();

	public string FilthReport
	{
		get
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("FilthOnFeet".Translate());
			if (carriedFilth.Count == 0)
			{
				stringBuilder.Append("(" + "NoneLower".Translate() + ")");
			}
			else
			{
				for (int i = 0; i < carriedFilth.Count; i++)
				{
					stringBuilder.AppendLine(carriedFilth[i].Label);
				}
			}
			return stringBuilder.ToString();
		}
	}

	public Pawn_FilthTracker(Pawn pawn)
	{
		this.pawn = pawn;
	}

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref carriedFilth, "carriedFilth", LookMode.Deep);
	}

	public void Notify_EnteredNewSquare()
	{
		if (Rand.Value < 0.05f)
		{
			TryDropFilth();
		}
		if (Rand.Value < 0.25f)
		{
			TryPickupFilth();
		}
	}

	private void TryPickupFilth()
	{
		TerrainDef terrDef = Find.TerrainGrid.TerrainAt(pawn.Position);
		if (terrDef.terrainFilthDef != null)
		{
			for (int num = carriedFilth.Count - 1; num >= 0; num--)
			{
				if (carriedFilth[num].def.filth.terrainSourced && carriedFilth[num].def != terrDef.terrainFilthDef)
				{
					ThinCarriedFilth(carriedFilth[num]);
				}
			}
			Filth filth = carriedFilth.Where((Filth f) => f.def == terrDef.terrainFilthDef).FirstOrDefault();
			if (filth == null || filth.thickness < 1)
			{
				GainFilth(terrDef.terrainFilthDef);
			}
		}
		foreach (Thing item in Find.ThingGrid.ThingsAt(pawn.Position).ToList())
		{
			if (item is Filth filth2 && filth2.CanFilthAttachNow)
			{
				GainFilth(filth2.def, filth2.sources);
				filth2.ThinFilth();
			}
		}
	}

	private void TryDropFilth()
	{
		if (carriedFilth.Count == 0)
		{
			return;
		}
		for (int num = carriedFilth.Count - 1; num >= 0; num--)
		{
			if (carriedFilth[num].CanDropAt(pawn.Position))
			{
				DropCarriedFilth(carriedFilth[num]);
			}
		}
	}

	private void DropCarriedFilth(Filth f)
	{
		ThinCarriedFilth(f);
		FilthMaker.MakeFilth(pawn.Position, f.def, f.sources);
	}

	private void ThinCarriedFilth(Filth f)
	{
		f.ThinFilth();
		if (f.thickness <= 0)
		{
			carriedFilth.Remove(f);
		}
	}

	public void GainFilth(ThingDef filthDef)
	{
		GainFilth(filthDef, null);
	}

	public void GainFilth(ThingDef filthDef, IEnumerable<string> sources)
	{
		Filth filth = carriedFilth.Where((Filth f) => f.def == filthDef).FirstOrDefault();
		if (filth != null)
		{
			if (filth.CanBeThickened)
			{
				filth.ThickenFilth();
				filth.AddSources(sources);
			}
		}
		else
		{
			Filth filth2 = (Filth)ThingMaker.MakeThing(filthDef);
			filth2.AddSources(sources);
			carriedFilth.Add(filth2);
		}
	}
}
