using Verse;

namespace RimWorld;

public class Tradeable_Equipment : Tradeable
{
	private Equipment ThingEquipment => thing as Equipment;

	public override string InfoStringShort => string.Empty;

	public override Layer NewInfoDialog
	{
		get
		{
			DialogChoiceConfig dialogChoiceConfig = new DialogChoiceConfig();
			dialogChoiceConfig.text = Label;
			dialogChoiceConfig.text = dialogChoiceConfig.text + "\n$" + BasePrice;
			ThingEquipment.InitVerb();
			dialogChoiceConfig.text = dialogChoiceConfig.text + "\n\n" + ThingEquipment.verb.InfoTextFull;
			return new Dialog_GeneralChoice(dialogChoiceConfig);
		}
	}

	public Tradeable_Equipment(Equipment equipment, TradeStatus status)
		: base(equipment, status)
	{
	}
}
