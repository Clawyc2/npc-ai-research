using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.AI;

namespace RimWorld;

public class Faction : ICommunicable, LoadReferenceable, Saveable
{
	private const float InitialHostileThreshold = -40f;

	private const float BecomeHostileThreshold = -80f;

	private const float BecomeNeutralThreshold = 0f;

	public const float GoodwillScale = 100f;

	private const float GoodwillLossPerDamage = 1.3f;

	public FactionDef def;

	public string name = "Unnamed faction";

	public int randomKey;

	private List<FactionRelation> relations = new List<FactionRelation>();

	public float ColonyGoodwill => GoodwillWith(OfColony);

	public static Faction OfColony => Find.FactionManager.ColonyFaction;

	public static Faction OfMechanoids => Find.FactionManager.FirstFactionOfDef(FactionDef.Named("Mechanoid"));

	public Faction()
	{
		randomKey = Rand.Range(0, int.MaxValue);
	}

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref def, "def");
		Scribe_Values.LookValue(ref name, "name");
		Scribe_Collections.LookList(ref relations, "relations", LookMode.Deep);
	}

	public void FactionTick()
	{
		if (Find.TickManager.tickCount % 1000 == 0 && this != OfColony)
		{
			if (ColonyGoodwill < def.naturalColonyGoodwill.min)
			{
				AffectGoodwillWith(OfColony, def.goodwillDailyGain * 0f);
			}
			else if (ColonyGoodwill > def.naturalColonyGoodwill.max)
			{
				AffectGoodwillWith(OfColony, (0f - def.goodwillDailyFall) * 0f);
			}
		}
	}

	public void TryMakeInitialRelationsWith(Faction other)
	{
		if (RelationWith(other) == null)
		{
			float a = def.startingGoodwill.RandomInRange;
			if (this == OfColony)
			{
				a = 100f;
			}
			float b = other.def.startingGoodwill.RandomInRange;
			if (other == OfColony)
			{
				b = 100f;
			}
			float num = Mathf.Min(a, b);
			FactionRelation factionRelation = new FactionRelation();
			factionRelation.other = other;
			factionRelation.goodwill = num;
			factionRelation.hostile = num < -40f;
			relations.Add(factionRelation);
			FactionRelation factionRelation2 = new FactionRelation();
			factionRelation2.other = this;
			factionRelation2.goodwill = num;
			factionRelation2.hostile = num < -40f;
			other.relations.Add(factionRelation2);
		}
	}

	public FactionRelation RelationWith(Faction other)
	{
		if (other == this)
		{
			Log.Error(string.Concat("Calling for relations between faction ", this, " and itself."));
			return new FactionRelation();
		}
		for (int i = 0; i < relations.Count; i++)
		{
			if (relations[i].other == other)
			{
				return relations[i];
			}
		}
		return null;
	}

	public float GoodwillWith(Faction other)
	{
		return RelationWith(other).goodwill;
	}

	public void AffectGoodwillWith(Faction other, float goodwillChange)
	{
		if (def.hidden || other.def.hidden)
		{
			return;
		}
		float value = GoodwillWith(other) + goodwillChange;
		FactionRelation factionRelation = RelationWith(other);
		factionRelation.goodwill = Mathf.Clamp(value, -100f, 100f);
		if (!this.IsHostileToward(other) && GoodwillWith(other) < -80f)
		{
			SetHostileTo(other, hostile: true);
			if (Find.TickManager.tickCount > 100 && other == OfColony)
			{
				Find.History.AddGameEvent("RelationsBrokenDown".Translate(name), GameEventType.BadNonUrgent, sendLetter: true, string.Empty);
			}
		}
		if (this.IsHostileToward(other) && GoodwillWith(other) > 0f)
		{
			SetHostileTo(other, hostile: false);
			if (Find.TickManager.tickCount > 100 && other == OfColony)
			{
				Find.History.AddGameEvent("RelationsWarmed".Translate(name), GameEventType.BadNonUrgent, sendLetter: true, string.Empty);
			}
		}
	}

	public void SetHostileTo(Faction other, bool hostile)
	{
		if (def.hidden || other.def.hidden)
		{
			return;
		}
		FactionRelation factionRelation = RelationWith(other);
		if (hostile)
		{
			if (!factionRelation.hostile)
			{
				other.RelationWith(this).hostile = true;
				factionRelation.hostile = true;
				if (factionRelation.goodwill > -80f)
				{
					factionRelation.goodwill = -80f;
				}
			}
		}
		else if (factionRelation.hostile)
		{
			other.RelationWith(this).hostile = false;
			factionRelation.hostile = false;
			if (factionRelation.goodwill < 0f)
			{
				factionRelation.goodwill = 0f;
			}
		}
		List<Pawn> list = Find.ListerPawns.AllPawns.Where((Pawn pa) => pa.Faction == this || pa.Faction == other).ToList();
		foreach (Pawn item in list)
		{
			Find.ListerPawns.UpdateRegistryForPawn(item);
		}
	}

	public void Notify_MemberTookDamage(Pawn member, DamageInfo dinfo)
	{
		if (dinfo.Instigator != null && dinfo.Instigator.Faction != null && !this.IsHostileToward(dinfo.Instigator.Faction) && member.MindState.Sanity != SanityState.Psychotic && (!(dinfo.Instigator is Pawn pawn) || pawn.MindState.Sanity != SanityState.Psychotic))
		{
			float num = Mathf.Min(100, dinfo.Amount);
			float goodwillChange = -1.3f * num;
			if (dinfo.Instigator.Faction == OfColony && this != OfColony)
			{
				AffectGoodwillWith(dinfo.Instigator.Faction, goodwillChange);
			}
		}
	}

	public void Notify_MemberCaptured(Pawn member, Faction capturingFaction)
	{
		if (capturingFaction != this && !this.IsHostileToward(capturingFaction) && !member.Faction.def.hidden && !capturingFaction.def.hidden)
		{
			SetHostileTo(capturingFaction, hostile: true);
			Find.History.AddGameEvent("RelationsBrokenCapture".Translate(member, name), GameEventType.BadNonUrgent, sendLetter: true, member, string.Empty);
		}
	}

	public string GetLabel()
	{
		return name;
	}

	public string GetInfoText()
	{
		string label = def.label;
		string text = label;
		label = text + "\n" + "ColonyGoodwill".Translate() + ": " + ColonyGoodwill.ToString("###0");
		if (this.IsHostileToward(OfColony))
		{
			return label + "\n" + "Hostile".Translate();
		}
		return label + "\n" + "Neutral".Translate();
	}

	public void TryOpenComms(Pawn negotiator)
	{
		Find.UIMapRoot.layers.Add(new Dialog_Negotiation(negotiator, this, FactionDialogMaker.FactionDialogFor(negotiator, this)));
	}

	public string GetUniqueLoadID()
	{
		return name;
	}

	public override string ToString()
	{
		return name;
	}
}
