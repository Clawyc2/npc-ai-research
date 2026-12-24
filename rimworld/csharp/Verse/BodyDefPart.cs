using System.Collections.Generic;

namespace Verse;

public class BodyDefPart
{
	public BodyPartDef def;

	public List<BodyDefPart> parts = new List<BodyDefPart>();

	public BodyPartHeight height;

	public BodyPartDepth depth;

	public float coverage = 1f;

	public List<string> groups = new List<string>();

	[Unsaved]
	public BodyDefPart parent;

	[Unsaved]
	public float fleshCoverage;

	[Unsaved]
	public float absoluteCoverage;

	[Unsaved]
	public float absoluteFleshCoverage;

	[Unsaved]
	public int index;
}
