using System.Collections.Generic;

namespace Verse;

internal class ThingRequestGroupComparer : IEqualityComparer<ThingRequestGroup>
{
	public static readonly ThingRequestGroupComparer Instance = new ThingRequestGroupComparer();

	public bool Equals(ThingRequestGroup x, ThingRequestGroup y)
	{
		return x == y;
	}

	public int GetHashCode(ThingRequestGroup obj)
	{
		return (int)obj;
	}
}
