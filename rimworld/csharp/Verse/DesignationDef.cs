using UnityEngine;
using VerseBase;

namespace Verse;

public class DesignationDef : Def
{
	public string texturePath;

	public TargetType targetType;

	[Unsaved]
	public Material iconMat;

	public override void ResolveReferences()
	{
		base.ResolveReferences();
		iconMat = MaterialPool.MatFrom(texturePath, MatBases.MetaOverlay);
	}
}
