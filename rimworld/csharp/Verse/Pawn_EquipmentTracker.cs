using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;

namespace Verse;

public class Pawn_EquipmentTracker : Saveable
{
	private const int MaxNumSecondaries = 2;

	private Pawn pawn;

	public Equipment primary;

	public List<Equipment> secondaries = new List<Equipment>();

	public IEnumerable<Equipment> AllEquipment
	{
		get
		{
			if (primary != null)
			{
				yield return primary;
			}
			for (int i = 0; i < secondaries.Count; i++)
			{
				yield return secondaries[i];
			}
		}
	}

	public IEnumerable<Verb> AllEquipmentVerbs
	{
		get
		{
			foreach (Equipment eq in AllEquipment)
			{
				foreach (Verb allVerb in eq.AllVerbs)
				{
					yield return allVerb;
				}
			}
		}
	}

	public Pawn_EquipmentTracker(Pawn newPawn)
	{
		pawn = newPawn;
	}

	public void ExposeData()
	{
		Scribe_Deep.LookDeep(ref primary, "primary");
		Scribe_Collections.LookList(ref secondaries, "secondaries", LookMode.Deep);
		if (Scribe.mode != LoadSaveMode.LoadingVars)
		{
			return;
		}
		foreach (Equipment item in AllEquipment)
		{
			item.InitVerb();
			item.verb.owner = pawn;
			item.verb.equipment = item;
		}
	}

	public void EquipmentTrackerTick()
	{
		foreach (Equipment item in AllEquipment)
		{
			foreach (Verb allVerb in item.AllVerbs)
			{
				allVerb.VerbTick();
			}
		}
	}

	public bool HasAnything()
	{
		return AllEquipment.Any();
	}

	public void MakeRoomFor(Equipment eq)
	{
		if (eq.def.equipmentType == EquipmentType.Primary && primary != null)
		{
			if (TryDropEquipment(primary, out var resultingEq, pawn.Position))
			{
				resultingEq.SetForbidden(value: false);
			}
			else
			{
				Log.Error(string.Concat(pawn, " couldn't make room for equipment ", eq));
			}
		}
		if (eq.def.equipmentType == EquipmentType.Secondary && secondaries.ToList().Count >= 2)
		{
			if (TryDropEquipment(secondaries.Last(), out var resultingEq2, pawn.Position))
			{
				resultingEq2.SetForbidden(value: false);
			}
			else
			{
				Log.Error(string.Concat(pawn, " couldn't make room for equipment ", eq));
			}
		}
	}

	public bool TryDropEquipment(Equipment eq, out Equipment resultingEq, IntVec3 pos, bool forbid = true)
	{
		if (!AllEquipment.Contains(eq))
		{
			Log.Warning(pawn.Label + " tried to drop equipment he didn't have: " + eq);
			resultingEq = null;
			return false;
		}
		if (primary == eq)
		{
			primary = null;
		}
		else
		{
			secondaries.Remove(eq);
		}
		Thing resultingThing = null;
		bool result = GenThing.TryDropAndSetForbidden(eq, pos, ThingPlaceMode.Near, out resultingThing, forbid);
		resultingEq = resultingThing as Equipment;
		return result;
	}

	public void DropAllEquipment(IntVec3 pos, bool forbid = true)
	{
		Equipment resultingEq;
		if (primary != null)
		{
			TryDropEquipment(primary, out resultingEq, pos, forbid);
		}
		while (secondaries.Any())
		{
			TryDropEquipment(secondaries.First(), out resultingEq, pos, forbid);
		}
	}

	public void AddEquipment(Equipment newEq)
	{
		SlotGroupUtility.Notify_TakingThing(newEq);
		if (AllEquipment.Where((Equipment eq) => eq.def == newEq.def).Any())
		{
			Log.Error(string.Concat("Pawn ", pawn.Label, " got ability ", newEq, " while already having it."));
		}
		else if (newEq.def.equipmentType == EquipmentType.Primary && primary != null)
		{
			Log.Error(string.Concat("Pawn ", pawn.Label, " got primary ability ", newEq, " while already having primary ability ", primary));
		}
		else if (newEq.def.equipmentType == EquipmentType.Secondary && secondaries.Count() >= 2)
		{
			Log.Error(string.Concat("Pawn ", pawn.Label, " got secondary ability ", newEq, " while already having the max number of secondaries."));
		}
		else
		{
			if (newEq.def.equipmentType == EquipmentType.Primary)
			{
				primary = newEq;
			}
			else
			{
				secondaries.Add(newEq);
			}
			newEq.InitVerb();
			newEq.verb.owner = pawn;
			newEq.verb.Notify_PickedUp();
		}
	}

	public IEnumerable<Command> GetEquipmentCommands()
	{
		int ind = 0;
		foreach (Equipment equipment in AllEquipment)
		{
			foreach (Verb verb in equipment.AllVerbs)
			{
				if (verb.verbProps.hasStandardCommand)
				{
					Command_Verb newOpt = new Command_Verb
					{
						defaultDesc = equipment.Label + ": " + equipment.def.description,
						icon = equipment.def.uiIcon,
						verb = verb
					};
					if (verb.owner.Faction != Faction.OfColony)
					{
						newOpt.Disable("Cannot order non-controlled units.");
					}
					switch (ind)
					{
					case 0:
						newOpt.hotKey = KeyCode.F;
						break;
					case 1:
						newOpt.hotKey = KeyCode.R;
						break;
					case 2:
						newOpt.hotKey = KeyCode.H;
						break;
					}
					if (pawn.story.DisabledWorkTags.Contains(WorkTags.Violent))
					{
						newOpt.Disable(pawn.Nickname + " is incapable of violence.");
					}
					else if (!pawn.playerController.Drafted)
					{
						newOpt.Disable(pawn.Nickname + " is not drafted.");
					}
					yield return newOpt;
					ind++;
				}
			}
		}
	}

	public bool TryStartAttack(TargetPack targ)
	{
		if (primary == null)
		{
			Log.Warning(string.Concat(pawn, " trying to attack ", targ, " without a primary equipment."));
			return false;
		}
		if (pawn.stances.FullBodyBusy)
		{
			return false;
		}
		if (pawn.story != null && pawn.story.DisabledWorkTags.Contains(WorkTags.Violent))
		{
			return false;
		}
		return primary.verb.TryStartCastOn(targ);
	}
}
