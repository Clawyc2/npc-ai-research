using System;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Designator_EmptySpace : Designator
{
	public override ButtonState DoButton(Vector2 Loc)
	{
		return ButtonState.Clear;
	}

	public override AcceptanceReport CanDesignateAt(IntVec3 sq)
	{
		throw new NotImplementedException();
	}

	public override void DesignateAtSingle(IntVec3 sq)
	{
		throw new NotImplementedException();
	}
}
