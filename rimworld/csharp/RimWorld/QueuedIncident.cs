using UnityEngine;
using Verse;

namespace RimWorld;

public class QueuedIncident : Saveable
{
	public IncidentDef def;

	public int occurTick;

	public IncidentParms parms = new IncidentParms();

	public QueuedIncident()
	{
	}

	public QueuedIncident(IncidentDef def, IncidentParms parms = null)
	{
		this.def = def;
		int num = Mathf.RoundToInt(Rand.Range(0.05f, 0.95f) * 5000f);
		occurTick = Find.TickManager.tickCount + num;
		if (parms != null)
		{
			this.parms = parms;
		}
	}

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref def, "def");
		Scribe_Values.LookValue(ref occurTick, "occurTick", 0);
		Scribe_Deep.LookDeep(ref parms, "parms");
	}

	public override string ToString()
	{
		string text = occurTick.TicksToDays().ToString("#####0.0") + "d";
		string text2 = def.ToString();
		text2 = text2.PadRight(17);
		string text3 = text + ": " + text2;
		if (parms != null)
		{
			text3 = text3 + " " + parms.ToString();
		}
		return text3;
	}
}
