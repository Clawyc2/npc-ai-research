using System.Collections.Generic;

namespace Verse;

public struct BodyPartDamageInfo
{
	private BodyPartHeight? heightInt;

	private BodyPartDepth? depthInt;

	private BodyDefPart partInt;

	private List<InjuryDef> healInjuryInt;

	private bool canMissBodyPartInt;

	private Injury injuryInt;

	public BodyPartHeight? Height => heightInt;

	public BodyPartDepth? Depth => depthInt;

	public BodyDefPart Part => partInt;

	public List<InjuryDef> HealInjury => healInjuryInt;

	public bool CanMissBodyPart => canMissBodyPartInt;

	public Injury Injury => injuryInt;

	public BodyPartDamageInfo(Injury injury)
	{
		injuryInt = injury;
	}

	public BodyPartDamageInfo(BodyPartHeight? height, BodyPartDepth? depth)
	{
		heightInt = height;
		depthInt = depth;
	}

	public BodyPartDamageInfo(BodyDefPart part, bool canMissBodyPart, List<InjuryDef> healInjury = null)
	{
		partInt = part;
		canMissBodyPartInt = canMissBodyPart;
		healInjuryInt = healInjury;
	}

	public BodyPartDamageInfo(BodyDefPart part, bool canMissBodyPart, InjuryDef healInjury)
	{
		partInt = part;
		canMissBodyPartInt = canMissBodyPart;
		healInjuryInt = new List<InjuryDef>();
		healInjuryInt.Add(healInjury);
	}
}
