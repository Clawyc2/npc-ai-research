using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using RimWorld.SquadAI;
using UnityEngine;
using Verse.AI;

namespace Verse;

public class Pawn : ThingWithComponents, Strippable
{
	public PawnKindDef kindDef;

	public Gender gender = Gender.Male;

	public int age = 10;

	public Faction jailerFactionInt;

	public Pawn_PathFollower pather;

	public Pawn_DrawTracker drawer;

	public Pawn_Thinker thinker;

	public Pawn_JobTracker jobs;

	public Pawn_StanceTracker stances;

	public Pawn_HealthTracker healthTracker;

	public Pawn_NativeVerbs natives;

	public Pawn_CarryHands carryHands;

	public Pawn_EquipmentTracker equipment;

	public Pawn_InventoryTracker inventory;

	public Pawn_FilthTracker filth;

	public Pawn_ApparelTracker apparel;

	public Pawn_TalkTracker talker;

	public Pawn_SkillTracker skills;

	public Pawn_PrisonerTracker prisoner;

	public Pawn_Ownership ownership;

	public Pawn_StoryTracker story;

	public Pawn_PsychologyTracker psychology;

	public Pawn_WorkSettings workSettings;

	public Pawn_FoodTracker food;

	public Pawn_RestTracker rest;

	public Pawn_PlayerController playerController;

	public Pawn_CallTracker caller;

	private static readonly Texture2D OrdersStartCommandIcon = ContentFinder<Texture2D>.Get("UI/Commands/OrdersStart");

	private static readonly Texture2D GetOutOfBedCommandIcon = ContentFinder<Texture2D>.Get("UI/Commands/GetOutOfBed");

	public PawnName Name => story.name;

	public string Nickname => Name.nick;

	public RaceProperties RaceProps => def.race;

	public MindState MindState => thinker.mindState;

	public Job CurJob => jobs.curJob;

	public bool Incapacitated => healthTracker.Incapacitated;

	public override string Label
	{
		get
		{
			if (!RaceProps.hasStory)
			{
				return base.Label;
			}
			if (story.adulthood == null)
			{
				return Nickname;
			}
			return Nickname + ", " + story.adulthood.titleShort;
		}
	}

	public override string LabelShort
	{
		get
		{
			if (RaceProps.humanoid)
			{
				return Nickname;
			}
			return Label;
		}
	}

	public string StoryArchetypeLabel => story.adulthood.title;

	public override Vector3 DrawPos => drawer.DrawPos;

	public override Mesh DrawMesh => drawer.renderer.graphics.BodyMeshSet.MeshAt(rotation);

	public string SexLabel
	{
		get
		{
			if (gender == Gender.Male)
			{
				return "Male".Translate();
			}
			if (gender == Gender.Female)
			{
				return "Female".Translate();
			}
			if (gender == Gender.Sexless)
			{
				return string.Empty;
			}
			return "NOSEXLABEL";
		}
	}

	public string KindLabel => kindDef.label;

	public PathingParameters PathParams => kindDef.pathParams;

	public Verb BestAttackVerb
	{
		get
		{
			if (equipment != null && equipment.primary != null)
			{
				return equipment.primary.verb;
			}
			return natives.MeleeVerb(MeleeAttackMode.Lethal);
		}
	}

	public bool IsPrisonerOfColony => JailerFaction == Faction.OfColony;

	public bool IsColonist => base.Faction == Faction.OfColony;

	public bool UnderPlayerControl => base.SpawnedInWorld && IsColonist && MindState.Sanity == SanityState.Normal && JailerFaction == null;

	public Faction JailerFaction => jailerFactionInt;

	public int TicksPerMoveCardinal => MoveTicksProcessed(RaceProps.baseMoveTicks_Cardinal);

	public int TicksPerMoveDiagonal => MoveTicksProcessed(RaceProps.baseMoveTicks_Diagonal);

	public Pawn()
	{
		pather = new Pawn_PathFollower(this);
		drawer = new Pawn_DrawTracker(this);
		stances = new Pawn_StanceTracker(this);
		healthTracker = new Pawn_HealthTracker(this);
		jobs = new Pawn_JobTracker(this);
		natives = new Pawn_NativeVerbs(this);
		inventory = new Pawn_InventoryTracker(this);
		filth = new Pawn_FilthTracker(this);
	}

	public bool AnythingToStrip()
	{
		return (equipment != null && equipment.HasAnything()) || (apparel != null && apparel.HasAnything()) || (inventory != null && inventory.HasAnything());
	}

