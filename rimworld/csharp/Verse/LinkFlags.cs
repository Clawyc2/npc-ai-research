using System;

namespace Verse;

[Flags]
public enum LinkFlags
{
	None = 0,
	MapEdge = 1,
	Rock = 2,
	WallMetal = 4,
	WallLog = 8,
	WallWood = 0x10,
	WallStone = 0x20,
	WallBrick = 0x40,
	WallMud = 0x80,
	Sandbags = 0x100,
	PowerConduit = 0x200,
	Custom1 = 0x20000,
	Custom2 = 0x40000,
	Custom3 = 0x80000,
	Custom4 = 0x100000,
	Custom5 = 0x200000,
	Custom6 = 0x400000,
	Custom7 = 0x800000,
	Custom8 = 0x1000000,
	Custom9 = 0x2000000,
	Custom10 = 0x4000000,
	Custom11 = 0x8000000,
	Custom12 = 0x10000000,
	Custom13 = 0x20000000,
	Custom14 = 0x40000000,
	Custom15 = int.MinValue
}
