using System.Collections.Generic;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;
using VerseBase;

namespace RimWorld;

public class Building_Door : Building
{
	private const int AutomaticCloseDelayTicks = 60;

	private const int VisualOpenTicksMax = 10;

	private const float VisualDoorOffsetStart = 0f;

	private const float VisualDoorOffsetEnd = 0.5f;

	public CompPowerTrader powerComp;

	public bool isOpen;

	protected int ticksUntilClose;

	protected int visualTicksOpen;

	public bool CloseBlocked
	{
		get
		{
			foreach (Thing item in Find.ThingGrid.ThingsAt(base.Position))
			{
				if (item.def.category == EntityCategory.Pawn || item.def.category == EntityCategory.Item)
				{
					return true;
				}
			}
			return false;
		}
	}

	public bool DoorPowerOn => powerComp != null && powerComp.PowerOn;

	public int PathCostToOpenNow
	{
		get
		{
			if (DoorPowerOn)
			{
				return 0;
			}
			return 80;
		}
	}

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		powerComp = GetComp<CompPowerTrader>();
	}

	public override void Tick()
	{
		base.Tick();
		if (!isOpen && visualTicksOpen > 0)
		{
			visualTicksOpen--;
		}
		if (!isOpen)
		{
			return;
		}
		if (visualTicksOpen < 10)
		{
			visualTicksOpen++;
		}
		if (Find.ThingGrid.CellContains(base.Position, EntityType.Pawn))
		{
			ticksUntilClose = 60;
			return;
		}
		ticksUntilClose--;
		if (DoorPowerOn && ticksUntilClose <= 0)
		{
			DoorTryClose();
		}
	}

	public void Notify_PawnApproaching(Pawn p)
	{
		if (WillOpenFor(p) && DoorPowerOn)
		{
			DoorOpen();
		}
	}

	public virtual bool WillOpenFor(Pawn p)
	{
		if (p.inventory != null && p.inventory.container.Contains(ThingDefOf.DoorKey))
		{
			return true;
		}
		return GenAI.MachinesLike(base.Faction, p);
	}

	public override bool BlocksPawn(Pawn p)
	{
		if (isOpen)
		{
			return false;
		}
		return !WillOpenFor(p);
	}

	protected void DoorOpen()
	{
		isOpen = true;
		ticksUntilClose = 60;
		if (DoorPowerOn)
		{
			def.building.soundDoorOpenPowered.PlayOneShot(base.Position);
		}
		else
		{
			def.building.soundDoorOpenManual.PlayOneShot(base.Position);
		}
	}

	protected void DoorTryClose()
	{
		if (!CloseBlocked)
		{
			isOpen = false;
			if (DoorPowerOn)
			{
				def.building.soundDoorClosePowered.PlayOneShot(base.Position);
			}
			else
			{
				def.building.soundDoorCloseManual.PlayOneShot(base.Position);
			}
		}
	}

	public void StartManualOpenBy(Pawn opener)
	{
		DoorOpen();
	}

	public void StartManualCloseBy(Pawn closer)
	{
		DoorTryClose();
	}

	public override void Draw()
	{
		rotation = DoorRotationAt(base.Position);
		float num = (float)visualTicksOpen / 10f;
		float num2 = 0f + 0.5f * num;
		for (int i = 0; i < 2; i++)
		{
			Vector3 vector = default(Vector3);
			Mesh mesh;
			if (i == 0)
			{
				vector = new Vector3(0f, 0f, -1f);
				mesh = MeshPool.plane10;
			}
			else
			{
				vector = new Vector3(0f, 0f, 1f);
				mesh = MeshPool.plane10Flip;
			}
			IntRot intRot = rotation;
			intRot.Rotate(RotationDirection.Clockwise);
			vector = intRot.AsQuat * vector;
			Vector3 drawPos = DrawPos;
			drawPos.y = Altitudes.AltitudeFor(AltitudeLayer.DoorMoveable);
			drawPos += vector * num2;
			Graphics.DrawMesh(mesh, drawPos, rotation.AsQuat, def.drawMat, 0);
		}
		Comps_Draw();
	}

	private static int AlignQualityAgainst(IntVec3 sq)
	{
		if (!sq.InBounds())
		{
			return 0;
		}
		if (!sq.Walkable())
		{
			return 9;
		}
		List<Thing> list = Find.ThingGrid.ThingsListAt(sq);
		for (int i = 0; i < list.Count; i++)
		{
			Thing thing = list[i];
			if (thing.def.eType == EntityType.Door)
			{
				return 1;
			}
			Thing thing2 = thing as Blueprint;
			if (thing2 != null)
			{
				if (thing2.def.entityDefToBuild.passability == Traversability.Impassable)
				{
					return 9;
				}
				if (thing2.def.eType == EntityType.Door)
				{
					return 1;
				}
			}
		}
		return 0;
	}

	public static IntRot DoorRotationAt(IntVec3 loc)
	{
		int num = 0;
		int num2 = 0;
		num += AlignQualityAgainst(loc + IntVec3.east);
		num += AlignQualityAgainst(loc + IntVec3.west);
		num2 += AlignQualityAgainst(loc + IntVec3.north);
		num2 += AlignQualityAgainst(loc + IntVec3.south);
		if (num >= num2)
		{
			return IntRot.north;
		}
		return IntRot.east;
	}
}
