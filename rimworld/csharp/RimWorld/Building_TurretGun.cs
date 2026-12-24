using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Verse;
using Verse.AI;

namespace RimWorld;

public class Building_TurretGun : Building_Turret
{
	public Equipment gun;

	protected TurretTop top;

	protected CompPowerTrader powerComp;

	protected CompMannable mannableComp;

	protected TargetPack currentTargetInt = TargetPack.Invalid;

	protected int burstWarmupTicksLeft;

	protected int burstCooldownTicksLeft;

	public override TargetPack CurrentTarget => currentTargetInt;

	private bool WarmingUp => burstWarmupTicksLeft > 0;

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		powerComp = GetComp<CompPowerTrader>();
		mannableComp = GetComp<CompMannable>();
		gun = (Equipment)ThingMaker.MakeThing(def.building.turretGunDef);
		gun.InitVerb();
		gun.verb.owner = this;
		gun.verb.castCompleteCallback = BurstComplete;
		top = new TurretTop(this);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref burstCooldownTicksLeft, "burstCooldownTicksLeft", 0);
	}

	public override void OrderAttack(TargetPack targ)
	{
		if ((targ.Loc - base.Position).LengthHorizontal < gun.verb.verbProps.minRange)
		{
			Messages.Message("MessageTargetBelowMinimumRange".Translate());
		}
		else if ((targ.Loc - base.Position).LengthHorizontal > gun.verb.verbProps.range)
		{
			Messages.Message("MessageTargetBeyondMaximumRange".Translate());
		}
		else
		{
			forcedTarget = targ;
		}
	}

	public override void Tick()
	{
		base.Tick();
		if ((powerComp != null && !powerComp.PowerOn) || (mannableComp != null && !mannableComp.MannedNow))
		{
			return;
		}
		gun.verb.VerbTick();
		if (stunner.Stunned || gun.verb.state == VerbState.Bursting)
		{
			return;
		}
		if (WarmingUp)
		{
			burstWarmupTicksLeft--;
			if (burstWarmupTicksLeft == 0)
			{
				BeginBurst();
			}
		}
		else
		{
			if (burstCooldownTicksLeft > 0)
			{
				burstCooldownTicksLeft--;
			}
			if (burstCooldownTicksLeft == 0)
			{
				TryStartShootSomething();
			}
		}
		top.TurretTopTick();
	}

	protected void TryStartShootSomething()
	{
		if (gun.verb.verbProps.projectileDef.projectile.flyOverhead && Find.RoofGrid.Roofed(base.Position))
		{
			return;
		}
		if (forcedTarget.Valid)
		{
			currentTargetInt = forcedTarget;
		}
		else
		{
			currentTargetInt = TryFindNewTarget();
		}
		if (currentTargetInt.Valid)
		{
			if (def.building.turretBurstWarmupTicks > 0)
			{
				burstWarmupTicksLeft = def.building.turretBurstWarmupTicks;
			}
			else
			{
				BeginBurst();
			}
		}
	}

	protected TargetPack TryFindNewTarget()
	{
		Thing searcher;
		Faction faction;
		if (mannableComp != null && mannableComp.MannedNow)
		{
			searcher = mannableComp.ManningPawn;
			faction = mannableComp.ManningPawn.Faction;
		}
		else
		{
			searcher = this;
			faction = base.Faction;
		}
		if (gun.verb.verbProps.projectileDef.projectile.flyOverhead && faction.IsHostileToward(Faction.OfColony) && Rand.Value < 0.5f && Find.ListerBuildings.allBuildingsColonist.Count > 0)
		{
			return Find.ListerBuildings.allBuildingsColonist.RandomListElement();
		}
		return GenAI.BestShootTargetFromCurrentPosition(base.Position, searcher, IsValidTarget, gun.def.verb.range, gun.def.verb.minRange, !gun.def.verb.projectileDef.projectile.flyOverhead, !gun.def.verb.ai_IsIncendiary);
	}

	private bool IsValidTarget(Thing t)
	{
		if (t is Pawn p)
		{
			if (gun.verb.verbProps.projectileDef.projectile.flyOverhead)
			{
				RoofDef roofDef = Find.RoofGrid.RoofDefAt(t.Position);
				if (roofDef != null && roofDef.isThickRoof)
				{
					return false;
				}
			}
			return !GenAI.MachinesLike(base.Faction, p);
		}
		return true;
	}

	protected void BeginBurst()
	{
		gun.verb.TryStartCastOn(CurrentTarget);
	}

	protected void BurstComplete()
	{
		if (def.building.turretBurstCooldownTicks >= 0)
		{
			burstCooldownTicksLeft = def.building.turretBurstCooldownTicks;
		}
		else
		{
			burstCooldownTicksLeft = def.building.turretGunDef.verb.cooldownTicks;
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		string inspectString = base.GetInspectString();
		if (!inspectString.NullOrEmpty())
		{
		}
		stringBuilder.AppendLine(inspectString);
		stringBuilder.AppendLine("GunInstalled".Translate() + ": " + gun.Label);
		if (gun.verb.verbProps.minRange > 0f)
		{
			stringBuilder.AppendLine("MinimumRange".Translate() + ": " + gun.verb.verbProps.minRange.ToString("F0"));
		}
		if (burstCooldownTicksLeft > 0)
		{
			stringBuilder.AppendLine("CanFireIn".Translate() + ": " + burstCooldownTicksLeft.TickstoSecondsString());
		}
		return stringBuilder.ToString();
	}

	public override void Draw()
	{
		top.DrawTurret();
		base.Draw();
	}

	public override void DrawExtraSelectionOverlays()
	{
		float range = def.building.turretGunDef.verb.range;
		if (range < 90f)
		{
			GenDraw.DrawRadiusRing(base.Position, range);
		}
		float minRange = def.building.turretGunDef.verb.minRange;
		if (minRange < 90f && minRange > 0.1f)
		{
			GenDraw.DrawRadiusRing(base.Position, minRange);
		}
		if (burstWarmupTicksLeft > 0)
		{
			int degreesWide = (int)((float)burstWarmupTicksLeft * 0.5f);
			GenDraw.DrawAimPie(this, CurrentTarget, degreesWide, (float)def.size.x * 0.5f);
		}
	}

	public override IEnumerable<Command> GetCommands()
	{
		foreach (Command command in base.GetCommands())
		{
			yield return command;
		}
		bool mannedByColonist = false;
		if (mannableComp != null && mannableComp.ManningPawn != null && mannableComp.ManningPawn.Faction == Faction.OfColony)
		{
			mannedByColonist = true;
		}
		if (base.Faction == Faction.OfColony || mannedByColonist)
		{
			yield return new Command_Verb
			{
				defaultLabel = "CommandSetForceAttackTarget".Translate(),
				defaultDesc = "CommandSetForceAttackTargetDesc".Translate(),
				icon = ContentFinder<Texture2D>.Get("UI/Commands/Attack"),
				verb = gun.verb,
				hotKey = KeyCode.C
			};
			Command_Action stop = new Command_Action
			{
				defaultLabel = "CommandStopForceAttack".Translate(),
				defaultDesc = "CommandStopForceAttackDesc".Translate(),
				icon = ContentFinder<Texture2D>.Get("UI/Commands/Halt"),
				action = delegate
				{
					forcedTarget = TargetPack.Invalid;
				}
			};
			if (!forcedTarget.Valid)
			{
				stop.Disable("CommandStopAttackFailNotForceAttacking".Translate());
			}
			stop.hotKey = KeyCode.X;
			yield return stop;
		}
	}
}
