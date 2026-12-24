using Verse;

namespace RimWorld;

public class IncidentWorker_RefugeePodCrash : IncidentWorker
{
	private const float FogClearRadius = 4.5f;

	public override bool TryExecute(IncidentParms parms)
	{
		IntVec3 intVec = RCellFinder.RandomDropSpot();
		Find.History.AddGameEvent("RefugeePodCrash".Translate(), GameEventType.BadNonUrgent, sendLetter: true, intVec, string.Empty);
		Faction faction = Find.FactionManager.FirstFactionOfDef(FactionDef.Named("Spacer"));
		Pawn pawn = PawnGenerator.GeneratePawn(PawnKindDef.Named("SpaceRefugee"), faction);
		pawn.healthTracker.ForceIncap();
		DropPodInfo dropPodInfo = new DropPodInfo();
		dropPodInfo.SingleContainedThing = pawn;
		dropPodInfo.openDelay = 180;
		dropPodInfo.leaveSlag = true;
		DropPodUtility.MakeDropPodAt(intVec, dropPodInfo);
		Find.Storyteller.intenderPopulation.Notify_PopulationGainIncident();
		return true;
	}
}
