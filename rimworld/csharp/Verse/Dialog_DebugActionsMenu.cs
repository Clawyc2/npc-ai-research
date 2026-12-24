using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using RimWorld.SquadAI;
using UnityEngine;
using Verse.AI;

namespace Verse;

public class Dialog_DebugActionsMenu : Dialog_OptionLister
{
	public Dialog_DebugActionsMenu()
	{
		absorbAllInput = true;
		forcePause = true;
	}

	protected override void DoListingItems()
	{
		if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Slash)
		{
			Event.current.Use();
			Close();
		}
		listing.DoGap();
		DrawOption("Execute incident", delegate
		{
			List<DebugMenuOption> list7 = new List<DebugMenuOption>();
			foreach (IncidentDef allDef in DefDatabase<IncidentDef>.AllDefs)
			{
				IncidentDef localDef2 = allDef;
				list7.Add(new DebugMenuOption(localDef2.defName, DebugMenuOptionMode.Action, delegate
				{
					IncidentParms parms2 = new IncidentParms();
					if (localDef2.pointsScaleable)
					{
						parms2 = Find.Storyteller.incidentMaker.ParmsNow();
					}
					localDef2.Worker.TryExecute(parms2);
				}));
			}
			Find.LayerStack.Add(new Dialog_DebugListerFromList(list7));
		});
		DrawOption("Raid from...", delegate
		{
			List<DebugMenuOption> list6 = new List<DebugMenuOption>();
			foreach (Faction allFaction in Find.FactionManager.AllFactions)
			{
				Faction localFac2 = allFaction;
				list6.Add(new DebugMenuOption(localFac2.name, DebugMenuOptionMode.Action, delegate
				{
					IncidentDef incidentDef2 = ((!localFac2.IsHostileToward(Faction.OfColony)) ? IncidentDef.Named("RaidFriendly") : IncidentDef.Named("RaidEnemy"));
					IncidentParms incidentParms2 = Find.Storyteller.incidentMaker.ParmsNow();
					incidentParms2.faction = localFac2;
					incidentDef2.Worker.TryExecute(incidentParms2);
				}));
			}
			Find.LayerStack.Add(new Dialog_DebugListerFromList(list6));
		});
		DrawOption("Siege from...", delegate
		{
			List<DebugMenuOption> list5 = new List<DebugMenuOption>();
			foreach (Faction allFaction2 in Find.FactionManager.AllFactions)
			{
				if (allFaction2.def.canSiege)
				{
					Faction localFac = allFaction2;
					list5.Add(new DebugMenuOption(localFac.name, DebugMenuOptionMode.Action, delegate
					{
						IncidentDef incidentDef = ((!localFac.IsHostileToward(Faction.OfColony)) ? IncidentDef.Named("RaidFriendly") : IncidentDef.Named("RaidEnemy"));
						IncidentParms incidentParms = Find.Storyteller.incidentMaker.ParmsNow();
						incidentParms.faction = localFac;
						incidentParms.raidStyle = RaidStyle.Siege;
						incidentParms.threatPoints = Rand.Range(250, 1000);
						Messages.Message("Sending " + incidentParms.threatPoints.ToString("F0") + " point siege.");
						incidentDef.Worker.TryExecute(incidentParms);
					}));
				}
			}
			Find.LayerStack.Add(new Dialog_DebugListerFromList(list5));
		});
		DrawOption("Change weather", delegate
		{
			List<DebugMenuOption> list4 = new List<DebugMenuOption>();
			foreach (WeatherDef allDef2 in DefDatabase<WeatherDef>.AllDefs)
			{
				WeatherDef localWeather = allDef2;
				list4.Add(new DebugMenuOption(localWeather.label, DebugMenuOptionMode.Action, delegate
				{
					Find.WeatherManager.TransitionTo(localWeather);
				}));
			}
			Find.LayerStack.Add(new Dialog_DebugListerFromList(list4));
		});
		DrawOption("Change camera config", delegate
		{
			List<DebugMenuOption> list3 = new List<DebugMenuOption>();
			foreach (Type item in typeof(CameraMapConfig).AllSubclasses())
			{
				Type localType = item;
				list3.Add(new DebugMenuOption(localType.Name, DebugMenuOptionMode.Action, delegate
				{
					Find.CameraMap.config = (CameraMapConfig)Activator.CreateInstance(localType);
				}));
			}
			Find.LayerStack.Add(new Dialog_DebugListerFromList(list3));
		});
		DrawOption("Name colony", delegate
		{
			Find.LayerStack.Add(new Dialog_NameColony());
		});
		DrawOption("Next lesson", delegate
		{
			Find.ConceptTracker.ForceTrainingItem();
		});
		DrawOption("Regen all map mesh sections", delegate
		{
			Find.Map.mapDrawer.RegenerateEverythingNow();
		});
		DrawOption("Finish all research", delegate
		{
			Find.ResearchManager.DebugSetAllProjectsFinished();
			Messages.Message("All research finished.", MessageSound.Benefit);
		});
		DrawOption("Log test story events", delegate
		{
			Find.Storyteller.incidentMaker.DebugLogTestFutureIncidents();
		});
		DrawOption("Log nonthreat incident chances", delegate
		{
			Find.Storyteller.incidentMaker.DebugLogIncidentChances(IncidentThreatLevel.NoThreat);
		});
		DrawOption("Log test names", delegate
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			foreach (NameMakerDef allDef3 in DefDatabase<NameMakerDef>.AllDefs)
			{
				stringBuilder2.AppendLine("===== " + allDef3);
				for (int i = 0; i < 20; i++)
				{
					stringBuilder2.AppendLine(allDef3.GetRandomName());
				}
				stringBuilder2.AppendLine();
			}
			Log.Message(stringBuilder2.ToString());
		});
		DrawOption("Log plant proportions", delegate
		{
			GenPlant.WritePlantProportions();
			Messages.Message("Plant proportions written to log.", MessageSound.Benefit);
		});
		listing.DoGap();
		DrawOption("Add prisoner", delegate
		{
			foreach (Building_Bed item2 in Find.ListerBuildings.AllBuildingsColonistOfClass<Building_Bed>())
			{
				if (item2.ForPrisoners && item2.owner == null)
				{
					PawnKindDef kind = DefDatabase<PawnKindDef>.AllDefs.Where((PawnKindDef pk) => pk.defaultFactionType != null && pk.defaultFactionType != Faction.OfColony.def && pk.race.race.humanoid).RandomElement();
					Faction faction2 = Find.FactionManager.AllFactions.Where((Faction fac) => fac.def == kind.defaultFactionType).RandomElement();
					Pawn pawn2 = PawnGenerator.GeneratePawn(kind, faction2);
					GenSpawn.Spawn(pawn2, item2.Position);
					pawn2.ownership.ClaimBed(item2);
					pawn2.SetJailerFaction(Faction.OfColony);
					{
						foreach (Equipment item3 in pawn2.equipment.AllEquipment.ToList())
						{
							if (pawn2.equipment.TryDropEquipment(item3, out var resultingEq, pawn2.Position))
							{
								resultingEq.Destroy();
							}
						}
						break;
					}
				}
			}
		});
		Action<int> ForceRaidWith = delegate(int pts)
		{
			Close();
			IncidentParms parms = new IncidentParms
			{
				threatPoints = pts
			};
			DefDatabase<IncidentDef>.GetNamed("RaidEnemy").Worker.TryExecute(parms);
		};
		DrawOption("Raid (35 pts)", delegate
		{
			ForceRaidWith(35);
		});
		DrawOption("Raid (75 pts)", delegate
		{
			ForceRaidWith(75);
		});
		DrawOption("Raid (300 pts)", delegate
		{
			ForceRaidWith(300);
		});
		DrawOption("Raid (1000 pts)", delegate
		{
			ForceRaidWith(1000);
		});
		DrawOption("Force enemy assault", delegate
		{
			foreach (Brain allSquadBrain in Find.SquadBrianManager.allSquadBrains)
			{
				if (allSquadBrain.curState is State_Stage state_Stage)
				{
					foreach (Transition transition in allSquadBrain.graph.transitions)
					{
						if (transition.source == state_Stage && transition.target is State_AssaultColony)
						{
							Messages.Message("Debug forcing to assault state: " + allSquadBrain.faction, MessageSound.SeriousAlert);
							allSquadBrain.GotoState(transition.target);
							return;
						}
					}
				}
			}
		});
		DrawOption("Kill all enemies ", delegate
		{
			foreach (Pawn item4 in Find.ListerPawns.PawnsHostileToColony.ToList())
			{
				item4.Destroy(DestroyMode.Kill);
			}
		});
		DrawOption("Force enemy flee", delegate
		{
			foreach (Brain allSquadBrain2 in Find.SquadBrianManager.allSquadBrains)
			{
				if (allSquadBrain2.faction.IsHostileToward(Faction.OfColony) && allSquadBrain2.faction.def.canFlee)
				{
					State state = allSquadBrain2.graph.states.FirstOrDefault((State st) => st is State_PanicFlee);
					if (state != null)
					{
						allSquadBrain2.GotoState(state);
					}
				}
			}
		});
		listing.DoGap();
		DrawOption("List all assets", delegate
		{
			object[] array = Resources.FindObjectsOfTypeAll(typeof(Mesh));
			object[] array2 = Resources.FindObjectsOfTypeAll(typeof(Material));
			object[] array3 = Resources.FindObjectsOfTypeAll(typeof(Texture));
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("Meshes: " + array.Length);
			stringBuilder.AppendLine("Materials: " + array2.Length);
			stringBuilder.AppendLine("Textures: " + array3.Length);
			Log.Message(stringBuilder.ToString());
		});
		DrawOption("Unload unused assets", delegate
		{
			LongEventHandler.QueueLongEvent(delegate
			{
				Resources.UnloadUnusedAssets();
			}, "Unloading unused assets");
		});
		listing.NewColumn();
		DrawTool("Tool: Incap", delegate
		{
			foreach (Thing item5 in Find.ThingGrid.ThingsAt(Gen.MouseWorldCell()).ToList())
			{
				if (item5 is Pawn pawn)
				{
					pawn.healthTracker.ForceIncap();
				}
			}
		});
		DrawTool("Tool: 10 damage", delegate
		{
			foreach (Thing item6 in Find.ThingGrid.ThingsAt(Gen.MouseWorldCell()).ToList())
			{
				item6.TakeDamage(new DamageInfo(DamageTypeDefOf.Crush, 10, null));
			}
		});
		DrawTool("Tool: 5000 damage", delegate
		{
			foreach (Thing item7 in Find.ThingGrid.ThingsAt(Gen.MouseWorldCell()).ToList())
			{
				item7.TakeDamage(new DamageInfo(DamageTypeDefOf.Crush, 5000, null));
			}
		});
		DrawTool("Tool: Destroy", delegate
		{
			foreach (Thing item8 in Find.ThingGrid.ThingsAt(Gen.MouseWorldCell()).ToList())
			{
				item8.Destroy();
			}
		});
		DrawTool("Tool: Explosion", delegate
		{
			GenExplosion.DoExplosion(Gen.MouseWorldCell(), 3.9f, DamageTypeDefOf.Bomb, null);
		});
		DrawTool("Tool: Lightning strike", delegate
		{
			Find.WeatherManager.eventHandler.AddEvent(new WeatherEvent_LightningStrike(Gen.MouseWorldCell()));
		});
		DrawTool("Tool: Regen section", delegate
		{
			Find.MapDrawer.SectionAt(Gen.MouseWorldCell()).RegenerateAllLayers();
		});
		DrawTool("Tool: Spawn grass seed", delegate
		{
			GenPlantReproduction.TrySpawnSeed(Gen.MouseWorldCell(), ThingDef.Named("PlantPovertyGrass"));
		});
		listing.DoGap();
		DrawTool("Tool: Make hungry", delegate
		{
			foreach (Pawn item9 in (from t in Find.ThingGrid.ThingsAt(Gen.MouseWorldCell())
				where t is Pawn
				select t).Cast<Pawn>())
			{
				if (item9.food != null)
				{
					item9.food.Food.CurLevel = 5f;
					DustPuffFrom(item9);
				}
			}
		});
		DrawTool("Tool: Make tired", delegate
		{
			foreach (Pawn item10 in (from t in Find.ThingGrid.ThingsAt(Gen.MouseWorldCell())
				where t is Pawn
				select t).Cast<Pawn>())
			{
				if (item10.rest != null)
				{
					item10.rest.Rest.CurLevel = 5f;
					DustPuffFrom(item10);
				}
			}
		});
		DrawTool("Tool: Force break wander", delegate
		{
			foreach (Pawn item11 in (from t in Find.ThingGrid.ThingsAt(Gen.MouseWorldCell())
				where t is Pawn
				select t).Cast<Pawn>())
			{
				PsychologyUtility.TryDoMentalBreak(item11, SanityState.DazedWander);
				DustPuffFrom(item11);
			}
		});
		DrawTool("Tool: Force break leave", delegate
		{
			foreach (Pawn item12 in (from t in Find.ThingGrid.ThingsAt(Gen.MouseWorldCell())
				where t is Pawn
				select t).Cast<Pawn>())
			{
				PsychologyUtility.TryDoMentalBreak(item12, SanityState.GiveUpExit);
				DustPuffFrom(item12);
			}
		});
		DrawTool("Tool: Force break psychotic", delegate
		{
			foreach (Pawn item13 in (from t in Find.ThingGrid.ThingsAt(Gen.MouseWorldCell())
				where t is Pawn
				select t).Cast<Pawn>())
			{
				PsychologyUtility.TryDoMentalBreak(item13, SanityState.Psychotic);
				DustPuffFrom(item13);
			}
		});
		DrawTool("Tool: Force interrupt job", delegate
		{
			foreach (Pawn item14 in (from t in Find.ThingGrid.ThingsAt(Gen.MouseWorldCell())
				where t is Pawn
				select t).Cast<Pawn>())
			{
				item14.jobs.EndCurrentJob(JobCondition.ForcedInterrupt);
				DustPuffFrom(item14);
			}
		});
		DrawTool("Tool: Make faction hostile", delegate
		{
			foreach (Pawn item15 in (from t in Find.ThingGrid.ThingsAt(Gen.MouseWorldCell())
				where t is Pawn
				select t).Cast<Pawn>())
			{
				if (item15.Faction != null && !item15.Faction.IsHostileToward(Faction.OfColony))
				{
					item15.Faction.SetHostileTo(Faction.OfColony, hostile: true);
					DustPuffFrom(item15);
				}
			}
		});
		DrawTool("Tool: Make faction neutral", delegate
		{
			foreach (Pawn item16 in (from t in Find.ThingGrid.ThingsAt(Gen.MouseWorldCell())
				where t is Pawn
				select t).Cast<Pawn>())
			{
				if (item16.Faction != null && item16.Faction.IsHostileToward(Faction.OfColony))
				{
					item16.Faction.SetHostileTo(Faction.OfColony, hostile: false);
					DustPuffFrom(item16);
				}
			}
		});
		DrawTool("Tool: Rot 3 days", delegate
		{
			foreach (Thing item17 in Find.ThingGrid.ThingsAt(Gen.MouseWorldCell()))
			{
				if (item17 is ThingWithComponents thingWithComponents)
				{
					CompRottable comp = thingWithComponents.GetComp<CompRottable>();
					if (comp != null)
					{
						comp.age += 60000;
					}
				}
			}
		});
		listing.DoGap();
		DrawOption("Tool: Spawn pawn", delegate
		{
			List<DebugMenuOption> list2 = new List<DebugMenuOption>();
			foreach (PawnKindDef allDef4 in DefDatabase<PawnKindDef>.AllDefs)
			{
				PawnKindDef localKindDef = allDef4;
				list2.Add(new DebugMenuOption(localKindDef.defName, DebugMenuOptionMode.Tool, delegate
				{
					Faction faction = null;
					if (localKindDef.defaultFactionType != null)
					{
						faction = Find.FactionManager.AllFactions.Where((Faction fac) => fac.def == localKindDef.defaultFactionType).FirstOrDefault();
						if (faction == null)
						{
							faction = Find.FactionManager.AllFactions.RandomElement();
							Log.Error(string.Concat("Found no faction to match defaultFactionType ", localKindDef.defaultFactionType, ". Randomly assigning to ", faction, "."));
						}
					}
					Pawn newPawn = PawnGenerator.GeneratePawn(localKindDef, faction);
					GenSpawn.Spawn(newPawn, Gen.MouseWorldCell());
					if (faction != null && faction != Faction.OfColony)
					{
						Brain brain = null;
						if (Find.ListerPawns.PawnsInFaction(faction).Any((Pawn p) => p != newPawn && p.SpawnedInWorld))
						{
							Predicate<Thing> validator = (Thing p) => p != newPawn && p.SpawnedInWorld && ((Pawn)p).GetSquadBrain() != null;
							Pawn p2 = (Pawn)GenClosest.ClosestThingGlobal(newPawn.Position, Find.ListerPawns.PawnsInFaction(faction), 99999f, validator);
							brain = p2.GetSquadBrain();
						}
						if (brain == null)
						{
							State singleState = ((!faction.IsHostileToward(Faction.OfColony)) ? ((State)new State_DefendSelf()) : ((State)new State_Stage(newPawn.Position)));
							StateGraph stateGraph = GraphMaker.SingleStateGraph(singleState);
							brain = BrainMaker.MakeNewBrain(faction, stateGraph);
						}
						brain.AddPawn(newPawn);
					}
				}));
			}
			Find.LayerStack.Add(new Dialog_DebugListerFromList(list2));
		});
		DrawOption("Tool: Try place direct thing", delegate
		{
			Find.LayerStack.Add(new Dialog_DebugListerFromList(DebugThingPlaceDirectHelper.TryPlaceOptionsForStackCount(1, direct: true)));
		});
		DrawOption("Tool: Try place near thing", delegate
		{
			Find.LayerStack.Add(new Dialog_DebugListerFromList(DebugThingPlaceDirectHelper.TryPlaceOptionsForStackCount(1, direct: false)));
		});
		DrawOption("Tool: Try place direct stacks of 25", delegate
		{
			Find.LayerStack.Add(new Dialog_DebugListerFromList(DebugThingPlaceDirectHelper.TryPlaceOptionsForStackCount(25, direct: true)));
		});
		DrawOption("Tool: Try place near stacks of 25", delegate
		{
			Find.LayerStack.Add(new Dialog_DebugListerFromList(DebugThingPlaceDirectHelper.TryPlaceOptionsForStackCount(25, direct: false)));
		});
		DrawOption("Tool: Try place near stacks of 1000", delegate
		{
			Find.LayerStack.Add(new Dialog_DebugListerFromList(DebugThingPlaceDirectHelper.TryPlaceOptionsForStackCount(1000, direct: false)));
		});
		DrawOption("Tool: Spawn weapon", delegate
		{
			List<DebugMenuOption> list = new List<DebugMenuOption>();
			foreach (ThingDef item18 in DefDatabase<ThingDef>.AllDefs.Where((ThingDef def) => def.equipmentType == EquipmentType.Primary))
			{
				ThingDef localDef = item18;
				list.Add(new DebugMenuOption(localDef.label, DebugMenuOptionMode.Tool, delegate
				{
					GenSpawn.Spawn(localDef, Gen.MouseWorldCell());
				}));
			}
			Find.LayerStack.Add(new Dialog_DebugListerFromList(list));
		});
		listing.NewColumn();
		Text.Font = GameFont.Small;
		listing.DoLabelCheckbox("All damage", ref DebugSettings.damageEnabled);
		listing.DoLabelCheckbox("Colonist damage", ref DebugSettings.playerDamageEnabled);
		listing.DoLabelCheckbox("Fast research", ref DebugSettings.fastResearch);
		listing.DoLabelCheckbox("Fast learning", ref DebugSettings.fastLearning);
		listing.DoLabelCheckbox("Fast ecology", ref DebugSettings.fastEcology);
		listing.DoLabelCheckbox("Unlimited power", ref DebugSettings.unlimitedPower);
		listing.DoLabelCheckbox("No mental breaks", ref DebugSettings.forceNoMentalBreaks);
		listing.DoLabelCheckbox("Instant recruit", ref DebugSettings.instantRecruit);
		listing.DoLabelCheckbox("No animals", ref DebugSettings.noAnimals);
		listing.DoLabelCheckbox("No global work searches", ref DebugSettings.noGlobalWorkSearches);
	}

	private void DebugGiveResource(ThingDef resDef, int count)
	{
		Pawn pawn = Find.ListerPawns.FreeColonists.RandomElement();
		int num = count;
		int num2 = 0;
		while (num > 0)
		{
			int num3 = Math.Min(resDef.stackLimit, num);
			num -= num3;
			Thing thing = ThingMaker.MakeThing(resDef);
			thing.stackCount = num3;
			if (!GenPlace.TryPlaceThing(thing, pawn.Position, ThingPlaceMode.Near))
			{
				break;
			}
			num2 += num3;
		}
		Messages.Message(string.Concat("Made ", num2, " ", resDef, " near ", pawn, "."), MessageSound.Benefit);
	}

	private void DustPuffFrom(Thing t)
	{
		if (t is Pawn pawn)
		{
			pawn.drawer.Notify_DebugAffected();
		}
	}
}
