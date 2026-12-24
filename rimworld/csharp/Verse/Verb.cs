using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public class Verb
{
	public VerbProperties verbProps;

	public Thing owner;

	public Equipment equipment;

	public VerbState state;

	protected TargetPack currentTarget = null;

	protected int burstShotsLeft;

	protected int ticksToNextBurstShot;

	public Action castCompleteCallback;

	public Pawn OwnerPawn => owner as Pawn;

	public bool OwnerIsPawn => owner is Pawn;

	public bool MeleeRange => verbProps.range < 1.1f;

	protected virtual int ShotsPerBurst => 1;

	public virtual string TooltipText => verbProps.label + ": " + InfoTextShort;

	public virtual Texture2D UIIcon
	{
		get
		{
			if (equipment != null)
			{
				return equipment.def.uiIcon;
			}
			return BaseContent.BadTex;
		}
	}

	public virtual string InfoTextShort => verbProps.description;

	public virtual string InfoTextFull => InfoTextShort;

	public bool TryStartCastOn(TargetPack castTarg)
	{
		if (owner == null)
		{
			Log.Error("Verb needs owner to work.");
			return false;
		}
		if (state == VerbState.Bursting || !CanHitTarget(castTarg))
		{
			return false;
		}
		currentTarget = castTarg;
		if (OwnerIsPawn && verbProps.warmupTicks > 0)
		{
			if (!TryFindShootLineFromTo(owner.Position, castTarg, out var shootLine))
			{
				return false;
			}
			OwnerPawn.drawer.Notify_WarmingCastAlongLine(shootLine, owner.Position);
			OwnerPawn.stances.SetStance(new Stance_Warmup(verbProps.warmupTicks, castTarg, InitCast));
		}
		else
		{
			InitCast();
		}
		if (castTarg.HasThing && (castTarg.Thing.def.eType == EntityType.Pawn || castTarg.Thing.def.eType == EntityType.Building_Turret) && castTarg.Thing.Faction == Faction.OfColony && owner.HostileTo(Faction.OfColony))
		{
			Find.TickManager.slower.SignalForceNormalSpeed();
		}
		return true;
	}

	protected virtual void InitCast()
	{
		burstShotsLeft = ShotsPerBurst;
		state = VerbState.Bursting;
		TryFireNextBurstShot();
	}

	public void VerbTick()
	{
		if (state == VerbState.Bursting)
		{
			ticksToNextBurstShot--;
			if (ticksToNextBurstShot <= 0)
			{
				TryFireNextBurstShot();
			}
		}
	}

	protected void TryFireNextBurstShot()
	{
		if (TryShotSpecialEffect())
		{
			if (verbProps.fireSound != null)
			{
				verbProps.fireSound.PlayOneShot(owner.Position);
			}
			if (OwnerIsPawn)
			{
				if (OwnerPawn.thinker == null)
				{
					return;
				}
				OwnerPawn.MindState.Notify_EngagedTarget();
			}
			burstShotsLeft--;
		}
		else
		{
			burstShotsLeft = 0;
		}
		if (burstShotsLeft > 0)
		{
			ticksToNextBurstShot = verbProps.ticksBetweenBurstShots;
			if (OwnerIsPawn)
			{
				OwnerPawn.stances.SetStance(new Stance_Cooldown(verbProps.ticksBetweenBurstShots, currentTarget));
			}
			return;
		}
		state = VerbState.Idle;
		if (OwnerIsPawn)
		{
			OwnerPawn.stances.SetStance(new Stance_Cooldown(verbProps.cooldownTicks, currentTarget));
		}
		if (castCompleteCallback != null)
		{
			castCompleteCallback();
		}
	}

	protected virtual bool TryShotSpecialEffect()
	{
		return false;
	}

	public void Notify_PickedUp()
	{
		state = VerbState.Idle;
		currentTarget = null;
		burstShotsLeft = 0;
		ticksToNextBurstShot = 0;
		castCompleteCallback = null;
	}

	public override string ToString()
	{
		return verbProps.label;
	}

	public virtual float HighlightFieldRadiusAroundTarget()
	{
		return 0f;
	}

	public bool CanHitTarget(TargetPack Targ)
	{
		return CanHitTargetFrom(owner.Position, Targ);
	}

	public virtual bool CanHitTargetFrom(IntVec3 pos, TargetPack targ)
	{
		if (targ.Thing != null && targ.Thing == owner)
		{
			return verbProps.targetParams.canTargetSelf;
		}
		ShootLine shootLine;
		return TryFindShootLineFromTo(pos, targ, out shootLine);
	}

	public bool TryFindShootLineFromTo(IntVec3 sourceRoot, TargetPack targ, out ShootLine shootLine)
	{
		if (MeleeRange)
		{
			if ((targ.HasThing && sourceRoot.AdjacentTo8WayOrInside(targ.Thing)) || (!targ.HasThing && sourceRoot.AdjacentTo8WayOrInside(targ.Loc)))
			{
				shootLine = new ShootLine(sourceRoot, targ.Loc);
				return true;
			}
			shootLine = default(ShootLine);
			return false;
		}
		float lengthHorizontalSquared = (sourceRoot - targ.Loc).LengthHorizontalSquared;
		if (lengthHorizontalSquared > verbProps.range * verbProps.range || lengthHorizontalSquared < verbProps.minRange * verbProps.minRange)
		{
			shootLine = default(ShootLine);
			return false;
		}
		if (!verbProps.NeedsLineOfSight)
		{
			shootLine = new ShootLine(sourceRoot, targ.Loc);
			return true;
		}
		IEnumerable<IntVec3> enumerable = ((!OwnerIsPawn) ? GenAdj.CellsOccupiedBy(owner) : ShootLeanUtility.ShootingSourcesFromTo(sourceRoot, targ.Loc));
		foreach (IntVec3 item in enumerable)
		{
			if (targ.Thing != null)
			{
				foreach (IntVec3 item2 in ShootLeanUtility.ShootableSquaresOf(targ.Thing))
				{
					if (CanCastBetweenSquaresIgnoringRange(item, item2))
					{
						shootLine = new ShootLine(item, item2);
						return true;
					}
				}
			}
			else if (CanCastBetweenSquaresIgnoringRange(item, targ.Loc))
			{
				shootLine = new ShootLine(item, targ.Loc);
				return true;
			}
		}
		shootLine = default(ShootLine);
		return false;
	}

	private bool CanCastBetweenSquaresIgnoringRange(IntVec3 sourceSq, IntVec3 targetLoc)
	{
		if (verbProps.mustCastOnOpenGround && (!targetLoc.Standable() || Find.ThingGrid.CellContains(targetLoc, EntityCategory.Pawn)))
		{
			return false;
		}
		if (verbProps.requireLineOfSight && !GenSight.LineOfSight(sourceSq, targetLoc, skipFirstSquare: true))
		{
			return false;
		}
		return true;
	}
}
