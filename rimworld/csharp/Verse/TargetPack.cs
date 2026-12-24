namespace Verse;

public struct TargetPack
{
	private Thing thingInt;

	private IntVec3 locInt;

	public Thing Thing => thingInt;

	public IntVec3 Loc
	{
		get
		{
			if (Thing != null)
			{
				return Thing.Position;
			}
			return locInt;
		}
		set
		{
			locInt = value;
		}
	}

	public bool ThingDestroyed => Thing != null && Thing.Destroyed;

	public bool HasThing => Thing != null;

	public bool Valid => thingInt != null || locInt.IsValid;

	public static TargetPack NullThing => new TargetPack(null);

	public static TargetPack Invalid => new TargetPack(IntVec3.Invalid);

	public TargetPack(Thing thing)
	{
		thingInt = thing;
		locInt = IntVec3.Invalid;
	}

	public TargetPack(IntVec3 loc)
	{
		thingInt = null;
		locInt = loc;
	}

	public override string ToString()
	{
		if (Thing != null)
		{
			return Thing.ThingID;
		}
		return Loc.ToString();
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (!(obj is TargetPack targetPack))
		{
			return false;
		}
		return this == targetPack;
	}

	public override int GetHashCode()
	{
		if (thingInt != null)
		{
			return thingInt.GetHashCode();
		}
		return locInt.GetHashCode();
	}

	public static implicit operator TargetPack(Thing t)
	{
		return new TargetPack(t);
	}

	public static implicit operator TargetPack(IntVec3 vec)
	{
		return new TargetPack(vec);
	}

	public static bool operator ==(TargetPack a, TargetPack b)
	{
		if (a.Thing != null || b.Thing != null)
		{
			return a.Thing == b.Thing;
		}
		return a.locInt == b.locInt;
	}

	public static bool operator !=(TargetPack a, TargetPack b)
	{
		if (a.Thing != null || b.Thing != null)
		{
			return a.Thing != b.Thing;
		}
		return a.locInt != b.locInt;
	}
}
