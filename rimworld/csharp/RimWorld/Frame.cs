using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using Verse;
using Verse.Sound;
using VerseBase;

namespace RimWorld;

public class Frame : Building, Constructible, ThingContainerGiver
{
	protected const float UnderfieldOverdrawFactor = 1.15f;

	protected const float CenterOverdrawFactor = 0.5f;

	public ThingContainer resourceContainer;

	public float workDone;

	protected static readonly Material UnderfieldMat = MaterialPool.MatFrom("Things/Building/BuildingFrame/Underfield", MatBases.Transparent);

	protected static readonly Material CenterMat = MaterialPool.MatFrom("Things/Building/BuildingFrame/Center");

	protected static readonly Material MetalCornerMat = MaterialPool.MatFrom("Things/Building/BuildingFrame/MetalCorner");

	protected static readonly Material WoodCornerMat = MaterialPool.MatFrom("Things/Building/BuildingFrame/WoodCorner");

	protected static readonly Material DirtCornerMat = MaterialPool.MatFrom("Things/Building/BuildingFrame/DirtCorner");

	protected static readonly Material MetalTileMat = MaterialPool.MatFrom("Things/Building/BuildingFrame/MetalTile");

	protected static readonly Material WoodTileMat = MaterialPool.MatFrom("Things/Building/BuildingFrame/WoodTile");

	protected static readonly Material DirtTileMat = MaterialPool.MatFrom("Things/Building/BuildingFrame/DirtTile");

	private static readonly SoundDef BuildingCompleteSound = SoundDef.Named("BuildingComplete");

	public float PercentComplete => workDone / def.entityDefToBuild.workToBuild;

	public override string Label => def.entityDefToBuild.label + "FrameLabelExtra".Translate();

	public float WorkLeft => def.entityDefToBuild.workToBuild - workDone;

	public Frame()
	{
		resourceContainer = new ThingContainer(this, oneStackOnly: false);
	}

