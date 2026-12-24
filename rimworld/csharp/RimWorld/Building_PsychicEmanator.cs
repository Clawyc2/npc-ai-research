using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld.SquadAI;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace RimWorld;

internal class Building_PsychicEmanator : Building
{
	private const int PlantHarmInterval = 20;

	private const int DroneLevelIncreaseInterval = 100000;

	private const int AnimalInsaneRadius = 25;

	private const float ColonistInsanityChancePer100Ticks = 0.0005f;

	private const float MechanoidsDefendRadius = 21f;

	public float pointsLeft;

	private int age;

	private int ticksToInsanityPulse;

	private int ticksToIncreaseDroneLevel;

	private int ticksToPlantHarm;

	public PsychicDroneLevel droneLevel = PsychicDroneLevel.Low;

	private Brain squadBrain;

	private static readonly IntRange InsanityPulseInterval = new IntRange(40000, 100000);

	public override void SpawnSetup()
	{
		base.SpawnSetup();
		ticksToInsanityPulse = InsanityPulseInterval.RandomInRange;
		ticksToIncreaseDroneLevel = 100000;
		SoundDef.Named("PsychicPulseGlobal").PlayOneShotOnCamera();
	}

	public override void ExposeData()
	{
		base.ExposeData();
		Scribe_Values.LookValue(ref ticksToInsanityPulse, "ticksToInsanityPulse", 0);
		Scribe_Values.LookValue(ref ticksToIncreaseDroneLevel, "ticksToIncreaseDroneLevel", 0);
		Scribe_Values.LookValue(ref age, "age", 0);
		Scribe_Values.LookValue(ref pointsLeft, "mechanoidPointsLeft", 0f);
		Scribe_Values.LookValue(ref droneLevel, "droneLevel", PsychicDroneLevel.None);
		Scribe_References.LookReference(ref squadBrain, "defenseBrain");
	}

