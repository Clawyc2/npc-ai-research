using System.Linq;
using RimWorld;
using UnityEngine;
using Verse.AI;
using VerseBase;

namespace Verse;

public class PawnRenderer
{
	private const float CarriedThingDrawAngle = 16f;

	private const float UpHeadOffset = 0.34f;

	private Pawn pawn;

	public PawnGraphics graphics;

	private PawnDownedWiggler wiggler;

	private PawnHeadOverlays statusOverlays;

	private PawnWoundDrawer woundOverlays;

	private static readonly Vector3 ShadowDrawOffset = new Vector3(0f, 0f, -0.3f);

	private static readonly float[] HorHeadOffsets = new float[6] { 0f, 0.04f, 0.1f, 0.09f, 0.1f, 0.09f };

	private bool PawnIsDowned => pawn.Incapacitated || pawn.health == 0;

	public PawnRenderer(Pawn pawn)
	{
		this.pawn = pawn;
		wiggler = new PawnDownedWiggler(pawn);
		statusOverlays = new PawnHeadOverlays(pawn);
		woundOverlays = new PawnWoundDrawer(pawn);
		graphics = new PawnGraphics(pawn);
	}

	private IntRot GroundFacing()
	{
		return (pawn.thingIDNumber % 4) switch
		{
			0 => IntRot.south, 
			1 => IntRot.south, 
			2 => IntRot.east, 
			3 => IntRot.west, 
			_ => IntRot.random, 
		};
	}

	public void RenderPawnAt(Vector3 drawLoc, BodyDrawType bodyDrawType = BodyDrawType.Normal)
	{
		if (!graphics.Resolved)
		{
			graphics.ResolveGraphics();
		}
		if (pawn.Sleeping())
		{
			Building_Bed building_Bed = pawn.CurrentBed();
			bool renderBody;
			IntRot intRot;
			Vector3 loc;
			if (building_Bed == null)
			{
				AltitudeLayer altitudeLayer = AltitudeLayer.ItemImportant;
				renderBody = true;
				intRot = new IntRot(pawn.thingIDNumber % 4);
				loc = pawn.DrawPos;
			}
			else
			{
				AltitudeLayer altitudeLayer = building_Bed.def.altitudeLayer;
				renderBody = building_Bed.def.building.bed_ShowSleeperBody;
				intRot = building_Bed.rotation;
				intRot.AsInt += 2;
				Vector3 vector = pawn.Position.ToVector3ShiftedWithAltitude(altitudeLayer);
				float num = 0f - BaseHeadOffsetAt(IntRot.south).z;
				Vector3 vector2 = intRot.FacingSquare.ToVector3();
				loc = vector + vector2 * num - Altitudes.AltIncVect;
			}
			Quaternion asQuat = intRot.AsQuat;
			RenderPawnInternal(loc, asQuat, renderBody, GroundFacing(), GroundFacing(), bodyDrawType);
			return;
		}
		if (PawnIsDowned)
		{
			Quaternion quat = Quaternion.AngleAxis(wiggler.downedAngle, Vector3.up);
			RenderPawnInternal(drawLoc, quat, renderBody: true, GroundFacing(), GroundFacing(), bodyDrawType);
			return;
		}
		RenderPawnInternal(drawLoc, Quaternion.identity, renderBody: true, bodyDrawType);
		if (pawn.carryHands != null)
		{
			Thing carriedThing = pawn.carryHands.CarriedThing;
			if (carriedThing != null)
			{
				Vector3 vector3 = drawLoc + Altitudes.AltIncVect * 3f;
				if (carriedThing is Pawn || carriedThing is Corpse)
				{
					vector3.x += 0.5f;
					carriedThing.DrawAt(vector3);
				}
				else
				{
					float angle = 0f;
					if (carriedThing.def.eType == EntityType.Pawn && !((Pawn)carriedThing).Incapacitated)
					{
						vector3 += new Vector3(0.32f, 0f, -0.05f);
					}
					else
					{
						vector3 += new Vector3(0.18f, 0f, 0.05f);
						angle = 16f;
					}
					Graphics.DrawMesh(carriedThing.DrawMesh, vector3, Quaternion.AngleAxis(angle, Vector3.up), carriedThing.DrawMat(pawn.rotation), 0);
				}
			}
		}
		Graphics.DrawMesh(graphics.CurMeshSunShadow, drawLoc + ShadowDrawOffset, Quaternion.identity, MatBases.SunShadow, 0);
	}

	private void RenderPawnInternal(Vector3 loc, Quaternion quat, bool renderBody, BodyDrawType draw = BodyDrawType.Normal)
	{
		RenderPawnInternal(loc, quat, renderBody, pawn.rotation, pawn.rotation, draw);
	}

