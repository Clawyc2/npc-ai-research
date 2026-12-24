using System;
using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public class Building_CommsConsole : Building
{
	private CompPowerTrader powerComp;

	public bool CanUseCommsNow
	{
		get
		{
			if (Find.MapConditionManager.ConditionIsActive(MapConditionDefOf.SolarFlare))
			{
				return false;
			}
			return powerComp.PowerOn;
		}
	}

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		powerComp = GetComp<CompPowerTrader>();
		Find.ConceptTracker.TeachOpportunity(ConceptDefOf.BuildOrbitalTradeBeacon, OpportunityType.GoodToKnow);
		Find.ConceptTracker.TeachOpportunity(ConceptDefOf.OpeningComms, OpportunityType.GoodToKnow);
	}

	private void UseAct(Pawn myPawn, ICommunicable commTarget)
	{
		Job job = new Job(JobDefOf.UseCommsConsole, new TargetPack(this));
		job.commTarget = commTarget;
		myPawn.playerController.TakeOrderedJob(job);
		KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.OpeningComms, KnowledgeAmount.Total);
	}

	public override IEnumerable<FloatMenuOption> GetFloatMenuChoicesFor(Pawn myPawn)
	{
		if (!myPawn.CanReserve(this, ReservationType.Use))
		{
			FloatMenuOption item = new FloatMenuOption("CannotUseReserved".Translate(), null);
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			list.Add(item);
			return list;
		}
		if (!myPawn.CanReach(this, PathMode.InteractionSquare))
		{
			FloatMenuOption item2 = new FloatMenuOption("CannotUseNoPath".Translate(), null);
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			list.Add(item2);
			return list;
		}
		if (Find.MapConditionManager.ConditionIsActive(MapConditionDefOf.SolarFlare))
		{
			FloatMenuOption item3 = new FloatMenuOption("CannotUseSolarFlare".Translate(), null);
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			list.Add(item3);
			return list;
		}
		if (!powerComp.PowerOn)
		{
			FloatMenuOption item4 = new FloatMenuOption("CannotUseNoPower".Translate(), null);
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			list.Add(item4);
			return list;
		}
		if (!CanUseCommsNow)
		{
			Log.Error(string.Concat(myPawn, " could not use comm console for unknown reason."));
			FloatMenuOption item5 = new FloatMenuOption("Cannot use now", null);
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			list.Add(item5);
			return list;
		}
		IEnumerable<ICommunicable> enumerable = Find.VisitorManager.passingShips.Cast<ICommunicable>().Concat(Find.FactionManager.AllFactionsInViewOrder.Cast<ICommunicable>());
		List<FloatMenuOption> list2 = new List<FloatMenuOption>();
		foreach (ICommunicable commTarget in enumerable)
		{
			if (commTarget == Faction.OfColony)
			{
				continue;
			}
			ICommunicable localCommTarget = commTarget;
			Action action = delegate
			{
				ICommunicable commTarget2 = localCommTarget;
				if (commTarget is TradeShip && !Find.ListerBuildings.AllBuildingsColonistOfClass<Building_OrbitalTradeBeacon>().Any())
				{
					Messages.Message("MessageNeedBeaconToTradeWithShip".Translate());
				}
				else
				{
					Job newJob = new Job(JobDefOf.UseCommsConsole, new TargetPack(this))
					{
						commTarget = commTarget2
					};
					myPawn.playerController.TakeOrderedJob(newJob);
					KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.OpeningComms, KnowledgeAmount.Total);
				}
			};
			list2.Add(new FloatMenuOption("CallOnRadio".Translate(localCommTarget.GetLabel()), action));
		}
		return list2;
	}
}
