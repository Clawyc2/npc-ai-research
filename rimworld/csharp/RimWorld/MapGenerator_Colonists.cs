using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public static class MapGenerator_Colonists
{
	private const int NumStartingMealsPerColonist = 6;

	private const int NumStartingMedPacksPerColonist = 6;

	public static void Generate()
	{
		foreach (Pawn colonist in MapInitData.colonists)
		{
			colonist.psychology.thoughts.TryGainThought(ThoughtDef.Named("NewColonyOptimism"));
			colonist.SetFactionDirect(Faction.OfColony);
			colonist.AddAndRemoveComponentsAsAppropriate();
			PawnInventoryGenerator.GiveAppropriateKeysTo(colonist);
		}
		EnsureAllWorkTypesAreAssigned();
		bool startedDirectInEditor = MapInitData.StartedDirectInEditor;
		List<List<Thing>> list = new List<List<Thing>>();
		foreach (Pawn colonist2 in MapInitData.colonists)
		{
			List<Thing> list2 = new List<Thing>();
			list2.Add(colonist2);
			Thing thing = ThingMaker.MakeThing(ThingDef.Named("MealSurvivalPack"));
			thing.stackCount = 6;
			list2.Add(thing);
			Thing thing2 = ThingMaker.MakeThing(ThingDefOf.Medicine);
			thing2.stackCount = 6;
			list2.Add(thing2);
			list.Add(list2);
		}
		List<ThingDef> list3 = new List<ThingDef>();
		list3.Add(ThingDef.Named("Gun_LeeEnfield"));
		list3.Add(ThingDef.Named("Gun_Pistol"));
		list3.Add(ThingDef.Named("Gun_Pistol"));
		List<ThingDef> list4 = list3;
		int num = 0;
		foreach (ThingDef item in list4)
		{
			Thing thing3 = ThingMaker.MakeThing(item);
			thing3.SetFactionDirect(Faction.OfColony);
			list[num].Add(thing3);
			num++;
			if (num >= list.Count)
			{
				num = 0;
			}
		}
		bool canInstaDropDuringInit = startedDirectInEditor;
		DropPodUtility.DropThingGroupsNear(MapGenerator.PlayerStartSpot, list, 110, canInstaDropDuringInit, leaveSlag: true);
	}

	private static void EnsureAllWorkTypesAreAssigned()
	{
		WorkTypeDef w;
		foreach (WorkTypeDef allDef in DefDatabase<WorkTypeDef>.AllDefs)
		{
			w = allDef;
			if (!MapInitData.colonists.Any((Pawn col) => col.workSettings.WorkIsActive(w)) && MapInitData.colonists.Where((Pawn col) => !col.story.WorkTypeIsDisabled(w)).TryRandomElement(out var foundItem))
			{
				foundItem.workSettings.SetPriority(w, 4);
			}
		}
	}
}
