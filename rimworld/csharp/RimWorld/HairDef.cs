using System.Collections.Generic;
using Verse;

namespace RimWorld;

public class HairDef : Def
{
	public HairGender hairGender = HairGender.Any;

	public string graphicPath;

	public List<string> hairTags = new List<string>();
}
