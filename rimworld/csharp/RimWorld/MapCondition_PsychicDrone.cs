using Verse;

namespace RimWorld;

public class MapCondition_PsychicDrone : MapCondition
{
	public Gender gender = Gender.Male;

	public static PsychicDroneLevel DroneLevel = PsychicDroneLevel.High;

	public override string Label => def.label + " (" + gender.ToString().Translate().ToLower() + ")";

	public MapCondition_PsychicDrone()
	{
	}

	public MapCondition_PsychicDrone(Gender gender, int duration)
		: base(MapConditionDefOf.PsychicDrone, duration)
	{
		this.gender = gender;
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref gender, "gender", Gender.Sexless);
	}
}
