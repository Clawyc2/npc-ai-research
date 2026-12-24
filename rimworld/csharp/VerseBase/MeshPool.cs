using UnityEngine;

namespace VerseBase;

public static class MeshPool
{
	private const int MaxGridMeshSize = 15;

	private const float PawnBodyWidth = 1.5f;

	private const float PawnHeadAverageWidth = 1.5f;

	private const float PawnHeadNarrowWidth = 1.3f;

	public static readonly GraphicMeshSet pawnBodySet;

	public static readonly GraphicMeshSet pawnBodySetOverdraw;

	public static readonly GraphicMeshSet pawnHeadSet;

	public static readonly GraphicMeshSet pawnHeadSetOverdraw;

	public static readonly GraphicMeshSet pawnHairSetAverage;

	public static readonly GraphicMeshSet pawnHairSetNarrow;

	public static readonly Mesh plane03;

	public static readonly Mesh plane05;

	public static readonly Mesh plane07;

	public static readonly Mesh plane08;

	public static readonly Mesh plane10;

	public static readonly Mesh plane10Back;

	public static readonly Mesh plane10Flip;

	public static readonly Mesh plane14;

	public static readonly Mesh plane14Flip;

	public static readonly Mesh plane15Back;

	public static readonly Mesh plane15BackFlip;

	public static readonly Mesh plane30Back;

	public static readonly Mesh plane30BackFlip;

	public static readonly Mesh plane17;

	public static readonly Mesh plane20;

	public static readonly Mesh plane30;

	public static readonly Mesh plane30Flip;

	public static readonly Mesh plane30Twist;

	public static readonly Mesh plane50;

	public static readonly Mesh[,] gridPlanes;

	public static readonly Mesh[,] gridPlanesFlip;

	public static readonly Mesh wholeMapPlane;

	public static readonly Mesh shadow0206;

	public static readonly Mesh shadow0306;

	public static readonly Mesh shadow0408;

	public static readonly Mesh shadow0604;

	public static readonly Mesh shadow0604short;

	public static readonly Mesh shadow0606;

	public static readonly Mesh shadow0608;

	public static readonly Mesh shadow1006;

	public static Mesh circle;

	public static Mesh[] pies;

	static MeshPool()
	{
		pawnBodySet = new GraphicMeshSet(1.5f);
		pawnBodySetOverdraw = new GraphicMeshSet(3f);
		pawnHeadSet = new GraphicMeshSet(1.5f);
		pawnHeadSetOverdraw = new GraphicMeshSet(3f);
		pawnHairSetAverage = new GraphicMeshSet(1.5f);
		pawnHairSetNarrow = new GraphicMeshSet(1.3f, 1.5f);
		plane03 = MeshMakerPlanes.NewPlaneMesh(1f / 3f);
		plane05 = MeshMakerPlanes.NewPlaneMesh(0.5f);
		plane07 = MeshMakerPlanes.NewPlaneMesh(0.7f);
		plane08 = MeshMakerPlanes.NewPlaneMesh(0.8f);
		plane10 = MeshMakerPlanes.NewPlaneMesh(1f);
		plane10Back = MeshMakerPlanes.NewPlaneMesh(1f, flipped: false, backLift: true);
		plane10Flip = MeshMakerPlanes.NewPlaneMesh(1f, flipped: true);
		plane14 = MeshMakerPlanes.NewPlaneMesh(1.4f);
		plane14Flip = MeshMakerPlanes.NewPlaneMesh(1.4f, flipped: true);
		plane15Back = MeshMakerPlanes.NewPlaneMesh(1.5f, flipped: false, backLift: true);
		plane15BackFlip = MeshMakerPlanes.NewPlaneMesh(1.5f, flipped: true, backLift: true);
		plane30Back = MeshMakerPlanes.NewPlaneMesh(3f, flipped: false, backLift: true);
		plane30BackFlip = MeshMakerPlanes.NewPlaneMesh(3f, flipped: true, backLift: true);
		plane17 = MeshMakerPlanes.NewPlaneMesh(1.7f);
		plane20 = MeshMakerPlanes.NewPlaneMesh(2f);
		plane30 = MeshMakerPlanes.NewPlaneMesh(3f);
		plane30Flip = MeshMakerPlanes.NewPlaneMesh(3f, flipped: true);
		plane30Twist = MeshMakerPlanes.NewPlaneMesh(3f, flipped: false, backLift: false, twist: true);
		plane50 = MeshMakerPlanes.NewPlaneMesh(5f);
		gridPlanes = new Mesh[15, 15];
		gridPlanesFlip = new Mesh[15, 15];
		shadow0206 = MeshMakerShadows.NewShadowMesh(0.2f, 0.6f);
		shadow0306 = MeshMakerShadows.NewShadowMesh(0.3f, 0.6f);
		shadow0408 = MeshMakerShadows.NewShadowMesh(0.4f, 0.8f);
		shadow0604 = MeshMakerShadows.NewShadowMesh(0.6f, 0.4f);
		shadow0604short = MeshMakerShadows.NewShadowMesh(0.6f, 0.2f, 0.4f);
		shadow0606 = MeshMakerShadows.NewShadowMesh(0.6f, 0.6f);
		shadow0608 = MeshMakerShadows.NewShadowMesh(0.6f, 0.8f);
		shadow1006 = MeshMakerShadows.NewShadowMesh(1f, 0.6f);
		circle = MeshMakerCircles.MakeCircleMesh(1f);
		pies = new Mesh[361];
		for (int i = 0; i < 15; i++)
		{
			for (int j = 0; j < 15; j++)
			{
				gridPlanes[i, j] = MeshMakerPlanes.NewPlaneMesh(new Vector2(i, j), flipped: false, backLift: false, twist: false);
				gridPlanesFlip[i, j] = MeshMakerPlanes.NewPlaneMesh(new Vector2(i, j), flipped: true, backLift: false, twist: false);
			}
		}
		for (int k = 0; k < 361; k++)
		{
			pies[k] = MeshMakerCircles.MakePieMesh(k);
		}
		wholeMapPlane = MeshMakerPlanes.NewWholeMapPlane();
	}
}