	public void Strip()
	{
		if (equipment != null)
		{
			equipment.DropAllEquipment(base.Position, forbid: false);
		}
		if (apparel != null)
		{
			apparel.DropAllApparel(base.Position, forbid: false);
		}
		if (inventory != null)
		{
			inventory.DropAll(base.Position);
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Defs.LookDef(ref kindDef, "kindDef");
		Scribe_References.LookReference(ref jailerFactionInt, "jailerFaction");
		Scribe_Deep.LookDeep(ref story, "story", this);
		Scribe_Values.LookValue(ref gender, "sex", Gender.Male);
		Scribe_Values.LookValue(ref age, "age", 0);
		Scribe_Deep.LookDeep(ref apparel, "apparel", this);
		Scribe_Deep.LookDeep(ref equipment, "equipment", this);
		Scribe_Deep.LookDeep(ref thinker, "mind", this);
		Scribe_Deep.LookDeep(ref playerController, "playerController", this);
		Scribe_Deep.LookDeep(ref jobs, "jobs", this);
		Scribe_Deep.LookDeep(ref healthTracker, "healthTracker", this);
		Scribe_Deep.LookDeep(ref pather, "pather", this);
		Scribe_Deep.LookDeep(ref inventory, "inventory", this);
		Scribe_Deep.LookDeep(ref filth, "filth", this);
		Scribe_Deep.LookDeep(ref food, "food", this);
		Scribe_Deep.LookDeep(ref rest, "rest", this);
		Scribe_Deep.LookDeep(ref carryHands, "carryHands", this);
		Scribe_Deep.LookDeep(ref psychology, "psychology", this);
		Scribe_Deep.LookDeep(ref prisoner, "prisoner", this);
		Scribe_Deep.LookDeep(ref ownership, "ownership", this);
		Scribe_Deep.LookDeep(ref talker, "talker", this);
		Scribe_Deep.LookDeep(ref skills, "skills", this);
		Scribe_Deep.LookDeep(ref workSettings, "workSettings", this);
	}

	public override string ToString()
	{
		if (story != null)
		{
			return Nickname;
		}
		if (kindDef != null)
		{
			return KindLabel + "_" + base.ThingID;
		}
		return base.ThingID;
	}

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		drawer.Notify_Spawned();
		pather.ResetToCurrentPosition();
		Find.ListerPawns.RegisterPawn(this);
		if (workSettings != null)
		{
			workSettings.ApplyWorkDisables();
		}
	}

	public override Material DrawMat(IntRot rot)
	{
		Log.Error("Direct access to pawn DrawMat isn't possible; pawns have multiple body materials overlaid. " + ToString());
		return drawer.renderer.graphics.MatsBodyBaseAt(rotation).First();
	}

	public override void DrawAt(Vector3 drawLoc)
	{
		drawer.renderer.RenderPawnAt(drawLoc);
		stances.StanceTrackerDraw();
		pather.PatherDraw();
	}

	public override void DrawGUIOverlay()
	{
		drawer.ui.DrawPawnGUIOverlay();
	}

	public override void Tick()
	{
		if (DebugSettings.noAnimals && !RaceProps.humanoid)
		{
			Destroy();
			return;
		}
		if (!stances.FullBodyBusy)
		{
			pather.PatherTick();
		}
		drawer.DrawTrackerTick();
		healthTracker.HealthTick();
		stances.StanceTrackerTick();
		if (equipment != null)
		{
			equipment.EquipmentTrackerTick();
		}
		if (jobs != null)
		{
			jobs.JobTrackerTick();
		}
		if (carryHands != null)
		{
			carryHands.CarryHandsTick();
		}
		if (talker != null)
		{
			talker.TalkTrackerTick();
		}
		if (psychology != null)
		{
			psychology.PsychologyTick();
		}
		if (food != null)
		{
			food.FoodTick();
		}
		if (rest != null)
		{
			rest.RestTick();
		}
		if (prisoner != null)
		{
			prisoner.PrisonerTrackerTick();
		}
		if (caller != null)
		{
			caller.CallTrackerTick();
		}
		if (skills != null)
		{
			skills.SkillsTick();
		}
		if (thinker != null)
		{
			thinker.MindTick();
		}
		if (playerController != null)
		{
			playerController.PlayerControllerTick();
		}
	}

	public void Notify_Teleported()
	{
		drawer.tweener.ResetToPosition();
		pather.Notify_Teleported_Int();
	}

	protected override void ApplyDamage(DamageInfo dinfo)
	{
		drawer.Notify_DamageApplied(dinfo);
		stances.Notify_DamageTaken(dinfo);
		jobs.Notify_DamageTaken(dinfo);
		this.GetSquadBrain()?.Notify_PawnTookDamage(this, dinfo);
		healthTracker.ApplyDamage(dinfo);
	}

