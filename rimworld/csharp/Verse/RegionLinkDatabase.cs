using System.Collections.Generic;

namespace Verse;

public static class RegionLinkDatabase
{
	private static Dictionary<ulong, RegionLink> links;

	public static void Reinit()
	{
		links = new Dictionary<ulong, RegionLink>();
	}

	public static RegionLink LinkFrom(EdgeSpan span)
	{
		ulong key = span.UniqueHashCode();
		if (!links.TryGetValue(key, out var value))
		{
			value = new RegionLink();
			value.span = span;
			links.Add(key, value);
		}
		return value;
	}

	public static void Notify_LinkHasNoRegions(RegionLink link)
	{
		links.Remove(link.UniqueHashCode());
	}
}
