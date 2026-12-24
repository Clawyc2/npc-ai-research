using System.Collections.Generic;

namespace Verse;

internal class FastEntityTypeComparer : IEqualityComparer<EntityType>
{
	public static readonly FastEntityTypeComparer Instance = new FastEntityTypeComparer();

	public bool Equals(EntityType x, EntityType y)
	{
		return x == y;
	}

	public int GetHashCode(EntityType obj)
	{
		return (int)obj;
	}
}
