using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using VerseBase;

namespace Verse;

public class PawnDestinationManager
{
	private Dictionary<Faction, Dictionary<Pawn, IntVec3>> reservedDestinations = new Dictionary<Faction, Dictionary<Pawn, IntVec3>>();

	private readonly Material DestinationMat;

	private readonly Material DestinationSelectionMat;

	public PawnDestinationManager()
	{
		reservedDestinations.Clear();
		DestinationMat = MaterialPool.MatFrom("UI/Overlays/ReservedDestinationPNG");
		DestinationSelectionMat = MaterialPool.MatFrom("UI/Overlays/ReservedDestinationSelectionPNG");
		foreach (Faction allFaction in Find.FactionManager.AllFactions)
		{
			RegisterFaction(allFaction);
		}
	}

	public void RegisterFaction(Faction faction)
	{
		reservedDestinations.Add(faction, new Dictionary<Pawn, IntVec3>());
	}

	public void DrawDestinations()
	{
		foreach (KeyValuePair<Pawn, IntVec3> item in reservedDestinations[Faction.OfColony])
		{
			if (!(item.Key.Position == item.Value))
			{
				IntVec3 value = item.Value;
				Vector3 s = new Vector3(1f, 1f, 1f);
				Matrix4x4 matrix = default(Matrix4x4);
				matrix.SetTRS(value.ToVector3ShiftedWithAltitude(AltitudeLayer.MetaOverlays), Quaternion.identity, s);
				Graphics.DrawMesh(MeshPool.plane10, matrix, DestinationMat, 0);
				if (Find.Selector.IsSelected(item.Key))
				{
					Graphics.DrawMesh(MeshPool.plane10, matrix, DestinationSelectionMat, 0);
				}
			}
		}
	}

	public void ReserveDestinationFor(Pawn p, IntVec3 loc)
	{
		if (p.Faction != null)
		{
			Pawn pawn = ReserverOfDestinationForFaction(loc, p.Faction);
			if (pawn == null || pawn == p)
			{
				reservedDestinations[p.Faction][p] = loc;
			}
		}
	}

	public IntVec3 DestinationReservedFor(Pawn p)
	{
		if (p.Faction == null)
		{
			return IntVec3.Invalid;
		}
		if (reservedDestinations[p.Faction].ContainsKey(p))
		{
			return reservedDestinations[p.Faction][p];
		}
		return IntVec3.Invalid;
	}

	public bool DestinationIsReserved(IntVec3 loc)
	{
		foreach (KeyValuePair<Faction, Dictionary<Pawn, IntVec3>> reservedDestination in reservedDestinations)
		{
			foreach (KeyValuePair<Pawn, IntVec3> item in reservedDestination.Value)
			{
				if (item.Value == loc)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool DestinationIsReserved(IntVec3 sq, Pawn searcher)
	{
		if (searcher.Faction == null)
		{
			return false;
		}
		foreach (KeyValuePair<Pawn, IntVec3> item in reservedDestinations[searcher.Faction])
		{
			if (item.Value == sq && item.Key != searcher)
			{
				return true;
			}
		}
		return false;
	}

	private Pawn ReserverOfDestinationForFaction(IntVec3 sq, Faction faction)
	{
		if (faction == null)
		{
			return null;
		}
		foreach (KeyValuePair<Pawn, IntVec3> item in reservedDestinations[faction])
		{
			if (item.Value == sq)
			{
				return item.Key;
			}
		}
		return null;
	}

	public void UnreserveAllFor(Pawn p)
	{
		if (p.Faction != null)
		{
			reservedDestinations[p.Faction].Remove(p);
		}
	}

	public void RemovePawnFromSystem(Pawn p)
	{
		if (p.Faction != null && reservedDestinations[p.Faction].ContainsKey(p))
		{
			reservedDestinations[p.Faction].Remove(p);
		}
	}
}
