using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public class TutorPointer_MineMinerals : TutorPointer
{
	private List<Thing> mineables;

	protected override string LabelText => "Designate these minerals for mining with the Architect menu.";

	protected override Vector3 Location
	{
		get
		{
			if (mineables == null)
			{
				InitializePointer();
			}
			IntVec3 intVec = default(IntVec3);
			int num = 0;
			foreach (Thing mineable in mineables)
			{
				if (!mineable.Destroyed)
				{
					num++;
					intVec += mineable.Position;
				}
			}
			return intVec.ToVector3Shifted() / num;
		}
	}

	public override bool Relevant
	{
		get
		{
			if (mineables == null)
			{
				InitializePointer();
			}
			int num = 0;
			int num2 = 0;
			foreach (Thing mineable in mineables)
			{
				if (mineable.Destroyed)
				{
					num2++;
				}
				else if (Find.DesignationManager.DesignationAt(mineable.Position, DesignationDefOf.Mine) != null)
				{
					num++;
				}
			}
			return num < Mathf.Min(6, mineables.Count - num2);
		}
	}

	public override void InitializePointer()
	{
		mineables = new List<Thing>();
		Thing thing = null;
		int num = GenRadial.NumCellsInRadius(15f);
		for (int i = 0; i < num; i++)
		{
			IntVec3 c = MapGenerator.PlayerStartSpot + GenRadial.RadialPattern[i];
			Thing building = c.GetBuilding();
			if (building != null && building.def.defName == "Mineral")
			{
				thing = building;
				break;
			}
		}
		if (thing == null)
		{
			return;
		}
		int num2 = GenRadial.NumCellsInRadius(10f);
		for (int j = 0; j < num2; j++)
		{
			IntVec3 c2 = thing.Position + GenRadial.RadialPattern[j];
			Thing building2 = c2.GetBuilding();
			if (building2 != null && building2.def.defName == "Mineral")
			{
				mineables.Add(building2);
			}
		}
	}

	public override void ExposeData()
	{
		base.ExposeData();
	}
}