	private void RenderPawnInternal(Vector3 loc, Quaternion quat, bool renderBody, IntRot bodyFacing, IntRot headFacing, BodyDrawType bodyDrawType = BodyDrawType.Normal)
	{
		if (!graphics.Resolved)
		{
			graphics.ResolveGraphics();
		}
		Mesh mesh = null;
		if (renderBody)
		{
			mesh = graphics.BodyMeshSet.MeshAt(bodyFacing);
		}
		if (renderBody)
		{
			foreach (Material item in graphics.MatsBodyBaseAt(bodyFacing, bodyDrawType))
			{
				Graphics.DrawMesh(mesh, loc, quat, item, 0);
				loc.y += 0.04f;
			}
			if (bodyDrawType == BodyDrawType.Normal)
			{
				woundOverlays.RenderOverBody(loc, graphics.BodyMeshSet.MeshAt(bodyFacing), quat);
				loc.y += 0.04f;
			}
		}
		float y;
		float y2;
		if (bodyFacing == IntRot.north)
		{
			y = loc.y;
			y2 = loc.y + 0.16f;
		}
		else
		{
			y = loc.y + 0.16f;
			y2 = loc.y;
		}
		loc.y += 0.08f;
		if (graphics.headGraphic != null)
		{
			loc.y = y;
			Vector3 vector = quat * BaseHeadOffsetAt(headFacing);
			Mesh mesh2 = graphics.HeadMeshSet.MeshAt(headFacing);
			Material material = graphics.HeadMatAt(headFacing, bodyDrawType);
			Graphics.DrawMesh(mesh2, loc + vector, quat, material, 0);
			loc.y += 0.04f;
			if (graphics.MatsBodyOverheadAt(bodyFacing).Any())
			{
				Mesh mesh3 = graphics.HairMeshSet.MeshAt(headFacing);
				foreach (Material item2 in graphics.MatsBodyOverheadAt(bodyFacing))
				{
					Graphics.DrawMesh(mesh3, loc + vector, quat, item2, 0);
					loc.y += 0.04f;
				}
			}
			else if (bodyDrawType != BodyDrawType.Dessicated)
			{
				Mesh mesh4 = graphics.HairMeshSet.MeshAt(headFacing);
				Material material2 = graphics.HairMatAt(headFacing);
				Graphics.DrawMesh(mesh4, loc + vector, quat, material2, 0);
				loc.y += 0.04f;
			}
		}
		if (renderBody)
		{
			loc.y = y2;
			foreach (Material item3 in graphics.MatsBodyShellAt(bodyFacing))
			{
				Graphics.DrawMesh(mesh, loc, quat, item3, 0);
				loc.y += 0.04f;
			}
		}
		DrawEquipment(loc);
		loc.y += 0.04f;
		statusOverlays.RenderStatusOverlays(loc, quat, graphics.HeadMeshSet.MeshAt(headFacing));
	}

	private void DrawEquipment(Vector3 rootLoc)
	{
		if (pawn.equipment == null || pawn.equipment.primary == null || (pawn.jobs.curJob != null && pawn.jobs.curJob.def.neverShowWeapon))
		{
			return;
		}
		if (pawn.stances.curStance is Stance_Busy stance_Busy && !stance_Busy.neverAimWeapon && stance_Busy.focusTarg.Valid)
		{
			Vector3 vector = ((!stance_Busy.focusTarg.HasThing) ? stance_Busy.focusTarg.Loc.ToVector3Shifted() : stance_Busy.focusTarg.Thing.DrawPos);
			float num = (vector - pawn.DrawPos).AngleFlat();
			Vector3 vector2 = new Vector3(0f, 0f, 0.4f).RotatedBy(num);
			pawn.equipment.primary.DrawAiming(rootLoc + vector2, num);
		}
		else if (CarryWeaponOpenly())
		{
			if (pawn.rotation == IntRot.south)
			{
				Vector3 drawLoc = rootLoc + new Vector3(0f, 0f, -0.22f);
				pawn.equipment.primary.DrawAiming(drawLoc, 143f);
			}
			else if (pawn.rotation == IntRot.east)
			{
				Vector3 drawLoc2 = rootLoc + new Vector3(0.2f, 0f, -0.22f);
				pawn.equipment.primary.DrawAiming(drawLoc2, 143f);
			}
			else if (pawn.rotation == IntRot.west)
			{
				Vector3 drawLoc3 = rootLoc + new Vector3(-0.2f, 0f, -0.22f);
				pawn.equipment.primary.DrawAiming(drawLoc3, 217f);
			}
		}
	}

	private bool CarryWeaponOpenly()
	{
		if (pawn.playerController != null && pawn.playerController.Drafted)
		{
			return true;
		}
		if (pawn.jobs.curJob != null && pawn.jobs.curJob.def.alwaysShowWeapon)
		{
			return true;
		}
		if (pawn.MindState.duty != null && (pawn.MindState.duty.type == DutyType.AssaultColony || pawn.MindState.duty.type == DutyType.Defend || pawn.MindState.duty.type == DutyType.HuntEnemiesIndividual))
		{
			return true;
		}
		return false;
	}

	private Vector3 BaseHeadOffsetAt(IntRot rotation)
	{
		float num = HorHeadOffsets[(int)pawn.story.BodyType];
		switch (rotation.AsInt)
		{
		case 0:
			return new Vector3(0f, 0f, 0.34f);
		case 1:
			return new Vector3(num, 0f, 0.34f);
		case 2:
			return new Vector3(0f, 0f, 0.34f);
		case 3:
			return new Vector3(0f - num, 0f, 0.34f);
		default:
			Log.Error("BaseHeadOffsetAt error in " + pawn);
			return Vector3.zero;
		}
	}

	public void Notify_DamageApplied(DamageInfo dam)
	{
		graphics.flasher.Notify_DamageApplied(dam);
		wiggler.Notify_DamageApplied(dam);
	}

	public void RendererTick()
	{
		wiggler.WigglerTick();
	}
}
