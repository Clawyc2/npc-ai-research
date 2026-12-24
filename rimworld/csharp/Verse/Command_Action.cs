using System;

namespace Verse;

public class Command_Action : Command
{
	public Action action;

	public override void Activate()
	{
		base.Activate();
		action();
	}
}
