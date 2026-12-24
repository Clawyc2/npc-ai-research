using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using VerseBase;

namespace Verse.AI;

public class ReservationManager : Saveable
{
	public List<ThingReservation> reservations = new List<ThingReservation>();

	private static readonly Material DebugReservedThingIcon = MaterialPool.MatFrom("UI/Overlays/ReservedForWork", MatBases.Cutout);

	public void ExposeData()
	{
		Scribe_Collections.LookList(ref reservations, "reservations", LookMode.Deep);
		if (Scribe.mode != LoadSaveMode.PostLoadInit)
		{
			return;
		}
		foreach (ThingReservation item in reservations.ToList())
		{
			if (item.target.Thing != null && item.target.Thing.Destroyed)
			{
				Log.Error(string.Concat("Loaded reservation with destroyed target: ", item, ". Deleting it..."));
				reservations.Remove(item);
			}
			if (item.reserver != null && item.reserver.Destroyed)
			{
				Log.Error(string.Concat("Loaded reservation with destroyed claimant: ", item, ". Deleting it..."));
				reservations.Remove(item);
			}
			if (item.reserver == null)
			{
				Log.Error(string.Concat("Loaded reservation with null claimant: ", item, ". Deleting it..."));
				reservations.Remove(item);
			}
		}
	}

	public bool CanReserve(Pawn pawn, TargetPack target, ReservationType resType)
	{
		int count = reservations.Count;
		for (int i = 0; i < count; i++)
		{
			ThingReservation thingReservation = reservations[i];
			if (thingReservation.target == target && thingReservation.type == resType && (thingReservation.Faction == pawn.Faction || !thingReservation.Faction.IsHostileToward(pawn.Faction)))
			{
				if (pawn == thingReservation.reserver)
				{
					return true;
				}
				return false;
			}
		}
		return true;
	}

	public bool TryReserve(Pawn pawn, TargetPack target, ReservationType resType)
	{
		if (ReserverOf(target, pawn.Faction) == pawn)
		{
			return true;
		}
		if (target.ThingDestroyed)
		{
			Log.Warning(string.Concat(pawn, " tried to reserve destroyed thing ", target, " for ", resType));
			return false;
		}
		if (!CanReserve(pawn, target, resType))
		{
			Log.Error(string.Concat("Could not reserve ", target, " for ", pawn, " doing work ", resType, ". Existing reserver: ", ReserverOf(target, resType, pawn.Faction), "."));
			return false;
		}
		reservations.Add(new ThingReservation(pawn, resType, target));
		return true;
	}

	public void Release(TargetPack target, ReservationType rType, Pawn pawn)
	{
		if (target.ThingDestroyed)
		{
			Log.Warning(string.Concat("Releasing destroyed thing ", target, " for ", rType));
		}
		ThingReservation thingReservation = null;
		for (int i = 0; i < reservations.Count; i++)
		{
			ThingReservation thingReservation2 = reservations[i];
			if (thingReservation2.target == target && thingReservation2.type == rType && thingReservation2.reserver == pawn)
			{
				thingReservation = thingReservation2;
				break;
			}
		}
		if (thingReservation == null && !target.ThingDestroyed)
		{
			Log.Error(string.Concat("Tried to release ", target, " for ", rType, " that wasn't reserved by ", pawn, "."));
		}
		else
		{
			reservations.Remove(thingReservation);
		}
	}

	public void ReleaseAllForTarget(Thing t)
	{
		reservations.RemoveAll((ThingReservation r) => r.target.Thing != null && r.target.Thing == t);
	}

	public void ReleaseAllClaimedBy(Pawn pawn)
	{
		reservations.RemoveAll((ThingReservation r) => r.reserver == pawn);
	}

	public bool IsReserved(TargetPack target, ReservationType resType, Faction faction)
	{
		return ReserverOf(target, resType, faction) != null;
	}

	public Pawn ReserverOf(TargetPack target, ReservationType resType, Faction faction)
	{
		int count = reservations.Count;
		for (int i = 0; i < count; i++)
		{
			ThingReservation thingReservation = reservations[i];
			if (thingReservation.target == target && thingReservation.type == resType && thingReservation.Faction == faction)
			{
				return thingReservation.reserver;
			}
		}
		return null;
	}

	public Pawn ReserverOf(TargetPack target, Faction faction)
	{
		int count = reservations.Count;
		for (int i = 0; i < count; i++)
		{
			ThingReservation thingReservation = reservations[i];
			if (thingReservation.target == target && thingReservation.Faction == faction)
			{
				return thingReservation.reserver;
			}
		}
		return null;
	}

	public void DebugDrawReservations()
	{
		foreach (ThingReservation reservation in reservations)
		{
			if (reservation.target.Thing != null)
			{
				if (reservation.target.Thing.SpawnedInWorld)
				{
					Thing thing = reservation.target.Thing;
					Vector3 s = new Vector3(thing.RotatedSize.x, 1f, thing.RotatedSize.z);
					Matrix4x4 matrix = default(Matrix4x4);
					matrix.SetTRS(thing.DrawPos + Vector3.up * 0.1f, Quaternion.identity, s);
					Graphics.DrawMesh(MeshPool.plane10, matrix, DebugReservedThingIcon, 0);
					GenDraw.DrawLineBetween(reservation.reserver.DrawPos, reservation.target.Thing.DrawPos);
				}
				else
				{
					Graphics.DrawMesh(MeshPool.plane03, reservation.reserver.DrawPos + Vector3.up + new Vector3(0.5f, 0f, 0.5f), Quaternion.identity, DebugReservedThingIcon, 0);
				}
			}
			else
			{
				Graphics.DrawMesh(MeshPool.plane10, reservation.target.Loc.ToVector3ShiftedWithAltitude(AltitudeLayer.MetaOverlays), Quaternion.identity, DebugReservedThingIcon, 0);
				GenDraw.DrawLineBetween(reservation.reserver.DrawPos, reservation.target.Loc.ToVector3ShiftedWithAltitude(AltitudeLayer.MetaOverlays));
			}
		}
	}
}
