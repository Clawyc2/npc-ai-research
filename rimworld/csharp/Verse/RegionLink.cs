using System.Linq;

namespace Verse;

public class RegionLink
{
	public Region[] regions = new Region[2];

	public EdgeSpan span;

	public Region RegionA
	{
		get
		{
			return regions[0];
		}
		set
		{
			regions[0] = value;
		}
	}

	public Region RegionB
	{
		get
		{
			return regions[1];
		}
		set
		{
			regions[1] = value;
		}
	}

	public void Register(Region reg)
	{
		if (regions[0] == reg || regions[1] == reg)
		{
			Log.Error("Tried to double-registering region " + reg.id + " in " + this);
		}
		else if (RegionA == null || !RegionA.valid)
		{
			RegionA = reg;
		}
		else if (RegionB == null || !RegionB.valid)
		{
			RegionB = reg;
		}
		else
		{
			Log.Error(string.Concat("Could not register region ", reg, " in link ", this, ": > 2 regions on link!"));
		}
	}

	public void Deregister(Region reg)
	{
		if (RegionA == reg)
		{
			RegionA = null;
			if (RegionB == null)
			{
				RegionLinkDatabase.Notify_LinkHasNoRegions(this);
			}
		}
		else if (RegionB == reg)
		{
			RegionB = null;
			if (RegionA == null)
			{
				RegionLinkDatabase.Notify_LinkHasNoRegions(this);
			}
		}
	}

	public ulong UniqueHashCode()
	{
		return span.UniqueHashCode();
	}

	public override string ToString()
	{
		string text = GenText.ToCommaList(from r in regions
			where r != null
			select r.id.ToString());
		string text2 = "span=" + span.ToString() + " hash=" + UniqueHashCode();
		return "(" + text2 + ", regions=" + text + ")";
	}
}
