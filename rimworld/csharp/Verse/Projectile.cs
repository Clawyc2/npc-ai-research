using System;
using UnityEngine;
using Verse.Sound;
using VerseBase;

namespace Verse;

public abstract class Projectile : ThingWithComponents
{
	protected Vector3 origin;

	protected Vector3 destination;

	protected Thing assignedTarget;

	public bool canFreeIntercept;

	protected Thing launcher;

	private Sustainer ambientSustainer;

	protected ThingDef equipment;

	protected bool landed;

	protected int ticksToImpact;

	public override Vector3 DrawPos => ExactPosition;

	protected int StartingTicksToImpact => (int)Math.Round((origin - destination).magnitude / (def.projectile.speed / 100f));

	protected IntVec3 DestinationCell => new IntVec3(destination);

	public virtual Vector3 ExactPosition
	{
		get
		{
			Vector3 vector = (destination - origin) * (1f - (float)ticksToImpact / (float)StartingTicksToImpact);
			return origin + vector + Vector3.up * def.altitude;
		}
	}

	public virtual Quaternion ExactRotation => Quaternion.LookRotation(destination - origin);

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref origin, "origin");
		Scribe_Values.LookValue(ref destination, "dest");
		Scribe_References.LookReference(ref assignedTarget, "assignedTarget");
		Scribe_Values.LookValue(ref canFreeIntercept, "canFreeIntercept", defaultValue: false);
		Scribe_Defs.LookDef(ref equipment, "equipment");
		if (Scribe.mode == LoadSaveMode.Saving && launcher != null && launcher.Destroyed)
		{
			launcher = null;
		}
		Scribe_References.LookReference(ref launcher, "launcher");
		Scribe_Values.LookValue(ref landed, "landed", defaultValue: false);
		Scribe_Values.LookValue(ref ticksToImpact, "ticksToImpact", 0);
	}

	public void Launch(Thing launcher, TargetPack targ, Thing equipment = null)
	{
		Launch(launcher, base.Position.ToVector3Shifted(), targ);
	}

	public void Launch(Thing launcher, Vector3 origin, TargetPack targ, Thing equipment = null)
	{
		this.launcher = launcher;
		this.origin = origin;
		if (equipment != null)
		{
			this.equipment = equipment.def;
		}
		else
		{
			this.equipment = null;
		}
		if (targ.Thing != null)
		{
			assignedTarget = targ.Thing;
		}
		destination = targ.Loc.ToVector3Shifted() + new Vector3(Rand.Range(-0.3f, 0.3f), 0f, Rand.Range(-0.3f, 0.3f));
		ticksToImpact = StartingTicksToImpact;
		if (!def.projectile.soundAmbient.NullOrUndefined())
		{
			SoundInfo info = SoundInfo.InWorld(this, MaintenanceType.PerTick);
			ambientSustainer = def.projectile.soundAmbient.TrySpawnSustainer(info);
		}
	}

	public override void Tick()
	{
		base.Tick();
		if (landed)
		{
			return;
		}
		ticksToImpact--;
		if (!ExactPosition.InBounds())
		{
			ticksToImpact++;
			base.Position = ExactPosition.ToIntVec3();
			Destroy();
			return;
		}
		base.Position = ExactPosition.ToIntVec3();
		if ((float)ticksToImpact == 60f && Find.TickManager.curTimeSpeed == TimeSpeed.Normal && def.projectile.soundImpactAnticipate != null)
		{
			def.projectile.soundImpactAnticipate.PlayOneShot(this);
		}
		if (ticksToImpact <= 0)
		{
			if (DestinationCell.InBounds())
			{
				base.Position = DestinationCell;
			}
			ImpactSomething();
			return;
		}
		if (ambientSustainer != null)
		{
			ambientSustainer.Maintain();
		}
		if (def.projectile.flyOverhead || !canFreeIntercept || ticksToImpact >= StartingTicksToImpact / 2)
		{
			return;
		}
		foreach (Thing item in Find.ThingGrid.ThingsAt(base.Position))
		{
			if (item.def.Fillage == FillCategory.Full)
			{
				ticksToImpact++;
				Impact(item);
				break;
			}
			if (item.def.category == EntityCategory.Pawn)
			{
				Pawn pawn = (Pawn)item;
				float num;
				if (pawn.Incapacitated)
				{
					num = 0.05f;
				}
				else
				{
					float num2 = (ExactPosition - origin).MagnitudeHorizontal();
					num = ((num2 < 4f) ? 0f : ((!(num2 < 6f)) ? 0.8f : 0.4f));
				}
				if (Rand.Value < num && Find.ThingGrid.ThingAt(base.Position, EntityType.Pawn) is Pawn hitThing)
				{
					Impact(hitThing);
					break;
				}
			}
		}
	}

	public override void Draw()
	{
		Graphics.DrawMesh(MeshPool.plane10, DrawPos, ExactRotation, def.drawMat, 0);
		Comps_Draw();
	}

	private void ImpactSomething()
	{
		if (def.projectile.flyOverhead)
		{
			RoofDef roofDef = Find.RoofGrid.RoofDefAt(base.Position);
			if (roofDef != null && roofDef.isThickRoof)
			{
				def.projectile.soundHitThickRoof.PlayOneShot(base.Position);
				Destroy();
				return;
			}
		}
		if (assignedTarget != null)
		{
			if (assignedTarget is Pawn pawn && pawn.Incapacitated && (origin - destination).MagnitudeHorizontalSquared() > 5f && Rand.Value < 0.2f)
			{
				Impact(null);
			}
			else
			{
				Impact(assignedTarget);
			}
			return;
		}
		Thing thing = Find.ThingGrid.ThingAt(base.Position, EntityType.Pawn);
		if (thing != null)
		{
			Impact(thing);
			return;
		}
		foreach (Thing item in Find.ThingGrid.ThingsAt(base.Position))
		{
			if (item.def.fillPercent > 0f || item.def.passability != 0)
			{
				Impact(item);
				return;
			}
		}
		Impact(null);
	}

	protected virtual void Impact(Thing hitThing)
	{
		Destroy();
	}

	public void ForceInstantImpact()
	{
		if (!DestinationCell.InBounds())
		{
			Destroy();
			return;
		}
		ticksToImpact = 0;
		base.Position = DestinationCell;
		ImpactSomething();
	}
}
