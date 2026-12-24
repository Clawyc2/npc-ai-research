using UnityEngine;
using Verse;
using VerseBase;

namespace RimWorld;

public class Apparel : ThingWithComponents
{
	public Graphic graphic;

	public Color color = Color.cyan;

	public Material material;

	public override void PostMake()
	{
		base.PostMake();
		color = def.colorGenerator.NewRandomizedColor();
	}

	private void CreateMaterial()
	{
		MaterialRequest req = default(MaterialRequest);
		Material material = base.DrawMat(new IntRot(0));
		req.baseTex = (Texture2D)material.mainTexture;
		req.baseMat = material;
		req.color = color;
		this.material = MaterialPool.MatFrom(req);
	}

	public override Material DrawMat(IntRot rot)
	{
		if (material == null)
		{
			CreateMaterial();
		}
		return material;
	}

	public override void DrawAt(Vector3 drawLoc)
	{
		float angle = -35f + (float)(thingIDNumber * 542) % 70f;
		Material material = DrawMat(rotation);
		Graphics.DrawMesh(DrawMesh, drawLoc, Quaternion.AngleAxis(angle, Vector3.up), material, 0, null, 0);
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref color, "color");
	}
}
