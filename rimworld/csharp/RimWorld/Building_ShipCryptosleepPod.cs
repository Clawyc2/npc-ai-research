using System.Collections.Generic;
using UnityEngine;
using Verse;
using Verse.AI;

namespace RimWorld;

public class Building_ShipCryptosleepPod : Building_ShipPart, ThingContainerGiver
{
	public ThingContainer container;

	public Building_ShipCryptosleepPod()
	{
		container = new ThingContainer(this, oneStackOnly: false);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Deep.LookDeep(ref container, "container", this);
	}

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		if (container == null)
		{
			container = new ThingContainer(this, oneStackOnly: true);
		}
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		container.DestroyContents();
		base.Destroy(mode);
	}

	public override string GetInspectString()
	{
		return string.Concat(str2: (!container.Empty) ? container.ContentsString : "NothingLower".Translate(), str0: "PodContains".Translate(), str1: ": ");
	}

	public override IEnumerable<FloatMenuOption> GetFloatMenuChoicesFor(Pawn myPawn)
	{
		foreach (FloatMenuOption item in base.GetFloatMenuChoicesFor(myPawn))
		{
			yield return item;
		}
		if (!myPawn.CanReserve(this, ReservationType.Use))
		{
			yield return new FloatMenuOption("CannotUseReserved".Translate(), null);
			yield break;
		}
		if (!container.Empty)
		{
			yield return new FloatMenuOption("CannotUseFull".Translate(), null);
			yield break;
		}
		Pawn myPawn2 = default(Pawn);
		yield return new FloatMenuOption("EnterCryptosleepPod".Translate(), delegate
		{
			Job newJob = new Job(JobDefOf.EnterCryptosleepPod, this);
			myPawn2.playerController.TakeOrderedJob(newJob);
		}, MenuOptionPriority.Medium);
	}

	public override IEnumerable<Command> GetCommands()
	{
		foreach (Command command in base.GetCommands())
		{
			yield return command;
		}
		if (base.Faction == Faction.OfColony && !container.Empty)
		{
			Command_Action eject = new Command_Action
			{
				action = EjectContents,
				defaultLabel = "CommandPodEject".Translate(),
				defaultDesc = "CommandPodEjectDesc".Translate()
			};
			if (container.Empty)
			{
				eject.Disable("CommandPodEjectFailEmpty".Translate());
			}
			eject.groupKey = 591827;
			eject.hotKey = KeyCode.L;
			eject.icon = ContentFinder<Texture2D>.Get("UI/Commands/PodEject");
			yield return eject;
		}
	}

	private void EjectContents()
	{
		container.TryDropAll(base.InteractionCell, ThingPlaceMode.Near);
	}

	public ThingContainer GetContainer()
	{
		return container;
	}
}
