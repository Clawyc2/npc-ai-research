using System.Collections.Generic;
using System.Text;

namespace Verse;

public class ThingWithComponents : Thing
{
	private List<ThingComp> comps = new List<ThingComp>();

	public override void PostMake()
	{
		base.PostMake();
		SetupComponents();
	}

	public void AddComp(ThingComp newComp)
	{
		comps.Add(newComp);
		newComp.parent = this;
	}

	public T GetComp<T>() where T : ThingComp
	{
		for (int i = 0; i < comps.Count; i++)
		{
			if (comps[i] is T result)
			{
				return result;
			}
		}
		return (T)null;
	}

	public ThingComp GetCompByDef(CompProperties def)
	{
		for (int i = 0; i < comps.Count; i++)
		{
			if (comps[i].def == def)
			{
				return comps[i];
			}
		}
		return null;
	}

	public void SetupComponents()
	{
		for (int i = 0; i < def.comps.Count; i++)
		{
			AddComp(ThingCompMaker.MakeThingComp(def.comps[i]));
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			SetupComponents();
		}
		for (int i = 0; i < comps.Count; i++)
		{
			comps[i].CompExposeData();
		}
	}

	public void BroadcastCompSignal(string signal)
	{
		for (int i = 0; i < comps.Count; i++)
		{
			comps[i].ReceiveCompSignal(signal);
		}
	}

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		for (int i = 0; i < comps.Count; i++)
		{
			comps[i].CompSpawnSetup();
		}
	}

	public override void DeSpawn()
	{
		base.DeSpawn();
		for (int i = 0; i < comps.Count; i++)
		{
			comps[i].CompDeSpawn();
		}
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		base.Destroy(mode);
		for (int i = 0; i < comps.Count; i++)
		{
			comps[i].CompDestroy(mode);
		}
	}

	public override void Tick()
	{
		for (int i = 0; i < comps.Count; i++)
		{
			comps[i].CompTick();
		}
	}

	public override void TickRare()
	{
		for (int i = 0; i < comps.Count; i++)
		{
			comps[i].CompTickRare();
		}
	}

	protected override void ApplyDamage(DamageInfo dinfo)
	{
		base.ApplyDamage(dinfo);
		for (int i = 0; i < comps.Count; i++)
		{
			comps[i].CompApplyDamage(dinfo);
		}
	}

	public override void Draw()
	{
		base.Draw();
		Comps_Draw();
	}

	protected void Comps_Draw()
	{
		for (int i = 0; i < comps.Count; i++)
		{
			comps[i].CompDraw();
		}
	}

	public override void PrintOnto(SectionLayer layer)
	{
		for (int i = 0; i < comps.Count; i++)
		{
			comps[i].CompPrintOnto(layer);
		}
		base.PrintOnto(layer);
	}

	public virtual void PrintForPowerGrid(SectionLayer layer)
	{
		for (int i = 0; i < comps.Count; i++)
		{
			comps[i].CompPrintForPowerGrid(layer);
		}
	}

	public override IEnumerable<Command> GetCommands()
	{
		for (int i = 0; i < comps.Count; i++)
		{
			foreach (Command item in comps[i].CompGetCommands())
			{
				yield return item;
			}
		}
	}

	public override Thing SplitOff(int count)
	{
		Thing thing = base.SplitOff(count);
		if (thing != null)
		{
			for (int i = 0; i < comps.Count; i++)
			{
				comps[i].CompJustSplitOff(thing);
			}
		}
		return thing;
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
		for (int i = 0; i < comps.Count; i++)
		{
			string text = comps[i].CompInspectString();
			if (!text.NullOrEmpty())
			{
				stringBuilder.Append(text);
				if (i < comps.Count - 1)
				{
					stringBuilder.AppendLine();
				}
			}
		}
		return stringBuilder.ToString();
	}
}