	private int MoveTicksProcessed(float originalTicks)
	{
		float num = 1f;
		if (story != null)
		{
			num -= story.traits.TotalTraitsEffectOnStat(PawnStatDefOf.MoveSpeed);
		}
		if (carryHands != null && carryHands.CarriedThing != null && carryHands.CarriedThing.def.eType == EntityType.Pawn)
		{
			num += 0.75f;
		}
		if (!Find.RoofGrid.Roofed(base.Position))
		{
			num += Find.WeatherManager.CurMoveTicksAddon;
		}
		if (JailerFaction != null)
		{
			num *= 3f;
		}
		float num2 = 1f;
		if (apparel != null)
		{
			num2 = apparel.MoveSpeedMultiplier;
		}
		num2 *= healthTracker.GetEfficiency(PawnActivity.Moving);
		if (num2 < 0.05f)
		{
			num2 = 0.05f;
		}
		float num3 = 1f / num2 * originalTicks * num;
		if (num3 < 1f)
		{
			num3 = 1f;
		}
		int num4 = Mathf.RoundToInt(num3);
		if (num4 > 450)
		{
			num4 = 450;
		}
		return Mathf.RoundToInt(num3);
	}

	public override void DeSpawn()
	{
		base.DeSpawn();
		if (jobs != null && jobs.curJob != null)
		{
			jobs.EndCurrentJob(JobCondition.ForcedInterrupt);
		}
	}

	public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
	{
		if (mode == DestroyMode.Kill)
		{
			DropAndForbidEverything();
		}
		if ((mode == DestroyMode.Kill || mode == DestroyMode.Vanish) && base.Faction == Faction.OfColony)
		{
			Find.StoryWatcher.watcherRampUp.Notify_ColonistIncappedOrKilled(this);
			Find.History.AddGameEvent("ColonistDied".Translate() + "\n\n" + Label, GameEventType.BadUrgent, sendLetter: false, string.Empty);
		}
		base.Destroy(mode);
		if (ownership != null)
		{
			ownership.UnclaimAll();
		}
		healthTracker.Health = 0;
		ClearMind();
		ClearReservations();
		this.GetSquadBrain()?.Notify_PawnLost(this, (mode != DestroyMode.Kill) ? PawnLostCondition.Vanished : PawnLostCondition.IncappedOrKilled);
		Find.ListerPawns.DeRegisterPawn(this);
		Find.GameEnder.CheckGameOver();
	}

	public void ExitMap()
	{
		this.GetSquadBrain()?.Notify_PawnLost(this, PawnLostCondition.ExitedMap);
		if (carryHands != null && carryHands.CarriedThing != null)
		{
			carryHands.CarriedThing.Destroy();
		}
		Destroy();
	}

	public void PreSold()
	{
		if (ownership != null)
		{
			ownership.UnclaimAll();
		}
		SetJailerFaction(null);
		DropAndForbidEverything();
		ClearMind();
		ClearReservations();
		Find.ListerPawns.DeRegisterPawn(this);
	}

	public void NewlyIncapacitated()
	{
		if (base.Faction == Faction.OfColony)
		{
			Find.StoryWatcher.watcherRampUp.Notify_ColonistIncappedOrKilled(this);
		}
		DropAndForbidEverything();
		ClearMind();
		ClearReservations();
		this.GetSquadBrain()?.Notify_PawnLost(this, PawnLostCondition.IncappedOrKilled);
		stances.CancelActionIfPossible();
		if (playerController != null && playerController.Drafted)
		{
			playerController.Drafted = false;
		}
	}

	public void SetJailerFaction(Faction newJailer)
	{
		if (newJailer == JailerFaction)
		{
			Log.Error(string.Concat("Set ", this, " jailerFaction to ", newJailer, " when it already is."));
		}
		ClearMind();
		ClearReservations();
		bool flag = JailerFaction == null && newJailer != null;
		jailerFactionInt = newJailer;
		Reachability.ClearReachabilityCache();
		if (flag)
		{
			DropAndForbidEverything();
			if (base.Faction != null)
			{
				base.Faction.Notify_MemberCaptured(this, newJailer);
			}
			this.GetSquadBrain()?.Notify_PawnLost(this, PawnLostCondition.TakenPrisoner);
			if (playerController != null && playerController.Drafted)
			{
				playerController.Drafted = false;
			}
			psychology.thoughts.TryGainThought(ThoughtDef.Named("JustImprisoned"));
		}
		AddAndRemoveComponentsAsAppropriate();
		if (ownership != null)
		{
			ownership.Notify_ChangedJailer();
		}
		Find.ListerPawns.UpdateRegistryForPawn(this);
	}

