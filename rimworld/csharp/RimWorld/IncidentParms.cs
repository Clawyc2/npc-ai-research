using Verse;

namespace RimWorld;

public class IncidentParms : Saveable
{
	public Thing target;

	public float threatPoints = -1f;

	public IntVec3 spawnCenter = IntVec3.Invalid;

	public Faction faction;

	public bool generateFightersOnly;

	public RaidStyle raidStyle;

	public PawnsArriveMode raidArrivalMode;

	public int raidPodOpenDelay = 140;

	public float raidMaxSquadCost = 99999f;

	public bool raidForceOneIncap;

	public bool raidNeverFleeIndividual;

	public void ExposeData()
	{
		Scribe_References.LookReference(ref target, "target");
		Scribe_Values.LookValue(ref threatPoints, "threatPoints", 0f);
		Scribe_Values.LookValue(ref spawnCenter, "spawnCenter");
		Scribe_References.LookReference(ref faction, "faction");
		Scribe_Values.LookValue(ref generateFightersOnly, "generateFightersOnly", defaultValue: false);
		Scribe_Values.LookValue(ref raidStyle, "raidStyle", RaidStyle.Undecided);
		Scribe_Values.LookValue(ref raidArrivalMode, "raidArrivalMode", PawnsArriveMode.Undecided);
		Scribe_Values.LookValue(ref raidPodOpenDelay, "raidPodOpenDelay", 140);
		Scribe_Values.LookValue(ref raidMaxSquadCost, "raidMaxSquadCost", 0f);
		Scribe_Values.LookValue(ref raidForceOneIncap, "raidForceIncap", defaultValue: false);
	}

	public override string ToString()
	{
		if (target == null && threatPoints < 0f)
		{
			return string.Empty;
		}
		string text = "(";
		if (target != null)
		{
			string text2 = text;
			text = string.Concat(text2, "target=", target, " ");
		}
		if (threatPoints >= 0f)
		{
			string text2 = text;
			text = text2 + "points=" + threatPoints + " ";
		}
		if (raidMaxSquadCost < 9999f)
		{
			text = text + "maxSquadCost=" + raidMaxSquadCost;
		}
		return text + ")";
	}
}
