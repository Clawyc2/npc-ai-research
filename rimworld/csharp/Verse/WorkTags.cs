using System;

namespace Verse;

[Flags]
public enum WorkTags
{
	None = 0,
	Intellectual = 1,
	ManualDumb = 2,
	ManualSkilled = 4,
	Violent = 8,
	Caring = 0x10,
	Social = 0x20,
	Scary = 0x40,
	Artistic = 0x80,
	Crafting = 0x100,
	Cooking = 0x200,
	Firefighting = 0x400,
	Cleaning = 0x800,
	Hauling = 0x1000,
	PlantWork = 0x2000,
	Mining = 0x4000
}