	public ThingContainer GetContainer()
	{
		return resourceContainer;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref workDone, "workDone", 0f);
		Scribe_Deep.LookDeep(ref resourceContainer, "resourceContainer", this);
	}

	public IEnumerable<ThingAmount> NeededResources()
	{
		foreach (ThingAmount cost in def.entityDefToBuild.costList)
		{
			int numHaveAlready = resourceContainer.NumContained(cost.thingDef);
			int debt = cost.count - numHaveAlready;
			if (debt > 0)
			{
				yield return new ThingAmount(cost.thingDef, debt);
			}
		}
	}

	public void CompleteConstruction()
	{
		resourceContainer.Clear();
		Destroy();
		if (def.entityDefToBuild.workToBuild > 150f && def.entityDefToBuild.category == EntityCategory.Building)
		{
			BuildingCompleteSound.PlayOneShot(base.Position);
		}
		if (def.entityDefToBuild is ThingDef thingDef)
		{
			Thing thing = ThingMaker.MakeThing(thingDef);
			thing.SetFactionDirect(base.Faction);
			thing.health = Mathf.CeilToInt((float)health / (float)def.maxHealth * (float)thing.def.maxHealth);
			GenSpawn.Spawn(thing, base.Position, rotation);
		}
		else
		{
			Find.TerrainGrid.SetTerrain(base.Position, (TerrainDef)def.entityDefToBuild);
		}
	}

	public override void Draw()
	{
		Vector3 drawPos = DrawPos;
		Vector2 vector = new Vector2(def.size.x, def.size.z);
		vector.x *= 1.15f;
		vector.y *= 1.15f;
		Vector3 s = new Vector3(vector.x, 1f, vector.y);
		Matrix4x4 matrix = default(Matrix4x4);
		matrix.SetTRS(drawPos, rotation.AsQuat, s);
		Graphics.DrawMesh(MeshPool.plane10, matrix, UnderfieldMat, 0);
		Material material = MetalCornerMat;
		if (def.entityDefToBuild.constructionAnimation == ConstructionAnimation.WoodTiles)
		{
			material = WoodCornerMat;
		}
		else if (def.entityDefToBuild.constructionAnimation == ConstructionAnimation.DirtTiles)
		{
			material = DirtCornerMat;
		}
		int num = (int)Math.Floor(PercentComplete / 0.2f / 0.333f);
		if (num < 1)
		{
			num = 1;
		}
		if (num > 4)
		{
			num = 4;
		}
		for (int i = 0; i < num; i++)
		{
			float num2 = Math.Min(base.RotatedSize.x, base.RotatedSize.z);
			float num3 = num2 * 0.38f;
			IntVec3 intVec = default(IntVec3);
			switch (i)
			{
			case 0:
				intVec = new IntVec3(-1, 0, -1);
				break;
			case 1:
				intVec = new IntVec3(-1, 0, 1);
				break;
			case 2:
				intVec = new IntVec3(1, 0, 1);
				break;
			case 3:
				intVec = new IntVec3(1, 0, -1);
				break;
			}
			Vector3 vector2 = default(Vector3);
			vector2.x = (float)intVec.x * ((float)base.RotatedSize.x / 2f - num3 / 2f);
			vector2.z = (float)intVec.z * ((float)base.RotatedSize.z / 2f - num3 / 2f);
			Vector3 s2 = new Vector3(num3, 1f, num3);
			Matrix4x4 matrix2 = default(Matrix4x4);
			matrix2.SetTRS(drawPos + Vector3.up * 0.03f + vector2, new IntRot(i).AsQuat, s2);
			Graphics.DrawMesh(MeshPool.plane10, matrix2, material, 0);
		}
		Material material2 = MetalTileMat;
		if (def.entityDefToBuild.constructionAnimation == ConstructionAnimation.WoodTiles)
		{
			material2 = WoodTileMat;
		}
		else if (def.entityDefToBuild.constructionAnimation == ConstructionAnimation.DirtTiles)
		{
			material2 = DirtTileMat;
		}
		float num4 = (PercentComplete - 0.2f) / 0.8f;
		int num5 = (int)Math.Ceiling(num4 * (float)base.RotatedSize.x * (float)base.RotatedSize.z * 4f);
		IntVec2 intVec2 = base.RotatedSize * 2;
		for (int j = 0; j < num5; j++)
		{
			IntVec2 intVec3 = default(IntVec2);
			intVec3.z = j / intVec2.x;
			intVec3.x = j - intVec3.z * intVec2.x;
			Vector3 vector3 = new Vector3((float)intVec3.x * 0.5f, 0f, (float)intVec3.z * 0.5f) + drawPos;
			vector3.x -= (float)base.RotatedSize.x * 0.5f - 0.25f;
			vector3.z -= (float)base.RotatedSize.z * 0.5f - 0.25f;
			Vector3 s3 = new Vector3(0.5f, 1f, 0.5f);
			Matrix4x4 matrix3 = default(Matrix4x4);
			matrix3.SetTRS(vector3 + Vector3.up * 0.02f, Quaternion.identity, s3);
			Graphics.DrawMesh(MeshPool.plane10, matrix3, material2, 0);
		}
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.GetInspectString());
		stringBuilder.Append("ContainedResources".Translate());
		stringBuilder.Append(":\n");
		ThingAmount requirement;
		foreach (ThingAmount cost in def.entityDefToBuild.costList)
		{
			requirement = cost;
			int num = requirement.count;
			foreach (ThingAmount item in from needed in NeededResources()
				where needed.thingDef == requirement.thingDef
				select needed)
			{
				num -= item.count;
			}
			stringBuilder.Append(requirement.thingDef.label);
			stringBuilder.Append(": ");
			stringBuilder.Append(num);
			stringBuilder.Append(" of ");
			stringBuilder.Append(requirement.count);
			stringBuilder.Append("\n");
		}
		stringBuilder.Append("WorkLeft".Translate());
		stringBuilder.Append(": ");
		stringBuilder.Append(WorkLeft.ToString("######0"));
		return stringBuilder.ToString();
	}

	public override IEnumerable<Command> GetCommands()
	{
		if (base.Faction == Faction.OfColony)
		{
			yield return new Command_Action
			{
				action = delegate
				{
					Cancel();
				},
				hotKey = KeyCode.X,
				defaultDesc = "CommandCancelConstructionDesc".Translate(),
				icon = ContentFinder<Texture2D>.Get("UI/Designators/Cancel"),
				defaultLabel = "CommandCancelConstructionLabel".Translate(),
				groupKey = 71111
			};
		}
	}

	public void Cancel()
	{
		Destroy(DestroyMode.Cancel);
	}
}
