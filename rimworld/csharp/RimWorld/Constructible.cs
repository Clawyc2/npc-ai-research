using System.Collections.Generic;
using Verse;

namespace RimWorld;

public interface Constructible
{
	IEnumerable<ThingAmount> NeededResources();
}
