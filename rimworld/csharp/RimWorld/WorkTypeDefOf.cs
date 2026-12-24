using Verse;

namespace RimWorld;

public static class WorkTypeDefOf
{
	public static WorkTypeDef Research;

	public static WorkTypeDef Cleaning;

	public static WorkTypeDef Hauling;

	public static WorkTypeDef PlantCutting;

	public static WorkTypeDef Mining;

	public static WorkTypeDef Growing;

	public static WorkTypeDef Repair;

	public static WorkTypeDef Construction;

	public static WorkTypeDef Cooking;

	public static WorkTypeDef Warden;

	public static WorkTypeDef Doctor;

	public static WorkTypeDef Firefighter;

	public static void RebindDefs()
	{
		DefOfHelper.BindDefsFor<WorkTypeDef>(typeof(WorkTypeDefOf));
	}
}
