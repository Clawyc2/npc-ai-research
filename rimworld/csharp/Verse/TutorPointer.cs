using UnityEngine;

namespace Verse;

public class TutorPointer : TutorItem, Saveable
{
	protected virtual Vector3 Location => Find.Map.Center.ToVector3Shifted();

	protected virtual string LabelText => "LabelText";

	public virtual void ExposeData()
	{
	}

	public virtual void InitializePointer()
	{
	}

	public override void TutorItemOnGUI()
	{
		Vector3 vector = Gen.InvertedWorldToScreen(Location);
		Rect rect = new Rect(vector.x - 100f, vector.y + 5f, 200f, 200f);
		Text.Alignment = TextAnchor.UpperCenter;
		Text.Font = GameFont.Tiny;
		Widgets.Label(rect, LabelText);
		Text.Alignment = TextAnchor.UpperLeft;
	}
}
