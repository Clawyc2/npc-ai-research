using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.AI;

namespace RimWorld.SquadAI;

public class State_Siege : State
{
	private const float BaseRadiusMin = 14f;

	private const float BaseRadiusMax = 25f;

	private const int StartBuildingDelay = 450;

	private const float FractionLossesToAssault = 0.4f;

	private IntVec3 siegeCenter;

	private float baseRadius = 16f;

	private float blueprintPoints;

	private float desiredBuilderFraction = 0.5f;

	private List<Blueprint> blueprints = new List<Blueprint>();

	private Dictionary<Pawn, DutyType> rememberedDuties = new Dictionary<Pawn, DutyType>();

	private static readonly FloatRange SurvivalMealCountRangePerRaider = new FloatRange(5f, 8f);

	private static readonly FloatRange BuilderCountFraction = new FloatRange(0.25f, 0.4f);

	public override IntVec3 FlagLoc => siegeCenter;

	public State_Siege()
	{
	}

	public State_Siege(IntVec3 siegeCenter, float blueprintPoints)
	{
		this.siegeCenter = siegeCenter;
		this.blueprintPoints = blueprintPoints;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref siegeCenter, "siegeCenter");
		Scribe_Values.LookValue(ref baseRadius, "baseRadius", 0f);
		Scribe_Values.LookValue(ref blueprintPoints, "blueprintPoints", 0f);
		Scribe_Values.LookValue(ref desiredBuilderFraction, "desiredBuilderFraction", 0f);
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			blueprints.RemoveAll((Blueprint blue) => blue.Destroyed);
		}
		Scribe_Collections.LookList(ref blueprints, "blueprints", LookMode.MapReference);
	}

	public override void Init()
	{
		base.Init();
		baseRadius = Mathf.InverseLerp(14f, 25f, (float)brain.ownedPawns.Count / 50f);
		baseRadius = Mathf.Clamp(baseRadius, 14f, 25f);
		List<Thing> list = new List<Thing>();
		foreach (Blueprint item2 in SiegeBlueprintPlacer.PlaceBlueprints(siegeCenter, brain.faction, blueprintPoints))
		{
			blueprints.Add(item2);
			ThingAmount cost;
			foreach (ThingAmount cost2 in item2.def.entityDefToBuild.costList)
			{
				cost = cost2;
				Thing thing = list.FirstOrDefault((Thing t) => t.def == cost.thingDef);
				if (thing != null)
				{
					thing.stackCount += cost.count;
					continue;
				}
				Thing thing2 = ThingMaker.MakeThing(cost.thingDef);
				thing2.stackCount = cost.count;
				list.Add(thing2);
			}
		}
		foreach (Thing item3 in list)
		{
			item3.stackCount = Mathf.CeilToInt((float)item3.stackCount * Rand.Range(1f, 1.2f));
		}
		List<List<Thing>> list2 = new List<List<Thing>>();
		for (int i = 0; i < list.Count; i++)
		{
			while (list[i].stackCount > list[i].def.stackLimit)
			{
				int num = Mathf.CeilToInt((float)list[i].def.stackLimit * Rand.Range(0.9f, 0.999f));
				Thing thing3 = ThingMaker.MakeThing(list[i].def);
				thing3.stackCount = num;
				list[i].stackCount -= num;
				list.Add(thing3);
			}
		}
		List<Thing> list3 = new List<Thing>();
		for (int j = 0; j < list.Count; j++)
		{
			list3.Add(list[j]);
			if (j % 2 == 1 || j == list.Count - 1)
			{
				list2.Add(list3);
				list3 = new List<Thing>();
			}
		}
		List<Thing> list4 = new List<Thing>();
		ThingDef def = ThingDef.Named("MealSurvivalPack");
		int num2 = Mathf.RoundToInt(SurvivalMealCountRangePerRaider.RandomInRange * (float)brain.ownedPawns.Count);
		for (int k = 0; k < num2; k++)
		{
			Thing item = ThingMaker.MakeThing(def);
			list4.Add(item);
		}
		list2.Add(list4);
		DropPodUtility.DropThingGroupsNear(siegeCenter, list2);
		desiredBuilderFraction = BuilderCountFraction.RandomInRange;
	}

	public override void UpdateAllDuties()
	{
		if (brain.ticksInState < 450)
		{
			foreach (Pawn ownedPawn in brain.ownedPawns)
			{
				SetAsDefender(ownedPawn);
			}
			return;
		}
		rememberedDuties.Clear();
		int num = Mathf.RoundToInt((float)brain.ownedPawns.Count * desiredBuilderFraction);
		if (num <= 0)
		{
			num = 1;
		}
		int num2 = (from b in Find.ListerThings.ThingsInGroup(ThingRequestGroup.BuildingArtificial)
			where b.def.hasInteractionSquare && b.Faction == brain.faction && b.Position.WithinHorizontalDistanceOf(FlagLoc, baseRadius)
			select b).Count();
		if (num < num2)
		{
			num = num2;
		}
		int num3 = 0;
		for (int i = 0; i < brain.ownedPawns.Count; i++)
		{
			Pawn pawn = brain.ownedPawns[i];
			if (pawn.MindState.duty.type == DutyType.Build)
			{
				rememberedDuties.Add(pawn, DutyType.Build);
				SetAsBuilder(pawn);
				num3++;
			}
		}
		int num4 = num - num3;
		for (int j = 0; j < num4; j++)
		{
			if (brain.ownedPawns.Where((Pawn pa) => !rememberedDuties.ContainsKey(pa) && CanBeBuilder(pa)).TryRandomElement(out var foundItem))
			{
				rememberedDuties.Add(foundItem, DutyType.Build);
				SetAsBuilder(foundItem);
				num3++;
			}
		}
		foreach (Pawn item in brain.ownedPawns.Where((Pawn pa) => !rememberedDuties.ContainsKey(pa)))
		{
			SetAsDefender(item);
			rememberedDuties.Add(item, DutyType.Defend);
		}
		if (num3 == 0)
		{
			brain.ReceiveMemo("NoBuilders");
		}
	}

	public override void Notify_PawnLost(Pawn victim, PawnLostCondition cond)
	{
		UpdateAllDuties();
		base.Notify_PawnLost(victim, cond);
	}

	private bool CanBeBuilder(Pawn p)
	{
		if (p.story.WorkTypeIsDisabled(WorkTypeDefOf.Construction) || p.story.WorkTypeIsDisabled(WorkTypeDefOf.Firefighter))
		{
			return false;
		}
		return true;
	}

	private void SetAsBuilder(Pawn p)
	{
		p.MindState.duty = new PawnDuty(DutyType.Build, siegeCenter);
		p.MindState.duty.defendRadius = baseRadius;
		foreach (WorkTypeDef allDef in DefDatabase<WorkTypeDef>.AllDefs)
		{
			if (allDef == WorkTypeDefOf.Construction)
			{
				p.workSettings.SetPriority(allDef, 1);
			}
			else
			{
				p.workSettings.Disable(allDef);
			}
		}
	}

	private void SetAsDefender(Pawn p)
	{
		p.MindState.duty = new PawnDuty(DutyType.Defend, siegeCenter);
		p.MindState.duty.defendRadius = baseRadius;
	}

	public override void StateTick()
	{
		base.StateTick();
		if (brain.ticksInState == 450)
		{
			brain.curState.UpdateAllDuties();
		}
		if (brain.ticksInState > 450 && brain.ticksInState % 500 == 0)
		{
			UpdateAllDuties();
		}
		if (Find.TickManager.tickCount % 500 == 0 && !(from frame in Find.ListerThings.ThingsInGroup(ThingRequestGroup.BuildingFrames)
			where frame.Faction == brain.faction
			select frame).Any() && !blueprints.Where((Blueprint blue) => !blue.Destroyed).Any() && !(from b in Find.ListerThings.ThingsInGroup(ThingRequestGroup.BuildingArtificial)
			where b.Faction == brain.faction && b.def.building.buildingTags.Contains("Artillery")
			select b).Any())
		{
			brain.ReceiveMemo("NoArtillery");
		}
	}

	public void UnclaimBuildings()
	{
		IEnumerable<Thing> enumerable = from b in Find.ListerThings.ThingsInGroup(ThingRequestGroup.BuildingArtificial)
			where b.Faction == brain.faction && b.Position.WithinHorizontalDistanceOf(FlagLoc, baseRadius * 2f)
			select b;
		foreach (Thing item in enumerable)
		{
			item.SetFactionDirect(null);
		}
	}

	public override void Cleanup()
	{
		blueprints.RemoveAll((Blueprint blue) => blue.Destroyed);
		foreach (Blueprint blueprint in blueprints)
		{
			blueprint.CancelBlueprint();
		}
		UnclaimBuildings();
	}
}