	public void ChangePawnFactionTo(Faction newFaction)
	{
		if (newFaction == base.Faction)
		{
			Log.Warning(string.Concat("Used ChangePawnFactionTo to change ", this, " to same faction ", newFaction));
			return;
		}
		if (JailerFaction != null)
		{
			SetJailerFaction(null);
		}
		Find.ListerPawns.DeRegisterPawn(this);
		Find.PawnDestinationManager.RemovePawnFromSystem(this);
		this.GetSquadBrain()?.Notify_PawnLost(this, PawnLostCondition.ChangedFaction);
		if (newFaction == Faction.OfColony)
		{
			kindDef = DefDatabase<PawnKindDef>.GetNamed("Colonist");
		}
		factionInt = newFaction;
		Reachability.ClearReachabilityCache();
		AddAndRemoveComponentsAsAppropriate();
		Find.ListerPawns.RegisterPawn(this);
		PawnInventoryGenerator.GiveAppropriateKeysTo(this);
		if (playerController != null && playerController.Drafted && base.Faction != Faction.OfColony)
		{
			playerController.Drafted = false;
		}
		Find.GameEnder.CheckGameOver();
	}

	private void ClearMind()
	{
		pather.StopDead();
		MindState.Reset();
		jobs.StopAll();
	}

	public void DropAndForbidEverything()
	{
		if (carryHands != null && carryHands.CarriedThing != null)
		{
			carryHands.TryDropCarriedThing(base.Position, ThingPlaceMode.Near, out var _);
		}
		if (equipment != null)
		{
			equipment.DropAllEquipment(base.Position);
		}
		if (inventory == null || inventory.container.TotalStackCount <= 0)
		{
			return;
		}
		foreach (Thing item in inventory.container)
		{
			item.SetForbidden(value: true, warnOnFail: false);
		}
		inventory.DropAll(base.Position);
	}

	private void ClearReservations()
	{
		Find.PawnDestinationManager.RemovePawnFromSystem(this);
		Find.Reservations.ReleaseAllClaimedBy(this);
	}

