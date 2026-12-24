using System.Collections.Generic;
using UnityEngine;

namespace Verse;

public abstract class ThingComp
{
	public ThingWithComponents parent;

	public CompProperties def;

	public virtual bool GetShouldDrawCompUI()
	{
		return false;
	}

	public virtual void CompUIDraw(Rect drect)
	{
	}

	public virtual void ReceiveCompSignal(string signal)
	{
	}

	public virtual void CompExposeData()
	{
	}

	public virtual void CompSpawnSetup()
	{
	}

	public virtual void CompDeSpawn()
	{
	}

	public virtual void CompDestroy(DestroyMode mode = DestroyMode.Vanish)
	{
	}

	public virtual void CompTick()
	{
	}

	public virtual void CompTickRare()
	{
	}

	public virtual void CompApplyDamage(DamageInfo dinfo)
	{
	}

	public virtual void CompDraw()
	{
	}

	public virtual void CompPrintOnto(SectionLayer layer)
	{
	}

	public virtual void CompPrintForPowerGrid(SectionLayer layer)
	{
	}

	public virtual void CompJustSplitOff(Thing piece)
	{
	}

	public virtual IEnumerable<Command> CompGetCommands()
	{
		yield break;
	}

	public virtual string CompInspectString()
	{
		return string.Empty;
	}
}
