using Verse;

namespace RimWorld;

public interface PlantToGrowSettable
{
	ThingDef GetPlantDefToGrow();

	void SetPlantDefToGrow(ThingDef plantDef);

	bool ShouldSowNow();
}
