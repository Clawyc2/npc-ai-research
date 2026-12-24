using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public static class RoofCollapseChecker
{
	private const float RoofMaxSupportDistance = 5.9f;

	private const int CrushDamageAmount = 75;

	private static List<IntVec3> collapsingSquares;

	private static List<Thing> crushedThingsThisFrame;

	private static readonly int NumRadialSq;

	private static readonly SoundDef RoofCollapseSound;

	static RoofCollapseChecker()
	{
		collapsingSquares = new List<IntVec3>();
		crushedThingsThisFrame = new List<Thing>();
		RoofCollapseSound = SoundDef.Named("RoofCollapse");
		NumRadialSq = GenRadial.NumCellsInRadius(5.9f);
	}

	public static void RoofCollapseCheckerUpdate_First()
	{
		if (collapsingSquares.Count <= 0)
		{
			return;
		}
		foreach (IntVec3 collapsingSquare in collapsingSquares)
		{
			DropRoofInSquare(collapsingSquare);
		}
		foreach (IntVec3 collapsingSquare2 in collapsingSquares)
		{
			RoofDef roofDef = Find.RoofGrid.RoofDefAt(collapsingSquare2);
			foreach (ThingAmount filthLeaving in roofDef.filthLeavings)
			{
				FilthMaker.MakeFilth(collapsingSquare2, filthLeaving.thingDef, filthLeaving.count);
			}
			if (!roofDef.isThickRoof)
			{
				Find.RoofGrid.SetRoof(collapsingSquare2, null);
			}
		}
		if (crushedThingsThisFrame.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("RoofCollapsed".Translate());
			stringBuilder.AppendLine("\n " + "TheseThingsCrushed".Translate());
			HashSet<string> hashSet = new HashSet<string>();
			foreach (Thing item2 in crushedThingsThisFrame)
			{
				string item = item2.LabelShort;
				if (item2.def.category == EntityCategory.Pawn)
				{
					item = item2.Label;
				}
				if (!hashSet.Contains(item))
				{
					hashSet.Add(item);
				}
			}
			foreach (string item3 in hashSet)
			{
				stringBuilder.AppendLine("    -" + item3);
			}
			crushedThingsThisFrame.Clear();
			Letter let = new Letter(stringBuilder.ToString(), GameEventType.BadNonUrgent, collapsingSquares[0]);
			Find.LetterStack.ReceiveLetter(let);
		}
		else
		{
			string messageText = "RoofCollapsed".Translate();
			Messages.Message(messageText, MessageSound.Negative);
		}
		RoofCollapseSound.PlayOneShot(collapsingSquares[0]);
		collapsingSquares.Clear();
	}

	private static bool CareAboutCrushed(Thing t)
	{
		if (t.def.category != EntityCategory.Building && t.def.category != EntityCategory.Pawn && t.def.category != EntityCategory.Item)
		{
			return false;
		}
		if (!t.def.destroyable || t.def.eType == EntityType.Filth || t.def.eType == EntityType.Chunk || t.def.category == EntityCategory.Plant)
		{
			return false;
		}
		return true;
	}

	private static void DropRoofInSquare(IntVec3 sq)
	{
		RoofDef roofDef = Find.RoofGrid.RoofDefAt(sq);
		if (roofDef.collapseLeavingThingDef != null && roofDef.collapseLeavingThingDef.passability == Traversability.Impassable)
		{
			foreach (Thing item in Find.ThingGrid.ThingsAt(sq).ToList())
			{
				if (!crushedThingsThisFrame.Contains(item) && CareAboutCrushed(item))
				{
					crushedThingsThisFrame.Add(item);
				}
				item.Destroy();
			}
		}
		else
		{
			foreach (Thing item2 in Find.ThingGrid.ThingsAt(sq).ToList())
			{
				if (!crushedThingsThisFrame.Contains(item2) && CareAboutCrushed(item2))
				{
					crushedThingsThisFrame.Add(item2);
				}
				DamageInfo dinfo = new DamageInfo(part: new BodyPartDamageInfo(BodyPartHeight.Top, BodyPartDepth.Outside), def: DamageTypeDefOf.Crush, amount: 75, instigator: null);
				item2.TakeDamage(dinfo);
			}
			Thing building = sq.GetBuilding();
			if (building != null && !building.Destroyed)
			{
				if (!crushedThingsThisFrame.Contains(building) && CareAboutCrushed(building))
				{
					crushedThingsThisFrame.Add(building);
				}
				building.Destroy();
			}
		}
		if (roofDef.collapseLeavingThingDef != null)
		{
			Thing thing = GenSpawn.Spawn(roofDef.collapseLeavingThingDef, sq);
			if (thing.def.rotatable)
			{
				thing.rotation = IntRot.random;
			}
		}
		for (int i = 0; i < 2; i++)
		{
			Vector3 spawnLoc = sq.ToVector3Shifted();
			spawnLoc += Gen.RandomHorizontalVector(0.6f);
			MoteMaker.ThrowDustPuff(spawnLoc, 2f);
		}
	}

	public static void Notify_RoofHolderDestroyed(Thing t)
	{
		if (!Map.Initialized)
		{
			return;
		}
		RoofGrid roofGrid = Find.RoofGrid;
		for (int i = 0; i < NumRadialSq; i++)
		{
			IntVec3 intVec = t.Position + GenRadial.RadialPattern[i];
			if (intVec.InBounds() && roofGrid.Roofed(intVec.x, intVec.z) && !IsSupported(intVec))
			{
				collapsingSquares.Add(intVec);
			}
		}
	}

	public static bool IsSupported(IntVec3 roofLoc)
	{
		BuildingGrid buildingGrid = Find.BuildingGrid;
		for (int i = 0; i < NumRadialSq; i++)
		{
			IntVec3 intVec = roofLoc + GenRadial.RadialPattern[i];
			if (!intVec.InBounds())
			{
				continue;
			}
			Thing thing = buildingGrid.buildingGrid[CellIndices.CellToIndex(intVec)];
			if (thing != null && thing.def.holdsRoof)
			{
				if (DebugDrawSettings.drawRoofs)
				{
					Find.DebugDrawer.FlashCell(intVec, string.Empty, 50);
					Find.DebugDrawer.FlashCell(roofLoc, string.Empty, 99);
				}
				return true;
			}
		}
		return false;
	}
}
