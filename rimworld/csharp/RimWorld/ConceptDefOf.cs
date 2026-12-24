using Verse;

namespace RimWorld;

public class ConceptDefOf
{
	public static ConceptDef CameraDolly;

	public static ConceptDef CameraZoom;

	public static ConceptDef ReadingAlerts;

	public static ConceptDef TimeControls;

	public static ConceptDef Wiki;

	public static ConceptDef SpacePause;

	public static ConceptDef WorkOverview;

	public static ConceptDef Mining;

	public static ConceptDef Forbidding;

	public static ConceptDef EquippingWeapons;

	public static ConceptDef StorageTab;

	public static ConceptDef BillsTab;

	public static ConceptDef GrowingFood;

	public static ConceptDef Capturing;

	public static ConceptDef Rescuing;

	public static ConceptDef Drafting;

	public static ConceptDef HomeRegion;

	public static ConceptDef PrisonerTab;

	public static ConceptDef StoragePriority;

	public static ConceptDef OpeningComms;

	public static ConceptDef StorageTabCategories;

	public static ConceptDef BuildOrbitalTradeBeacon;

	public static ConceptDef RightClickClearLetter;

	public static void RebindDefs()
	{
		DefOfHelper.BindDefsFor<ConceptDef>(typeof(ConceptDefOf));
	}
}
