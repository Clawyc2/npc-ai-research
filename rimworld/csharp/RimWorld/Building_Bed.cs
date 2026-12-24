using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;
using Verse.AI;

namespace RimWorld;

public class Building_Bed : Building
{
	private bool forPrisonersInt;

	private bool medicalInt;

	public Pawn owner;

	private static readonly Color PrisonFieldColor = new Color(1f, 0.7f, 0.2f);

	private static List<IntVec3> prisonField = new List<IntVec3>();

	public Pawn CurSleeper
	{
		get
		{
			foreach (Thing item in Find.ThingGrid.ThingsAt(base.Position))
			{
				if (item is Pawn pawn && pawn.jobs.curJob != null && pawn.jobs.curJob.def == JobDefOf.Sleep && pawn.jobs.curJob.targetA.Thing == this)
				{
					return pawn;
				}
			}
			return null;
		}
	}

	public bool ForPrisoners
	{
		get
		{
			return forPrisonersInt;
		}
		set
		{
			if (value != forPrisonersInt)
			{
				if (owner != null)
				{
					owner.ownership.UnclaimBed();
				}
				forPrisonersInt = value;
				Find.MapDrawer.MapChanged(base.Position, MapChangeType.Things);
			}
		}
	}

	public bool Medical
	{
		get
		{
			return medicalInt;
		}
		set
		{
			if (value != medicalInt)
			{
				if (owner != null)
				{
					owner.ownership.UnclaimBed();
				}
				medicalInt = value;
				Find.MapDrawer.MapChanged(base.Position, MapChangeType.Things);
			}
		}
	}

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		Room room = RoomQuery.RoomAt(base.Position);
		if (room != null && room.isPrisonCell)
		{
			ForPrisoners = true;
		}
	}

	public override void DeSpawn()
	{
		if (owner != null)
		{
			owner.ownership.UnclaimBed();
		}
		Room room = base.Position.GetRoom();
		base.DeSpawn();
		room?.RoomChanged();
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref forPrisonersInt, "forPrisoners", defaultValue: false);
		Scribe_Values.LookValue(ref medicalInt, "medical", defaultValue: false);
	}

	public override void DrawExtraSelectionOverlays()
	{
		base.DrawExtraSelectionOverlays();
		if (!ForPrisoners)
		{
			return;
		}
		Room room = this.GetRoom();
		if (room == null || room.RegionCount >= 20 || room.TouchesMapEdge)
		{
			return;
		}
		foreach (IntVec3 cell in room.Cells)
		{
			prisonField.Add(cell);
		}
		Color prisonFieldColor = PrisonFieldColor;
		prisonFieldColor.a = Pulser.PulseBrightness(1f, 0.6f);
		GenDraw.DrawFieldEdges(prisonField, prisonFieldColor);
		prisonField.Clear();
	}

	public override IEnumerable<Command> GetCommands()
	{
		Command_Action pris = new Command_Action();
		if (!ForPrisoners)
		{
			pris.defaultLabel = "CommandBedSetForPrisonersLabel".Translate();
			pris.icon = ContentFinder<Texture2D>.Get("UI/Commands/ForPrisonersOff");
			pris.defaultDesc = "CommandBedSetForPrisonersDesc".Translate();
			pris.activateSound = SoundDefOf.CheckboxTurnedOn;
			pris.action = delegate
			{
				TrySetForPrisonersByInterface(newForPrisoners: true);
			};
			if (base.Position.GetRoom().TouchesMapEdge)
			{
				pris.Disable("CommandBedSetForPrisonersFailOutdoors".Translate());
			}
		}
		else
		{
			pris.defaultLabel = "CommandBedSetForColonistsLabel".Translate();
			pris.icon = ContentFinder<Texture2D>.Get("UI/Commands/ForPrisonersOn");
			pris.defaultDesc = "CommandBedSetForColonistsDesc".Translate();
			pris.activateSound = SoundDefOf.CheckboxTurnedOff;
			pris.action = delegate
			{
				TrySetForPrisonersByInterface(newForPrisoners: false);
			};
		}
		pris.hotKey = KeyCode.F;
		pris.groupKey = 91852;
		yield return pris;
		Command_Action med = new Command_Action();
		if (!Medical)
		{
			med.defaultLabel = "CommandBedSetAsMedicalLabel".Translate();
			med.icon = ContentFinder<Texture2D>.Get("UI/Commands/AsMedicalOff");
			med.defaultDesc = "CommandBedSetAsMedicalDesc".Translate();
			med.activateSound = SoundDefOf.CheckboxTurnedOn;
			med.action = delegate
			{
				Medical = true;
			};
		}
		else
		{
			med.defaultLabel = "CommandBedSetAsNonMedicalLabel".Translate();
			med.icon = ContentFinder<Texture2D>.Get("UI/Commands/AsMedicalOn");
			med.defaultDesc = "CommandBedSetAsNonMedicalDesc".Translate();
			med.activateSound = SoundDefOf.CheckboxTurnedOff;
			med.action = delegate
			{
				Medical = false;
			};
		}
		med.hotKey = KeyCode.M;
		med.groupKey = 82210;
		yield return med;
		if (!ForPrisoners && !Medical)
		{
			yield return new Command_Action
			{
				defaultLabel = "CommandBedSetOwnerLabel".Translate(),
				icon = ContentFinder<Texture2D>.Get("UI/Commands/AssignOwner"),
				defaultDesc = "CommandBedSetOwnerDesc".Translate(),
				action = delegate
				{
					Find.LayerStack.Add(new Dialog_AssignBedOwner(this));
				},
				hotKey = KeyCode.O
			};
		}
	}

	public override Material DrawMat(IntRot rot)
	{
		if (Medical && ForPrisoners)
		{
			return def.building.bed_graphic_medicalForPrisoner.MatAt(rot);
		}
		if (Medical)
		{
			return def.building.bed_graphic_medical.MatAt(rot);
		}
		if (ForPrisoners)
		{
			return def.building.bed_graphic_forPrisoner.MatAt(rot);
		}
		return base.DrawMat(rot);
	}

	private void TrySetForPrisonersByInterface(bool newForPrisoners)
	{
		Room room = RoomQuery.RoomAt(base.Position);
		List<Building_Bed> bedsToAffect;
		if (room == null || room.TouchesMapEdge || room.IsHuge)
		{
			bedsToAffect = new List<Building_Bed>();
			bedsToAffect.Add(this);
		}
		else
		{
			bedsToAffect = room.ContainedBeds.ToList();
		}
		bedsToAffect.RemoveAll((Building_Bed b) => b.ForPrisoners == newForPrisoners);
		Action action = delegate
		{
			foreach (Building_Bed item in bedsToAffect)
			{
				item.ForPrisoners = newForPrisoners;
				if (item.CurSleeper != null)
				{
					item.CurSleeper.jobs.EndCurrentJob(JobCondition.ForcedInterrupt);
				}
			}
			if (room != null)
			{
				room.RoomChanged();
			}
		};
		if (bedsToAffect.Where((Building_Bed b) => b.owner != null && b != this).Count() == 0)
		{
			action();
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		if (newForPrisoners)
		{
			stringBuilder.Append("TurningOnPrisonerBedWarning".Translate());
		}
		else
		{
			stringBuilder.Append("TurningOffPrisonerBedWarning".Translate());
		}
		stringBuilder.AppendLine();
		foreach (Building_Bed item2 in bedsToAffect)
		{
			if (item2.owner != null && ((newForPrisoners && !item2.ForPrisoners) || (!newForPrisoners && item2.ForPrisoners)))
			{
				stringBuilder.AppendLine();
				stringBuilder.Append(item2.owner.Nickname);
			}
		}
		stringBuilder.AppendLine();
		stringBuilder.AppendLine();
		stringBuilder.Append("AreYouSure".Translate());
		Find.UIMapRoot.layers.Add(new Dialog_Confirm(stringBuilder.ToString(), action));
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
		stringBuilder.AppendLine();
		if (ForPrisoners)
		{
			stringBuilder.Append("ForPrisonerUse".Translate());
		}
		else
		{
			stringBuilder.Append("ForColonistUse".Translate());
		}
		if (Medical)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("MedicalBed".Translate());
		}
		else
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("Owner".Translate() + ": ");
			if (owner == null)
			{
				stringBuilder.Append("Nobody".Translate());
			}
			else
			{
				stringBuilder.Append(owner.Label);
			}
		}
		return stringBuilder.ToString();
	}

	public override IEnumerable<FloatMenuOption> GetFloatMenuChoicesFor(Pawn myPawn)
	{
		if (ForPrisoners || !Medical)
		{
			yield break;
		}
		if (!myPawn.healthTracker.CanUseMedicalBed)
		{
			yield return new FloatMenuOption("UseMedicalBed".Translate() + " (" + "NotInjured".Translate() + ")", null);
			yield break;
		}
		if (CurSleeper != null)
		{
			yield return new FloatMenuOption("UseMedicalBed".Translate() + " (" + "SomeoneElseSleeping".Translate() + ")", null);
			yield break;
		}
		if (!myPawn.CanReserve(this, ReservationType.Use))
		{
			yield return new FloatMenuOption("UseMedicalBed".Translate() + " (" + "Reserved".Translate() + ")", null);
			yield break;
		}
		Pawn myPawn2 = default(Pawn);
		yield return new FloatMenuOption(action: delegate
		{
			if (!ForPrisoners && Medical && CurSleeper == null && myPawn2.CanReserveAndReach(this, ReservationType.Use, PathMode.ClosestTouch))
			{
				myPawn2.playerController.TakeOrderedJob(new Job(JobDefOf.Sleep, new TargetPack(this)));
			}
		}, label: "UseMedicalBed".Translate());
	}

	public override void DrawGUIOverlay()
	{
		if (Find.CameraMap.CurrentZoom == CameraZoomRange.Closest && (owner == null || !owner.IsInBed() || owner.CurrentBed().owner != owner) && !Medical)
		{
			string text = ((owner == null) ? "Unowned".Translate() : owner.Nickname);
			GenWorldUI.DrawThingLabelFor(this, text, new Color(1f, 1f, 1f, 0.75f));
		}
	}
}
