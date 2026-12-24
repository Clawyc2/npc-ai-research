using UnityEngine;
using VerseBase;

namespace Verse;

public class Designation : Saveable
{
	public const float ClaimedDesignationDrawAltitude = 15f;

	public DesignationDef def;

	public TargetPack target;

	public float DesignationDrawAltitude => Altitudes.AltitudeFor(AltitudeLayer.MetaOverlays);

	public Designation()
	{
	}

	public Designation(TargetPack target, DesignationDef def)
	{
		this.target = target;
		this.def = def;
	}

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref def, "def");
		Scribe_TargetPack.LookTargetPack(ref target, "target");
	}

	public void Delete()
	{
		Find.DesignationManager.RemoveDesignation(this);
	}

	public virtual void DesignationDraw()
	{
		if (!target.HasThing || target.Thing.holder == null)
		{
			Vector3 vector = default(Vector3);
			if (target.HasThing && target.Thing is Pawn)
			{
				vector = target.Thing.DrawPos;
				vector.y = DesignationDrawAltitude;
			}
			else
			{
				vector = target.Loc.ToVector3ShiftedWithAltitude(DesignationDrawAltitude);
			}
			Graphics.DrawMesh(MeshPool.plane10, vector, Quaternion.identity, def.iconMat, 0);
		}
	}

	public override string ToString()
	{
		return string.Format(string.Concat("(", def.defName, " target=", target, ")"));
	}
}
