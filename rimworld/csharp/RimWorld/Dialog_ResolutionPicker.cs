using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;

namespace RimWorld;

public class Dialog_ResolutionPicker : Dialog_OptionLister
{
	public Dialog_ResolutionPicker()
	{
		absorbAllInput = true;
		doCloseButton = true;
	}

	protected override void DoListingItems()
	{
		List<Resolution> list = (from r in Screen.resolutions
			where r.width >= 1024 && r.height >= 768
			orderby r.width, r.height
			select r).ToList();
		if (list.Count == 0)
		{
			for (int i = 0; i < 30; i++)
			{
				Resolution item = default(Resolution);
				item.height = 768;
				item.width = 1024;
				list.Add(item);
			}
		}
		foreach (Resolution item2 in list)
		{
			if (listing.DoButton(Dialog_Options.ResToString(item2.width, item2.height)))
			{
				IntVec2 oldRes = new IntVec2(Screen.width, Screen.height);
				Screen.SetResolution(item2.width, item2.height, Screen.fullScreen);
				Find.LayerStack.Remove(this);
				Find.LayerStack.Add(new Dialog_ResolutionConfirm(oldRes));
			}
		}
	}
}
