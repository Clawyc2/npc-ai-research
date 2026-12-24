using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using VerseBase;

namespace Verse;

public class PawnGraphics
{
	public Pawn pawn;

	public DamageFlasher flasher;

	public Graphic headGraphic;

	public Graphic hairGraphic;

	public Graphic nakedGraphic;

	public Graphic rottingGraphic;

	public Graphic dessicatedGraphic;

	public Graphic desiccatedHeadGraphic;

	public Graphic skullGraphic;

	private List<Graphic_Apparel> apparelGraphics = new List<Graphic_Apparel>();

	public static readonly Color rottingColor = new Color(0.34f, 0.32f, 0.3f);

	public bool Resolved => nakedGraphic != null;

	public GraphicMeshSet BodyMeshSet
	{
		get
		{
			if (!pawn.def.overdraw)
			{
				return MeshPool.pawnBodySet;
			}
			return MeshPool.pawnBodySetOverdraw;
		}
	}

	public GraphicMeshSet HeadMeshSet
	{
		get
		{
			if (!pawn.def.overdraw)
			{
				return MeshPool.pawnHeadSet;
			}
			return MeshPool.pawnHeadSetOverdraw;
		}
	}

	public GraphicMeshSet HairMeshSet
	{
		get
		{
			if (pawn.story.crownType == CrownType.Average)
			{
				return MeshPool.pawnHairSetAverage;
			}
			if (pawn.story.crownType == CrownType.Narrow)
			{
				return MeshPool.pawnHairSetNarrow;
			}
			Log.Error("Unknown crown type: " + pawn.story.crownType);
			return MeshPool.pawnHairSetAverage;
		}
	}

	public Mesh CurMeshSunShadow => pawn.def.sunShadowMesh;

	public PawnGraphics(Pawn pawn)
	{
		this.pawn = pawn;
		flasher = new DamageFlasher(pawn);
	}

	public IEnumerable<Material> MatsBodyBaseAt(IntRot facing, BodyDrawType bodyCondition = BodyDrawType.Normal)
	{
		if (bodyCondition == BodyDrawType.Normal)
		{
			yield return MatFromGraphic(nakedGraphic, facing);
		}
		else if (bodyCondition == BodyDrawType.Rotting || dessicatedGraphic == null)
		{
			yield return MatFromGraphic(rottingGraphic, facing);
		}
		else if (bodyCondition == BodyDrawType.Dessicated)
		{
			yield return MatFromGraphic(dessicatedGraphic, facing);
		}
		foreach (Graphic_Apparel apGraph in apparelGraphics)
		{
			if (apGraph.sourceApparel.def.apparel.Layer != ApparelLayer.Shell && apGraph.sourceApparel.def.apparel.Layer != ApparelLayer.Overhead)
			{
				yield return MatFromGraphic(apGraph, facing);
			}
		}
	}

	public IEnumerable<Material> MatsBodyShellAt(IntRot facing)
	{
		foreach (Graphic_Apparel apGraph in apparelGraphics)
		{
			if (apGraph.sourceApparel.def.apparel.Layer == ApparelLayer.Shell)
			{
				yield return MatFromGraphic(apGraph, facing);
			}
		}
	}

	public IEnumerable<Material> MatsBodyOverheadAt(IntRot facing)
	{
		foreach (Graphic_Apparel apGraph in apparelGraphics)
		{
			if (apGraph.sourceApparel.def.apparel.Layer == ApparelLayer.Overhead)
			{
				yield return MatFromGraphic(apGraph, facing);
			}
		}
	}

	private Material MatFromGraphic(Graphic graphic, IntRot facing)
	{
		if (graphic == null)
		{
			Log.Error("Null graphic in MatFromGraphic!");
			return BaseContent.BadMat;
		}
		Material baseMat = graphic.MatAt(facing);
		return flasher.GetCurMatBasedOn(baseMat);
	}

	public Material HeadMatAt(IntRot facing, BodyDrawType bodyCondition = BodyDrawType.Normal)
	{
		Material baseMat = null;
		switch (bodyCondition)
		{
		case BodyDrawType.Normal:
			baseMat = headGraphic.MatAt(facing);
			break;
		case BodyDrawType.Rotting:
			baseMat = desiccatedHeadGraphic.MatAt(facing);
			break;
		case BodyDrawType.Dessicated:
			baseMat = skullGraphic.MatAt(facing);
			break;
		}
		return flasher.GetCurMatBasedOn(baseMat);
	}

	public Material HairMatAt(IntRot facing)
	{
		Material baseMat = hairGraphic.MatAt(facing);
		return flasher.GetCurMatBasedOn(baseMat);
	}

	public void ResolveGraphics()
	{
		if (Resolved)
		{
			return;
		}
		if (pawn.RaceProps.humanoid)
		{
			nakedGraphic = GraphicGetter_NakedPawn.GetNakedBodyGraphic(pawn.story.BodyType, pawn.story.skinColor, MatBases.CutoutRecolor);
			headGraphic = GraphicDatabase_Head.GetHeadNamed(pawn.story.headGraphicPath, pawn.story.skinColor);
			rottingGraphic = GraphicGetter_NakedPawn.GetNakedBodyGraphic(pawn.story.BodyType, rottingColor, MatBases.CutoutRecolor);
			dessicatedGraphic = GraphicDatabase<Graphic>.GetGraphic("Things/Pawn/Humanoid/HumanoidDessicated", Color.white, MatBases.Cutout);
			desiccatedHeadGraphic = GraphicDatabase_Head.GetHeadNamed(pawn.story.headGraphicPath, rottingColor);
			skullGraphic = GraphicDatabase_Head.GetSkull();
			hairGraphic = new Graphic(pawn.story.hairDef.graphicPath, pawn.story.hairColor);
			ResolveApparelGraphics();
		}
		else
		{
			nakedGraphic = GraphicDatabase<Graphic>.GetGraphic(pawn.kindDef.standardBodyGraphicPath, Color.white, MatBases.Cutout);
			rottingGraphic = GraphicDatabase<Graphic>.GetGraphic(pawn.kindDef.standardBodyGraphicPath, rottingColor, MatBases.CutoutRecolor);
			if (!pawn.kindDef.dessicatedBodyGraphicPath.NullOrEmpty())
			{
				dessicatedGraphic = GraphicDatabase<Graphic>.GetGraphic(pawn.kindDef.dessicatedBodyGraphicPath, Color.white, MatBases.Cutout);
			}
		}
	}

	public void ResolveApparelGraphics()
	{
		apparelGraphics.Clear();
		foreach (Apparel item in pawn.apparel.WornApparelInOrder)
		{
			Graphic_Apparel graphicApparel = GraphicMaker_Apparel.GetGraphicApparel(item, pawn.story.BodyType);
			apparelGraphics.Add(graphicApparel);
		}
	}
}
