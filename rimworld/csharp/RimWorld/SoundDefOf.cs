using Verse;

namespace RimWorld;

public static class SoundDefOf
{
	public static SoundDef TabClose;

	public static SoundDef TabOpen;

	public static SoundDef TickLow;

	public static SoundDef TickHigh;

	public static SoundDef TickTiny;

	public static SoundDef TutorMessageAppear;

	public static SoundDef Click;

	public static SoundDef ClickReject;

	public static SoundDef PageChange;

	public static SoundDef SubmenuSelect;

	public static SoundDef BuyThing;

	public static SoundDef RadioButtonClicked;

	public static SoundDef CheckboxTurnedOff;

	public static SoundDef CheckboxTurnedOn;

	public static SoundDef OptionMouseover;

	public static SoundDef OptionMouseoverThump;

	public static SoundDef FloatMenuOpen;

	public static SoundDef FloatMenuCancel;

	public static SoundDef ThingSelected;

	public static SoundDef ZoneSelected;

	public static SoundDef ColonistSelected;

	public static SoundDef ColonistOrdered;

	public static SoundDef MessageAlert;

	public static SoundDef MessageBenefit;

	public static SoundDef MessageAlertNegative;

	public static SoundDef MessageSeriousAlert;

	public static SoundDef Drag_Standard;

	public static void RebindDefs()
	{
		DefOfHelper.BindDefsFor<SoundDef>(typeof(SoundDefOf));
	}
}