	public override string GetInspectString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine(base.GetInspectString());
		stringBuilder.AppendLine("AwokeDaysAgo".Translate(age.TicksToDays().ToString("F1")));
		string text = "Error";
		switch (droneLevel)
		{
		case PsychicDroneLevel.Low:
			text = "PsychicDroneLevelLow".Translate();
			break;
		case PsychicDroneLevel.Medium:
			text = "PsychicDroneLevelMedium".Translate();
			break;
		case PsychicDroneLevel.High:
			text = "PsychicDroneLevelHigh".Translate();
			break;
		case PsychicDroneLevel.Extreme:
			text = "PsychicDroneLevelExtreme".Translate();
			break;
		}
		stringBuilder.AppendLine("PsychicDroneLevel".Translate(text));
		return stringBuilder.ToString();
	}

	public override void Tick()
	{
		base.Tick();
		age++;
		ticksToInsanityPulse--;
		if (ticksToInsanityPulse <= 0)
		{
			DoAnimalInsanityPulse();
			ticksToInsanityPulse = InsanityPulseInterval.RandomInRange;
		}
		ticksToIncreaseDroneLevel--;
		if (ticksToIncreaseDroneLevel <= 0)
		{
			IncreaseDroneLevel();
			ticksToIncreaseDroneLevel = 100000;
		}
		ticksToPlantHarm--;
		if (ticksToPlantHarm <= 0)
		{
			HarmPlant();
		}
		if (Find.TickManager.tickCount % 100 == 0 && Rand.Value < 0.0005f)
		{
			DoSingleColonistInsanity();
		}
	}

	protected override void ApplyDamage(DamageInfo dinfo)
	{
		if (dinfo.Def.harmsHealth)
		{
			float num = health - dinfo.Amount;
			if ((num < (float)def.maxHealth * 0.98f && dinfo.Instigator != null && dinfo.Instigator.Faction != null) || num < (float)def.maxHealth * 0.7f)
			{
				TrySpawnMechanoids();
			}
		}
		base.ApplyDamage(dinfo);
	}

	private void TrySpawnMechanoids()
	{
		if (pointsLeft <= 0f)
		{
			return;
		}
		if (squadBrain == null)
		{
			StateGraph stateGraph = GraphMaker.MechanoidsDefendShipGraph(this, 21f);
			squadBrain = BrainMaker.MakeNewBrain(Faction.OfMechanoids, stateGraph);
		}
		PawnKindDef foundItem;
		IntVec3 foundItem2;
		while (DefDatabase<PawnKindDef>.AllDefs.Where((PawnKindDef def) => def.race.race.mechanoid && def.isFighter && def.pointsCost <= pointsLeft).TryRandomElement(out foundItem) && (from cell in GenAdj.AdjacentSquares8Way(this)
			where CanSpawnMechanoidAt(cell)
			select cell).TryRandomElement(out foundItem2))
		{
			Pawn pawn = PawnGenerator.GeneratePawn(foundItem, Faction.OfMechanoids);
			if (!GenPlace.TryPlaceThing(pawn, foundItem2, ThingPlaceMode.Near))
			{
				break;
			}
			squadBrain.AddPawn(pawn);
			pointsLeft -= pawn.kindDef.pointsCost;
		}
		pointsLeft = 0f;
		SoundDef.Named("PsychicPulseGlobal").PlayOneShotOnCamera();
	}

	private bool CanSpawnMechanoidAt(IntVec3 c)
	{
		if (!c.Walkable())
		{
			return false;
		}
		Room room = c.GetRoom();
		if (room == null || room.RegionCount < 5)
		{
			return false;
		}
		return true;
	}

	private void TrySwitchMechanoidsToAssaultMode()
	{
		if (squadBrain.curState is State_DefendPoint)
		{
			squadBrain.ReceiveMemo("AssaultColony");
		}
	}

	private void DoSingleColonistInsanity()
	{
		Pawn pawn = Find.ListerPawns.FreeColonists.Where((Pawn pa) => !pa.Incapacitated && pa.story.traits.TotalTraitsEffectOnStat(PawnStatDefOf.PsychicSensitivity) >= 0f).RandomElement();
		if (pawn != null)
		{
			Find.History.AddGameEvent("LetterShipPartDroveColonistInsane".Translate(pawn.Name.nick), GameEventType.BadNonUrgent, sendLetter: true, string.Empty);
			int num = Rand.Range(0, 100);
			if (num < 40)
			{
				PsychologyUtility.TryDoMentalBreak(pawn, SanityState.DazedWander);
			}
			else
			{
				PsychologyUtility.TryDoMentalBreak(pawn, SanityState.Psychotic);
			}
			SoundDef.Named("PsychicPulseGlobal").PlayOneShotOnCamera();
		}
	}

	private void HarmPlant()
	{
		float angle = Rand.Range(0f, 360f);
		float num = Rand.Range(0f, 20f);
		Quaternion quaternion = Quaternion.AngleAxis(angle, Vector3.up);
		Vector3 vector = Vector3.forward * num;
		Vector3 v = quaternion * vector;
		IntVec3 intVec = IntVec3.FromVector3(v);
		IntVec3 intVec2 = base.Position + intVec;
		if (intVec2.InBounds())
		{
			intVec2.GetPlant()?.Destroy(DestroyMode.Kill);
		}
		ticksToPlantHarm = 20;
	}

	private void IncreaseDroneLevel()
	{
		if (droneLevel != PsychicDroneLevel.Extreme)
		{
			droneLevel++;
			string text = "LetterPsychicDroneLevelIncreased".Translate();
			Find.History.AddGameEvent(text, GameEventType.BadNonUrgent, sendLetter: true, string.Empty);
			SoundDef.Named("PsychicPulseGlobal").PlayOneShotOnCamera();
		}
	}

	private void DoAnimalInsanityPulse()
	{
		IEnumerable<Pawn> enumerable = Find.ListerPawns.AllPawns.Where((Pawn p) => p.RaceProps.IsAnimal && p.Position.WithinHorizontalDistanceOf(base.Position, 25f));
		foreach (Pawn item in enumerable)
		{
			PsychologyUtility.TryDoMentalBreak(item, SanityState.Psychotic);
		}
		Messages.Message("MessageAnimalInsanityPulse".Translate());
		Find.CameraMap.shaker.DoShake(4f);
		SoundDef.Named("PsychicPulseGlobal").PlayOneShotOnCamera();
	}
}
