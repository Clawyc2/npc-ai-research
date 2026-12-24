using System;

namespace RimWorld;

[Flags]
public enum OverlayTypes
{
	NeedsPower = 1,
	PowerOff = 2,
	Damaged = 4,
	BurningWick = 8,
	Forbidden = 0x10
}
