using Verse;

namespace RimWorld;

public class MapCondition : Saveable
{
	public MapConditionDef def;

	protected int ticksToExpire = 2000;

	public virtual string Label => def.label;

	public bool Expired => ticksToExpire <= 0;

	public MapCondition()
	{
	}

	public MapCondition(MapConditionDef def, int ticksToExpire)
	{
		this.def = def;
		this.ticksToExpire = ticksToExpire;
	}

	public float HeightAt(float width)
	{
		return Text.CalcHeight(Label, width);
	}

	public virtual void ExposeData()
	{
		Scribe_Defs.LookDef(ref def, "def");
		Scribe_Values.LookValue(ref ticksToExpire, "ticksToExpire", 0);
	}

	public virtual void MapConditionTick()
	{
		ticksToExpire--;
	}
}
