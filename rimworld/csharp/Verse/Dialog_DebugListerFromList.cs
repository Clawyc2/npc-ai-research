using System.Collections.Generic;
using System.Linq;

namespace Verse;

public class Dialog_DebugListerFromList : Dialog_OptionLister
{
	protected List<DebugMenuOption> options;

	public Dialog_DebugListerFromList(IEnumerable<DebugMenuOption> options)
	{
		this.options = options.ToList();
	}

	protected override void DoListingItems()
	{
		foreach (DebugMenuOption option in options)
		{
			if (option.mode == DebugMenuOptionMode.Action)
			{
				DrawOption(option.label, option.method);
			}
			if (option.mode == DebugMenuOptionMode.Tool)
			{
				DrawTool(option.label, option.method);
			}
		}
	}
}
