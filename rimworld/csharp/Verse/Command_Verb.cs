using UnityEngine;

namespace Verse;

internal class Command_Verb : Command
{
	public Verb verb;

	public override ButtonState DoButton(Vector2 loc)
	{
		return base.DoButton(loc);
	}

	public override void Activate()
	{
		base.Activate();
		Find.TabInspect.verbTargeter.VerbCommandStart(verb);
	}
}
