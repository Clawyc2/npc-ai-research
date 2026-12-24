using System;
using System.Collections.Generic;

namespace Verse;

public class WorkGiverDef : Def
{
	public Type giverClass;

	public WorkTypeDef workType;

	public int priorityInType;

	public string verb;

	public string gerund;

	public bool scanThings = true;

	public bool scanCells;

	public bool forceNoEmergency;

	public ThingDef workTableDef;

	public override IEnumerable<string> ConfigErrors()
	{
		foreach (string item in base.ConfigErrors())
		{
			yield return item;
		}
		if (verb.NullOrEmpty())
		{
			yield return defName + " lacks a verb.";
		}
		if (gerund.NullOrEmpty())
		{
			yield return defName + " lacks a gerund.";
		}
	}
}
