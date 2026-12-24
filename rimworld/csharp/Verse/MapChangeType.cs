using System;

namespace Verse;

[Flags]
public enum MapChangeType
{
	None = 1,
	Things = 2,
	FogOfWar = 4,
	Buildings = 8,
	GroundGlow = 0x10,
	Terrain = 0x20,
	Roofs = 0x40,
	HomeRegion = 0x80,
	NoRoofRegion = 0x100,
	Zone = 0x200,
	PowerGrid = 0x400
}
