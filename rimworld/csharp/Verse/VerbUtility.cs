using UnityEngine;

namespace Verse;

public static class VerbUtility
{
	private static Texture2D DefaultAttackIcon = ContentFinder<Texture2D>.Get("UI/Commands/Attack");

	private static Texture2D CannotShootIcon = ContentFinder<Texture2D>.Get("UI/Designators/Cancel");

	public static void DrawTargetingGUI_Update(this Verb verb)
	{
		verb.DrawHittableSquares();
		if (GenUI.TryGetClickTargetUnderMouse(verb.verbProps.targetParams, out var pack) && verb.CanHitTarget(pack))
		{
			GenDraw.DrawTargetHighlight(pack);
			if (verb.HighlightFieldRadiusAroundTarget() > 0.2f && verb.TryFindShootLineFromTo(verb.owner.Position, pack, out var shootLine))
			{
				GenExplosion.DrawPredictedAreaOfEffect(shootLine.dest, verb.HighlightFieldRadiusAroundTarget());
			}
		}
	}

	public static void DrawTargetingGUI_OnGUI(this Verb verb)
	{
		Vector3 vector = Event.current.mousePosition;
		GUI.DrawTexture(image: (!verb.CanHitTarget(Gen.MouseWorldCell())) ? CannotShootIcon : ((!(verb.UIIcon != BaseContent.BadTex)) ? DefaultAttackIcon : verb.UIIcon), position: new Rect(vector.x + 8f, vector.y + 8f, 32f, 32f));
	}

	public static void DrawHittableSquares(this Verb verb)
	{
		if (verb.verbProps.minRange < GenRadial.MaxRadialPatternRadius)
		{
			GenDraw.DrawRadiusRing(verb.owner.Position, verb.verbProps.minRange);
		}
		if (verb.verbProps.range < GenRadial.MaxRadialPatternRadius)
		{
			GenDraw.DrawRadiusRing(verb.owner.Position, verb.verbProps.range);
		}
	}
}