	public void AddAndRemoveComponentsAsAppropriate()
	{
		if (JailerFaction != null && prisoner == null)
		{
			prisoner = new Pawn_PrisonerTracker(this);
		}
		if (JailerFaction == null)
		{
			prisoner = null;
		}
		if (base.Faction == Faction.OfColony && playerController == null)
		{
			playerController = new Pawn_PlayerController(this);
			workSettings.InitialSetupFromSkills();
		}
		if (base.Faction != Faction.OfColony)
		{
			playerController = null;
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (DebugDrawSettings.writeBeauty)
		{
			stringBuilder.AppendLine("Instant beauty: " + psychology.environment.CurrentInstantBeauty().ToString("##0.000"));
			stringBuilder.AppendLine("Averaged beauty: " + psychology.environment.TimeAveragedLocalBeauty().ToString("##0.000"));
		}
		if (DebugDrawSettings.writeOpenness)
		{
			stringBuilder.AppendLine("Instant openness: " + psychology.openness.CurrentInstantOpenness().ToString("##0.000"));
		}
		if (base.Faction != null && !base.Faction.def.hidden)
		{
			if (gender == Gender.Sexless)
			{
				stringBuilder.AppendLine("PawnMainDescWithFactionGenderless".Translate(KindLabel, base.Faction.name));
			}
			else
			{
				stringBuilder.AppendLine("PawnMainDescWithFactionGendered".Translate(SexLabel, KindLabel, base.Faction.name));
			}
		}
		else if (gender == Gender.Sexless)
		{
			stringBuilder.AppendLine("PawnMainDescGenderless".Translate(KindLabel));
		}
		else
		{
			stringBuilder.AppendLine("PawnMainDescGendered".Translate(SexLabel, KindLabel));
		}
		switch (MindState.Sanity)
		{
		case SanityState.DazedWander:
			stringBuilder.AppendLine("SanityDazedWander".Translate());
			break;
		case SanityState.GiveUpExit:
			stringBuilder.AppendLine("SanityGiveUpExit".Translate());
			break;
		case SanityState.PanicFlee:
			stringBuilder.AppendLine("SanityPanicFlee".Translate());
			break;
		case SanityState.Psychotic:
			stringBuilder.AppendLine("SanityPsychotic".Translate());
			break;
		}
		if (equipment != null && equipment.primary != null)
		{
			stringBuilder.AppendLine("Equipped".Translate() + ": " + ((equipment.primary == null) ? "EquippedNothing".Translate() : equipment.primary.Label));
		}
		if (carryHands != null && carryHands.CarriedThing != null)
		{
			stringBuilder.Append("Carrying".Translate() + ": ");
			stringBuilder.AppendLine(carryHands.CarriedThing.Label);
		}
		string value;
		if (healthTracker.Incapacitated)
		{
			value = "Incapacitated".Translate();
		}
		else if (jobs.curJob != null)
		{
			try
			{
				value = jobs.curDriver.GetReport();
			}
			catch (Exception ex)
			{
				return "Driver exception " + ex;
			}
		}
		else
		{
			value = "No job.";
		}
		stringBuilder.AppendLine(value);
		if (attachments != null)
		{
			for (int i = 0; i < attachments.Count; i++)
			{
				stringBuilder.AppendLine(attachments[i].InfoStringAddon);
			}
		}
		if (IsPrisonerOfColony)
		{
			stringBuilder.AppendLine("InRestraints".Translate());
		}
		return stringBuilder.ToString();
	}

	public override IEnumerable<Command> GetCommands()
	{
		if (!UnderPlayerControl)
		{
			yield break;
		}
		foreach (Command command in base.GetCommands())
		{
			yield return command;
		}
		Command_Toggle draft = new Command_Toggle
		{
			hotKey = KeyCode.R,
			isActive = () => playerController.Drafted,
			toggleAction = delegate
			{
				playerController.Drafted = !playerController.Drafted;
				KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.Drafting, KnowledgeAmount.SpecificInteraction);
			},
			defaultDesc = "CommandToggleDraftDesc".Translate(),
			icon = OrdersStartCommandIcon,
			turnOnSound = SoundDef.Named("DraftOn"),
			turnOffSound = SoundDef.Named("DraftOff")
		};
		if (!playerController.Drafted)
		{
			draft.defaultLabel = "CommandDraftLabel".Translate();
		}
		else
		{
			draft.defaultLabel = "CommandUndraftLabel".Translate();
		}
		if (healthTracker.Incapacitated)
		{
			draft.Disable("IsIncapped".Translate(Nickname));
		}
		draft.groupKey = 551276;
		draft.tutorHighlightTag = "ToggleDrafted";
		yield return draft;
		if (this.IsInBed() && this.CurrentBed().Medical)
		{
			Command_Action outOfBed = new Command_Action
			{
				action = delegate
				{
					jobs.EndCurrentJob(JobCondition.ForcedInterrupt);
				},
				icon = GetOutOfBedCommandIcon,
				activateSound = SoundDefOf.CheckboxTurnedOn,
				defaultLabel = "CommandGetOutOfBedLabel".Translate(),
				defaultDesc = "CommandGetOutOfBedDesc".Translate()
			};
			if (healthTracker.Incapacitated)
			{
				outOfBed.Disable("IsIncapped".Translate(Nickname));
			}
			yield return outOfBed;
		}
		foreach (Command equipmentCommand in equipment.GetEquipmentCommands())
		{
			yield return equipmentCommand;
		}
	}

	public override TipSignal GetTooltip()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(Label + " (" + SexLabel);
		if (Label != KindLabel)
		{
			stringBuilder.Append(" " + KindLabel);
		}
		stringBuilder.AppendLine(")");
		if (equipment != null && equipment.primary != null)
		{
			stringBuilder.AppendLine(equipment.primary.Label);
		}
		stringBuilder.AppendLine(HealthUtility.GetGeneralConditionLabel(this));
		if (attachments != null)
		{
			foreach (AttachableThing attachment in attachments)
			{
				stringBuilder.AppendLine(attachment.InfoStringAddon);
			}
		}
		if (Find.Selector.SingleSelectedThing != null && Find.Selector.SingleSelectedThing is Pawn pawn && pawn.equipment != null && pawn.equipment.primary != null && pawn.Faction != base.Faction && pawn.equipment.primary.verb is Verb_LaunchProjectile verb_LaunchProjectile)
		{
			stringBuilder.AppendLine();
			stringBuilder.Append("ShotBy".Translate(pawn.LabelShort) + ":");
			if (verb_LaunchProjectile.CanHitTarget(new TargetPack(this)))
			{
				HitReport hitReport = verb_LaunchProjectile.HitReportFor(this);
				stringBuilder.Append(hitReport.GetTextReadout());
			}
			else
			{
				stringBuilder.Append("CannotHit".Translate());
			}
		}
		return new TipSignal(stringBuilder.ToString().TrimEnd('\n'), thingIDNumber * 152317, TooltipPriority.Pawn);
	}
}
