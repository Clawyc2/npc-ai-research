using System.Linq;
using Verse;

namespace RimWorld;

public class Alert_NeedDump : Alert
{
	public override string FullExplanation => "NeedDumpDesc".Translate(JunkNeedingHaul.Label);

	private Thing JunkNeedingHaul
	{
		get
		{
			Thing thing = (from d in Find.DesignationManager.allDesignations
				where d.def == DesignationDefOf.Haul
				select d.target.Thing into h
				where h.def.eType == EntityType.Chunk
				select h).FirstOrDefault();
			if (thing == null)
			{
				return null;
			}
			foreach (Zone_Stockpile item in Find.ZoneManager.ZonesOfType<Zone_Stockpile>())
			{
				Zone_Stockpile zone_Stockpile = item as Zone_Stockpile;
				if (zone_Stockpile.settings.AllowedToAccept(thing))
				{
					return null;
				}
			}
			return thing;
		}
	}

	public override AlertReport Report
	{
		get
		{
			Thing junkNeedingHaul = JunkNeedingHaul;
			if (junkNeedingHaul == null)
			{
				return false;
			}
			return junkNeedingHaul;
		}
	}

	public Alert_NeedDump()
	{
		priority = AlertPriority.Medium;
		baseLabel = "NeedDump".Translate();
	}
}
