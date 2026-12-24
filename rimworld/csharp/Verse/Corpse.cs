using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;

namespace Verse;

public class Corpse : ThingWithComponents, ThoughtGiver, Strippable
{
	public const float BaseButcherProductAmount = 90f;

	public Pawn sourcePawn;

	private int timeOfDeath = -1000;

	public int Age => Find.TickManager.tickCount - timeOfDeath;

	public override string Label => sourcePawn.Label + " (dead)";

	public bool AnythingToStrip()
	{
		if (this.IsBuried())
		{
			return false;
		}
		return sourcePawn.AnythingToStrip();
	}

	public void Strip()
	{
		if (sourcePawn.equipment != null)
		{
			sourcePawn.equipment.DropAllEquipment(base.Position, forbid: false);
		}
		if (sourcePawn.apparel != null)
		{
			sourcePawn.apparel.DropAllApparel(base.Position, forbid: false);
		}
		if (sourcePawn.inventory != null)
		{
			sourcePawn.inventory.DropAll(base.Position);
		}
	}

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		if (timeOfDeath < 0)
		{
			timeOfDeath = Find.TickManager.tickCount;
		}
		sourcePawn.rotation = IntRot.south;
		sourcePawn.prisoner = null;
		sourcePawn.jobs = null;
		sourcePawn.thinker = null;
		sourcePawn.pather = null;
	}

	public IEnumerable<Thing> ButcherProducts(Pawn butcher, float efficiency)
	{
		SkillDef skillLearned = ((!sourcePawn.RaceProps.isFlesh) ? SkillDefOf.Crafting : SkillDefOf.Cooking);
		butcher.skills.Learn(skillLearned, 150f * sourcePawn.def.race.bodySize);
		if (sourcePawn.RaceProps.isFlesh)
		{
			FilthMaker.MakeFilth(butcher.Position, ThingDef.Named("FilthBlood"), sourcePawn.Label);
		}
		if (sourcePawn.RaceProps.humanoid)
		{
			butcher.psychology.thoughts.TryGainThought(ThoughtDef.Named("ButcheredHumanoidCorpse"));
		}
		Thing meat = ThingMaker.MakeThing(sourcePawn.def.race.meatDef);
		meat.stackCount = Mathf.RoundToInt(sourcePawn.def.race.MeatAmount * efficiency);
		yield return meat;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref timeOfDeath, "timeOfDeath", 0);
		Scribe_Deep.LookDeep(ref sourcePawn, "sourcePawn");
	}

	public override void DrawAt(Vector3 drawLoc)
	{
		Building building = this.StoringBuilding();
		if (building != null && building.def == ThingDefOf.Grave)
		{
			return;
		}
		BodyDrawType bodyDrawType = BodyDrawType.Normal;
		CompRottable comp = GetComp<CompRottable>();
		if (comp != null)
		{
			if (comp.Stage == RotStage.Rotting)
			{
				bodyDrawType = BodyDrawType.Rotting;
			}
			else if (comp.Stage == RotStage.Dessicated)
			{
				bodyDrawType = BodyDrawType.Dessicated;
			}
		}
		sourcePawn.drawer.renderer.RenderPawnAt(drawLoc, bodyDrawType);
	}

	public Thought GiveObservedThought()
	{
		if (!sourcePawn.RaceProps.humanoid)
		{
			return null;
		}
		Thing thing = this.StoringBuilding();
		if (thing == null)
		{
			bool flag = false;
			CompRottable comp = GetComp<CompRottable>();
			if (comp != null && comp.Stage != 0)
			{
				flag = true;
			}
			if (flag)
			{
				return new Thought_Observation(ThoughtDef.Named("ObservedLayingRottingCorpse"), this);
			}
			return new Thought_Observation(ThoughtDef.Named("ObservedLayingCorpse"), this);
		}
		if (thing.def.defName == "GibbetCage")
		{
			if (sourcePawn.Faction == Faction.OfColony)
			{
				return new Thought_Observation(ThoughtDef.Named("ObservedGibbetCageFullColonist"), this);
			}
			return new Thought_Observation(ThoughtDef.Named("ObservedGibbetCageFullStranger"), this);
		}
		return null;
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (sourcePawn.Faction != null)
		{
			stringBuilder.AppendLine("Faction".Translate() + ": " + sourcePawn.Faction);
		}
		stringBuilder.AppendLine("DeadTime".Translate(Age.TickstoDaysString()));
		stringBuilder.AppendLine(base.GetInspectString());
		return stringBuilder.ToString();
	}
}
