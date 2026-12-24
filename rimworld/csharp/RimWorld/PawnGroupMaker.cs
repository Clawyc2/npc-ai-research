using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public static class PawnGroupMaker
{
	private static List<Pawn> makingPawns = new List<Pawn>();

	public static IEnumerable<Pawn> MakingPawns => makingPawns;

	public static IEnumerable<Pawn> GenerateArrivingPawns(IncidentParms parms, Faction raidFaction, bool warnOnZeroResults = true)
	{
		if (raidFaction.def.spawnGroups == null)
		{
			Log.Error(string.Concat("Faction ", raidFaction, " of def ", raidFaction.def, " has no spawnGroups. Returning single drifter."));
			yield return PawnGenerator.GeneratePawn("Drifter", raidFaction);
			yield break;
		}
		float initialPoints = parms.threatPoints;
		float pointsLeft = parms.threatPoints;
		List<SpawnGroup> chosenGroups = new List<SpawnGroup>();
		IncidentParms parms2 = default(IncidentParms);
		while (true)
		{
			IEnumerable<SpawnGroup> allowedGroups = raidFaction.def.spawnGroups.Where((SpawnGroup group) => pointsLeft >= group.Cost && group.Cost <= parms2.raidMaxSquadCost);
			if (parms.generateFightersOnly)
			{
				allowedGroups = allowedGroups.Where((SpawnGroup group) => !group.kinds.Any((PawnKindDef ki) => !ki.isFighter));
			}
			if (!allowedGroups.Any())
			{
				break;
			}
			float suppressPawnCountNeed2 = Mathf.InverseLerp(300f, 900f, initialPoints);
			suppressPawnCountNeed2 = Mathf.Clamp(suppressPawnCountNeed2, 0f, 0.7f);
			Func<SpawnGroup, float> adjustedSelectionWeight = delegate(SpawnGroup gr)
			{
				float num = gr.selectionWeight;
				if (suppressPawnCountNeed2 > 0f)
				{
					float num2 = gr.Cost / (float)gr.kinds.Count;
					float to = num * num2;
					num = Mathf.Lerp(num, to, suppressPawnCountNeed2);
				}
				return num;
			};
			SpawnGroup newlyChosenSquad = allowedGroups.RandomElementByWeight(adjustedSelectionWeight);
			chosenGroups.Add(newlyChosenSquad);
			pointsLeft -= newlyChosenSquad.Cost;
		}
		if (chosenGroups.Count == 0)
		{
			if (warnOnZeroResults)
			{
				Log.Warning(string.Concat("Tried to generate arriving pawns for ", raidFaction, " with ", parms.threatPoints, " points and got no pawns. Defaulting to a single random cheap group."));
			}
			IEnumerable<SpawnGroup> cheapGroups = raidFaction.def.spawnGroups.Where((SpawnGroup gr) => gr.Cost < 150f);
			if (!cheapGroups.Any())
			{
				cheapGroups = raidFaction.def.spawnGroups;
			}
			SpawnGroup cheapGroup = cheapGroups.RandomElement();
			chosenGroups.Add(cheapGroup);
		}
		bool forceIncapDone = false;
		foreach (SpawnGroup squad in chosenGroups)
		{
			for (int i = 0; i < squad.kinds.Count; i++)
			{
				Pawn newPawn = PawnGenerator.GeneratePawn(squad.kinds[i], raidFaction);
				if (newPawn.story != null && newPawn.story.WorkTagIsDisabled(WorkTags.Violent))
				{
					i--;
					continue;
				}
				if (parms.raidForceOneIncap && !forceIncapDone)
				{
					newPawn.healthTracker.forceIncap = true;
					forceIncapDone = true;
				}
				makingPawns.Add(newPawn);
				yield return newPawn;
			}
		}
		makingPawns.Clear();
	}
}
