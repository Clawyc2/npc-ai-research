using System;
using System.Collections.Generic;
using System.Linq;
using Verse;
using Verse.AI;

namespace RimWorld;

public static class FloatMenuMaker
{
	public static void TryMakeFloatMenu(Pawn myPawn)
	{
		if (!myPawn.UnderPlayerControl)
		{
			return;
		}
		if (myPawn.Incapacitated)
		{
			Messages.Message("IsIncapped".Translate(myPawn.Label), MessageSound.Reject);
			return;
		}
		List<FloatMenuOption> list = ChoicesAtFor(Gen.MouseWorldCell(), myPawn);
		if (list.Count != 0)
		{
			if (list.Count == 1 && list[0].autoTakeable)
			{
				list[0].Chosen(colonistOrdering: true);
				return;
			}
			Layer_FloatMenu layer_FloatMenu = new Layer_FloatMenu(list, myPawn.Label);
			layer_FloatMenu.givesColonistOrders = true;
			Find.LayerStack.Add(layer_FloatMenu);
		}
	}

	public static List<FloatMenuOption> ChoicesAtFor(IntVec3 clickSq, Pawn myPawn)
	{
		List<FloatMenuOption> list = new List<FloatMenuOption>();
		if (!clickSq.InBounds())
		{
			return list;
		}
		if (myPawn.playerController.Drafted)
		{
			if (GenUI.TryGetClickTargetUnderMouse(TargetingParameters.ForAttack(myPawn), out var attackTarg) && attackTarg.Thing != null)
			{
				if (myPawn.equipment.primary != null)
				{
					FloatMenuOption floatMenuOption = new FloatMenuOption();
					floatMenuOption.priority = MenuOptionPriority.High;
					if (!myPawn.equipment.primary.verb.CanHitTarget(attackTarg))
					{
						if (!myPawn.Position.WithinHorizontalDistanceOf(attackTarg.Loc, myPawn.equipment.primary.verb.verbProps.range))
						{
							floatMenuOption.label = "FireAt".Translate(attackTarg.Thing.Label) + " (" + "OutOfRange".Translate() + ")";
						}
						else
						{
							floatMenuOption.label = "FireAt".Translate(attackTarg.Thing.Label) + " (" + "CannotHitTarget".Translate() + ")";
						}
					}
					else if (myPawn.story.WorkTagIsDisabled(WorkTags.Violent))
					{
						floatMenuOption.label = "FireAt".Translate(attackTarg.Thing.Label) + " (" + "CannotFight".Translate(myPawn.Label) + ")";
					}
					else
					{
						floatMenuOption.label = "FireAt".Translate(attackTarg.Thing.Label);
						floatMenuOption.autoTakeable = true;
						floatMenuOption.action = delegate
						{
							Job newJob9 = new Job(JobDefOf.AttackStatic, attackTarg)
							{
								playerForced = true
							};
							myPawn.playerController.TakeOrderedJob(newJob9);
						};
					}
					list.Add(floatMenuOption);
				}
				string choiceLabel = "MeleeAttack".Translate(attackTarg.Thing.Label);
				Action action;
				if (!myPawn.CanReach(attackTarg, PathMode.Touch))
				{
					choiceLabel = choiceLabel + " (" + "NoPath".Translate() + ")";
					action = null;
				}
				else if (myPawn.story.WorkTagIsDisabled(WorkTags.Violent))
				{
					choiceLabel = choiceLabel + " (" + "CannotFight".Translate(myPawn.Label) + ")";
					action = null;
				}
				else
				{
					action = delegate
					{
						Job job2 = new Job(JobDefOf.AttackMelee, attackTarg)
						{
							playerForced = true
						};
						if (attackTarg.Thing is Pawn pawn2)
						{
							job2.killIncappedTarget = pawn2.Incapacitated;
							choiceLabel = "MeleeAttackToDeath".Translate(attackTarg.Thing.Label);
						}
						myPawn.playerController.TakeOrderedJob(job2);
					};
				}
				list.Add(new FloatMenuOption(choiceLabel, action, MenuOptionPriority.High));
			}
			if (GenUI.TryGetClickTargetUnderMouse(TargetingParameters.ForArrest(myPawn), out var arrestTarg) && arrestTarg.Thing != null && arrestTarg.Thing != myPawn && ((Pawn)arrestTarg.Thing).RaceProps.humanoid)
			{
				if (!myPawn.CanReach(arrestTarg, PathMode.OnSquare))
				{
					list.Add(new FloatMenuOption("CannotArrest".Translate() + " (" + "NoPath".Translate() + ")", null, MenuOptionPriority.Medium));
				}
				else
				{
					Pawn pTarg = (Pawn)arrestTarg.Thing;
					Action action2 = delegate
					{
						Building_Bed building_Bed2 = RestUtility.FindBedFor(pTarg, myPawn, sleeperWillBePrisoner: true, checkSocialProperness: false);
						if (building_Bed2 == null)
						{
							Messages.Message("CannotArrest".Translate() + ": " + "NoPrisonerBed".Translate());
						}
						else if (!myPawn.CanReserveAndReach(arrestTarg, ReservationType.Total, PathMode.OnSquare))
						{
							Messages.Message("CannotArrest".Translate() + ": " + "Reserved".Translate());
						}
						else
						{
							Job newJob8 = new Job(JobDefOf.Arrest, pTarg, building_Bed2)
							{
								playerForced = true,
								maxNumToCarry = 1
							};
							myPawn.playerController.TakeOrderedJob(newJob8);
							if (pTarg.Faction != null && pTarg.Faction != Faction.OfColony && pTarg.Faction.def.humanoidFaction && !pTarg.Faction.def.hidden)
							{
								ConceptDef conceptDef = ConceptDef.Named("ArrestingCreatesEnemies");
								if (!KnowledgeDatabase.IsLockedComplete(conceptDef))
								{
									string msg = conceptDef.helpTextKeys[0].Translate();
									Find.LayerStack.Add(Dialog_NodeTree.SimpleNotifyDialog(msg));
									KnowledgeDatabase.KnowledgeDemonstrated(conceptDef, KnowledgeAmount.Total);
								}
							}
						}
					};
					list.Add(new FloatMenuOption("Arrest".Translate(arrestTarg.Thing.Label), action2, MenuOptionPriority.Medium));
				}
			}
			foreach (Thing item6 in clickSq)
			{
				if (item6.def.category != EntityCategory.Building || !myPawn.CanReach(item6, PathMode.InteractionSquare) || !(item6 is ThingWithComponents thingWithComponents))
				{
					continue;
				}
				CompMannable comp = thingWithComponents.GetComp<CompMannable>();
				if (comp != null && myPawn.CanReserveAndReach(item6, ReservationType.Use, PathMode.InteractionSquare))
				{
					Thing localT = item6;
					FloatMenuOption item = new FloatMenuOption("OrderManThing".Translate(localT.Label), delegate
					{
						Job newJob7 = new Job(JobDefOf.ManThing, new TargetPack(localT));
						myPawn.playerController.TakeOrderedJob(newJob7);
					});
					list.Add(item);
				}
			}
			int num = GenRadial.NumCellsInRadius(2.9f);
			for (int i = 0; i < num; i++)
			{
				IntVec3 curLoc = GenRadial.RadialPattern[i] + clickSq;
				if (!curLoc.Standable())
				{
					continue;
				}
				if (!(curLoc != myPawn.Position))
				{
					break;
				}
				if (!myPawn.CanReach(curLoc, PathMode.OnSquare))
				{
					FloatMenuOption item2 = new FloatMenuOption("CannotGoNoPath".Translate(), null, MenuOptionPriority.Low);
					list.Add(item2);
					break;
				}
				Action action3 = delegate
				{
					Job newJob6 = new Job(JobDefOf.Goto, new TargetPack(curLoc))
					{
						playerForced = true
					};
					myPawn.playerController.TakeOrderedJob(newJob6);
				};
				FloatMenuOption floatMenuOption2 = new FloatMenuOption("GoHere".Translate(), action3, MenuOptionPriority.Low);
				floatMenuOption2.autoTakeable = true;
				list.Add(floatMenuOption2);
				break;
			}
		}
		if (GenUI.TryGetClickTargetUnderMouse(TargetingParameters.ForRescue(myPawn), out var pack) && pack.Thing != null)
		{
			Pawn victim = (Pawn)pack.Thing;
			if (victim.RaceProps.humanoid && !victim.IsInBed() && myPawn.CanReserveAndReach(victim, ReservationType.Total, PathMode.OnSquare))
			{
				bool capturing = !victim.UnderPlayerControl;
				string label;
				ConceptDef concLearned;
				JobDef jDef;
				if (capturing)
				{
					label = "Capture".Translate(pack.Thing.Label);
					concLearned = ConceptDefOf.Capturing;
					jDef = JobDefOf.Capture;
				}
				else
				{
					label = "Rescue".Translate(pack.Thing.Label);
					concLearned = ConceptDefOf.Rescuing;
					jDef = JobDefOf.Rescue;
				}
				Action action4;
				if (!myPawn.CanReach(victim, PathMode.OnSquare))
				{
					label = ((!capturing) ? ("CannotRescue".Translate() + " (" + "NoPath".Translate() + ")") : ("CannotCapture".Translate() + " (" + "NoPath".Translate() + ")"));
					action4 = null;
				}
				else
				{
					action4 = delegate
					{
						Building_Bed building_Bed = RestUtility.FindBedFor(victim, myPawn, capturing, checkSocialProperness: false);
						if (building_Bed == null)
						{
							if (capturing)
							{
								Messages.Message("CannotCapture".Translate() + ": " + "NoPrisonerBed".Translate());
							}
							else
							{
								Messages.Message("CannotRescue".Translate() + ": " + "NoNonPrisonerBed".Translate());
							}
						}
						else
						{
							Job newJob5 = new Job(jDef, victim, building_Bed)
							{
								maxNumToCarry = 1,
								playerForced = true
							};
							myPawn.playerController.TakeOrderedJob(newJob5);
							KnowledgeDatabase.KnowledgeDemonstrated(concLearned, KnowledgeAmount.Total);
						}
					};
				}
				list.Add(new FloatMenuOption(label, action4));
			}
		}
		if (GenUI.TryGetClickTargetUnderMouse(TargetingParameters.ForStrip(myPawn), out var stripTarg) && stripTarg.Thing != null)
		{
			FloatMenuOption item3 = ((!myPawn.CanReach(stripTarg, PathMode.ClosestTouch)) ? new FloatMenuOption("CannotStrip".Translate(stripTarg.Thing.Label) + " (" + "NoPath".Translate() + ")", null) : (myPawn.CanReserveAndReach(stripTarg, ReservationType.Total, PathMode.ClosestTouch) ? new FloatMenuOption("Strip".Translate(stripTarg.Thing.Label), delegate
			{
				GenThing.TrySetForbidden(stripTarg.Thing, forbid: false);
				Job newJob4 = new Job(JobDefOf.Strip, stripTarg)
				{
					playerForced = true
				};
				myPawn.playerController.TakeOrderedJob(newJob4);
			}) : new FloatMenuOption("CannotStrip".Translate(stripTarg.Thing.Label) + " (" + "ReservedBy".Translate(Find.Reservations.ReserverOf(stripTarg, myPawn.Faction)) + ")", null)));
			list.Add(item3);
		}
		Equipment equipment = Find.ThingGrid.ThingAt<Equipment>(clickSq);
		if (equipment != null)
		{
			FloatMenuOption item4 = ((!myPawn.CanReach(equipment, PathMode.ClosestTouch)) ? new FloatMenuOption("CannotEquip".Translate(equipment.Label) + " (" + "NoPath".Translate() + ")", null) : (myPawn.CanReserveAndReach(equipment, ReservationType.Total, PathMode.ClosestTouch) ? new FloatMenuOption("Equip".Translate(equipment.Label), delegate
			{
				equipment.SetForbidden(value: false);
				Job newJob3 = new Job(JobDefOf.Equip, new TargetPack(equipment))
				{
					playerForced = true
				};
				myPawn.playerController.TakeOrderedJob(newJob3);
				KnowledgeDatabase.KnowledgeDemonstrated(ConceptDefOf.EquippingWeapons, KnowledgeAmount.Total);
			}) : new FloatMenuOption("CannotEquip".Translate(equipment.Label) + " (" + "ReservedBy".Translate(Find.Reservations.ReserverOf(equipment, myPawn.Faction)) + ")", null)));
			list.Add(item4);
		}
		Apparel apparel = Find.ThingGrid.ThingAt<Apparel>(clickSq);
		if (apparel != null)
		{
			FloatMenuOption item5 = ((!myPawn.CanReach(apparel, PathMode.ClosestTouch)) ? new FloatMenuOption("CannotWear".Translate(apparel.Label) + " (" + "NoPath".Translate() + ")", null) : (myPawn.CanReserveAndReach(apparel, ReservationType.Total, PathMode.ClosestTouch) ? new FloatMenuOption("Wear".Translate(apparel.Label), delegate
			{
				apparel.SetForbidden(value: false);
				Job newJob2 = new Job(JobDefOf.Wear, new TargetPack(apparel))
				{
					playerForced = true
				};
				myPawn.playerController.TakeOrderedJob(newJob2);
			}) : new FloatMenuOption("CannotWear".Translate(apparel.Label) + " (" + "ReservedBy".Translate(Find.Reservations.ReserverOf(apparel, apparel.Faction)) + ")", null)));
			list.Add(item5);
		}
		if (myPawn.equipment.primary != null)
		{
			Thing thing = Find.ThingGrid.ThingAt(clickSq, ThingDefOf.EquipmentRack);
			if (thing != null)
			{
				if (!myPawn.CanReach(thing, PathMode.ClosestTouch))
				{
					list.Add(new FloatMenuOption("CannotDeposit".Translate(myPawn.equipment.primary.Label, thing.def.label.ToLower()) + " (" + "NoPath".Translate() + ")", null));
				}
				else
				{
					foreach (IntVec3 sq in GenAdj.CellsOccupiedBy(thing))
					{
						if (sq.GetStorable() != null || !myPawn.CanReserveAndReach(sq, ReservationType.Store, PathMode.ClosestTouch))
						{
							continue;
						}
						Action action5 = delegate
						{
							if (myPawn.equipment.TryDropEquipment(myPawn.equipment.primary, out var resultingEq2, myPawn.Position))
							{
								resultingEq2.SetForbidden(value: false);
								Job newJob = new Job(JobDefOf.HaulToCell, resultingEq2, sq)
								{
									haulMode = HaulMode.ToCellStorage,
									maxNumToCarry = 1,
									playerForced = true
								};
								myPawn.playerController.TakeOrderedJob(newJob);
							}
						};
						list.Add(new FloatMenuOption("Deposit".Translate(myPawn.equipment.primary.Label, thing.def.label.ToLower()), action5));
						break;
					}
				}
			}
			if (GenUI.TryGetClickTargetUnderMouse(TargetingParameters.ForSelf(myPawn), out var pack2) && pack2.Thing != null)
			{
				Action action6 = delegate
				{
					myPawn.equipment.TryDropEquipment(myPawn.equipment.primary, out var _, myPawn.Position);
					myPawn.playerController.TakeOrderedJob(new Job(JobDefOf.Wait, 20));
				};
				list.Add(new FloatMenuOption("Drop".Translate(myPawn.equipment.primary.Label), action6));
			}
		}
		foreach (Thing item7 in Find.ThingGrid.ThingsAt(clickSq))
		{
			foreach (FloatMenuOption item8 in item7.GetFloatMenuChoicesFor(myPawn))
			{
				list.Add(item8);
			}
		}
		if (!myPawn.playerController.Drafted)
		{
			bool flag = false;
			bool flag2 = false;
			foreach (Thing item9 in Find.ThingGrid.ThingsAt(clickSq))
			{
				flag2 = true;
				if (myPawn.CanReach(item9, PathMode.Touch))
				{
					flag = true;
					break;
				}
			}
			if (flag2 && !flag)
			{
				list.Add(new FloatMenuOption("(" + "NoPath".Translate() + ")", null));
				return list;
			}
			foreach (Thing item10 in Find.ThingGrid.ThingsAt(clickSq))
			{
				Pawn pawn = Find.Reservations.ReserverOf(item10, ReservationType.Total, myPawn.Faction);
				if (pawn != null && pawn != myPawn)
				{
					list.Add(new FloatMenuOption("IsReservedBy".Translate(item10.LabelShort, pawn.LabelShort), null));
					continue;
				}
				foreach (WorkGiver allWorkGiver in myPawn.thinker.GetThinkNode<JobGiver_WorkRoot>().AllWorkGivers)
				{
					JobFailReason.Clear();
					Job job = allWorkGiver.StartingJobForOn(myPawn, item10);
					if (!allWorkGiver.PotentialWorkThingRequest.Accepts(item10) && (allWorkGiver.PotentialWorkThingsGlobal == null || !allWorkGiver.PotentialWorkThingsGlobal.Contains(item10)))
					{
						continue;
					}
					if (job == null)
					{
						if (JobFailReason.HaveReason)
						{
							string label2 = "CannotGenericWork".Translate(allWorkGiver.def.verb, item10.LabelShort) + " (" + JobFailReason.Reason + ")";
							list.Add(new FloatMenuOption(label2, null));
						}
						continue;
					}
					WorkTypeDef workType = allWorkGiver.def.workType;
					Action action7 = null;
					string text;
					if (myPawn.jobs.curJob != null && myPawn.jobs.curJob.JobIsSameAs(job))
					{
						text = "CannotGenericAlreadyAm".Translate(workType.gerundLabel, item10.LabelShort);
					}
					if (!myPawn.workSettings.ActiveWorkTypesByPriority.Contains(workType))
					{
						text = "CannotPrioritizeIsNotA".Translate(myPawn.Nickname, workType.pawnLabel);
					}
					else if (job.def == JobDefOf.Research && item10.def.eType == EntityType.Building_ResearchBench)
					{
						text = "CannotPrioritizeResearch".Translate();
					}
					else if (item10.IsForbidden(Faction.OfColony))
					{
						text = "CannotPrioritizeForbidden".Translate(item10.Label);
					}
					else
					{
						text = "PrioritizeGeneric".Translate(allWorkGiver.def.gerund, item10.Label);
						Job localJob = job;
						WorkTypeDef localWorkTypeDef = workType;
						action7 = delegate
						{
							myPawn.thinker.GetThinkNode<JobGiver_WorkRoot>().StartPrioritizedWorkOn(myPawn, localJob, localWorkTypeDef);
						};
					}
					list.Add(new FloatMenuOption(text, action7));
				}
			}
		}
		return list;
	}
}
