namespace Verse;

public abstract class Entity
{
	public abstract string Label { get; }

	public virtual string LabelShort => Label;

	public virtual string LabelMouseover => Label;

	public abstract void SpawnSetup();

	public abstract void DeSpawn();

	public virtual void Tick()
	{
		Log.Error(string.Concat(this, " is calling unimplemented Entity.Tick."));
	}

	public virtual void TickRare()
	{
		Log.Error(string.Concat(this, " is calling unimplemented Entity.TickRare."));
	}

	public override string ToString()
	{
		return Label;
	}
}
