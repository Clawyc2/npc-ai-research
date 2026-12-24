using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public static class FactionDialogMaker
{
	private const float MinRelationsToCommunicate = -70f;

	private const float MinRelationsFriendly = 40f;

	private const int GiftSilverAmount = 300;

	private const float GiftSilverGoodwillChange = 12f;

	private const float MilitaryAidRelsChange = -25f;

	private static DiaNode root;

	private static Pawn negotiator;

	private static Faction faction;

	public static DiaNode FactionDialogFor(Pawn negotiator, Faction faction)
	{
		FactionDialogMaker.negotiator = negotiator;
		FactionDialogMaker.faction = faction;
		if (faction.ColonyGoodwill < -70f)
		{
			root = new DiaNode("FactionGreetingHostile".Translate(faction.name));
		}
		else if (faction.ColonyGoodwill < 40f)
		{
			string baseText = "FactionGreetingWary".Translate(faction.name, negotiator.LabelShort);
			baseText = GenText.TextAdjustedFor(negotiator, baseText);
			root = new DiaNode(baseText);
			root.options.Add(OfferGiftOption());
		}
		else
		{
			root = new DiaNode("FactionGreetingWarm".Translate(faction.name, negotiator.LabelShort));
			root.options.Add(OfferGiftOption());
			root.options.Add(RequestMilitaryAidOption());
		}
		if (Prefs.DevMode)
		{
			foreach (DiaOption item in DebugOptions())
			{
				root.options.Add(item);
			}
		}
		DiaOption diaOption = new DiaOption("(" + "Disconnect".Translate() + ")");
		diaOption.resolveTree = true;
		root.options.Add(diaOption);
		return root;
	}

	private static IEnumerable<DiaOption> DebugOptions()
	{
		yield return new DiaOption("(Debug) Goodwill +10")
		{
			action = delegate
			{
				faction.AffectGoodwillWith(Faction.OfColony, 10f);
			},
			linkLateBind = () => FactionDialogFor(negotiator, faction)
		};
		yield return new DiaOption("(Debug) Goodwill -10")
		{
			action = delegate
			{
				faction.AffectGoodwillWith(Faction.OfColony, -10f);
			},
			linkLateBind = () => FactionDialogFor(negotiator, faction)
		};
	}

	private static DiaOption OfferGiftOption()
	{
		int num = TradeUtility.AllLaunchableThings.Where((Thing t) => t.def == ThingDefOf.Silver).Sum((Thing t) => t.stackCount);
		if (num < 300)
		{
			DiaOption diaOption = new DiaOption("OfferGift".Translate() + " (" + "NeedSilverLaunchable".Translate(300) + ")");
			diaOption.Disable("NotEnoughSilver".Translate());
			return diaOption;
		}
		float goodwillDelta = 12f * SkillNeedDef.Named("GiftImpact").FactorFor(negotiator);
		DiaOption diaOption2 = new DiaOption("OfferGift".Translate() + " (" + "SilverForGoodwill".Translate(300, goodwillDelta.ToString("#####0")) + ")");
		diaOption2.action = delegate
		{
			GenResourceTransfer.SendResources(ThingDefOf.Silver, 300, null);
			faction.AffectGoodwillWith(Faction.OfColony, goodwillDelta);
		};
		string text = "SilverGiftSent".Translate(faction.name, Mathf.RoundToInt(goodwillDelta));
		DiaNode diaNode = new DiaNode(text);
		diaNode.options.Add(OKToRoot());
		diaOption2.link = diaNode;
		return diaOption2;
	}

	private static DiaOption RequestMilitaryAidOption()
	{
		DiaOption diaOption = new DiaOption("RequestMilitaryAid".Translate(-25f));
		if (Find.ListerPawns.PawnsHostileToColony.Any() && !Find.ListerPawns.PawnsHostileToColony.Any((Pawn p) => p.Faction != null && p.Faction.IsHostileToward(faction)))
		{
			IEnumerable<Faction> source = (from pa in Find.ListerPawns.PawnsHostileToColony
				select pa.Faction into fa
				where fa != null && !fa.IsHostileToward(faction)
				select fa).Distinct();
			DiaNode diaNode = new DiaNode("MilitaryAidConfirmMutualEnemy".Translate(faction.name, GenText.ToCommaList(source.Select((Faction fa) => fa.name))));
			DiaOption diaOption2 = new DiaOption("CallConfirm".Translate());
			diaOption2.action = CallForAid;
			diaOption2.link = FightersSent();
			DiaOption diaOption3 = new DiaOption("CallCancel".Translate());
			diaOption3.linkLateBind = ResetToRoot();
			diaNode.options.Add(diaOption2);
			diaNode.options.Add(diaOption3);
			diaOption.link = diaNode;
		}
		else
		{
			diaOption.action = CallForAid;
			diaOption.link = FightersSent();
		}
		return diaOption;
	}

	private static DiaNode FightersSent()
	{
		DiaNode diaNode = new DiaNode("MilitaryAidSent".Translate(faction.name));
		diaNode.options.Add(OKToRoot());
		return diaNode;
	}

	private static void CallForAid()
	{
		faction.AffectGoodwillWith(Faction.OfColony, -25f);
		IncidentParms incidentParms = new IncidentParms();
		incidentParms.faction = faction;
		incidentParms.threatPoints = Rand.Range(150, 400);
		DefDatabase<IncidentDef>.GetNamed("RaidFriendly").Worker.TryExecute(incidentParms);
	}

	private static DiaOption OKToRoot()
	{
		DiaOption diaOption = new DiaOption("OK".Translate());
		diaOption.linkLateBind = ResetToRoot();
		return diaOption;
	}

	private static Func<DiaNode> ResetToRoot()
	{
		return () => FactionDialogFor(negotiator, faction);
	}
}
