using System.Collections.Generic;
using System.Text;
using Verse;

namespace RimWorld;

public class StatusLevel_Environment : StatusLevel
{
	private const int NumSamples = 1;

	private const float SampleNumCells = 20f;

	private const float AirPressureEffect = 0.35f;

	private Queue<float> beautySamples = new Queue<float>();

	public override string Label => "Environment".Translate();

	public override int RateOfChange => 0;

	public EnvironmentBeauty CurBeauty
	{
		get
		{
			if (base.CurLevel > 85f)
			{
				return EnvironmentBeauty.Beautiful;
			}
			if (base.CurLevel > 70f)
			{
				return EnvironmentBeauty.VeryPretty;
			}
			if (base.CurLevel > 58f)
			{
				return EnvironmentBeauty.Pretty;
			}
			if (base.CurLevel < 15f)
			{
				return EnvironmentBeauty.Hideous;
			}
			if (base.CurLevel < 30f)
			{
				return EnvironmentBeauty.VeryUgly;
			}
			if (base.CurLevel < 42f)
			{
				return EnvironmentBeauty.Ugly;
			}
			return EnvironmentBeauty.Neutral;
		}
	}

	public StatusLevel_Environment(Pawn pawn)
		: base(pawn)
	{
	}

	public override void StatusLevelInterval()
	{
		if (pawn.Sleeping())
		{
			base.CurLevel = 50f;
			return;
		}
		RecordBeautySample();
		base.CurLevel = 50f + TimeAveragedLocalBeauty();
	}

	public float TimeAveragedLocalBeauty()
	{
		float num = 0f;
		foreach (float beautySample in beautySamples)
		{
			float num2 = beautySample;
			num += num2;
		}
		return num / (float)beautySamples.Count;
	}

	private void RecordBeautySample()
	{
		float item = CurrentInstantBeauty();
		beautySamples.Enqueue(item);
		if (beautySamples.Count > 1)
		{
			beautySamples.Dequeue();
		}
	}

	public float CurrentInstantBeauty()
	{
		float num = 0f;
		Room room = RoomQuery.RoomAt(pawn.Position);
		int num2 = 0;
		for (int i = 0; (float)i < 20f; i++)
		{
			IntVec3 intVec = pawn.Position + GenRadial.RadialPattern[i];
			if (!intVec.InBounds() || RoomQuery.RoomAt(intVec) != room)
			{
				continue;
			}
			foreach (Thing item in Find.ThingGrid.ThingsAt(intVec))
			{
				float num3 = BeautyIntFromCategory(item.Beauty);
				if (item.def.eType == EntityType.Filth && !Find.RoofGrid.Roofed(intVec))
				{
					num3 *= 0.3f;
				}
				num += num3;
			}
			num += (float)BeautyIntFromCategory(Find.TerrainGrid.TerrainAt(intVec).beauty);
			num2++;
		}
		return num / (float)num2;
	}

	private static int BeautyIntFromCategory(BeautyCategory cat)
	{
		switch (cat)
		{
		case BeautyCategory.Horrifying:
			return -500;
		case BeautyCategory.Hideous:
			return -200;
		case BeautyCategory.Ugly:
			return -60;
		case BeautyCategory.UglyTiny:
			return -12;
		case BeautyCategory.Neutral:
			return 0;
		case BeautyCategory.NiceTiny:
			return 12;
		case BeautyCategory.Nice:
			return 60;
		case BeautyCategory.Gorgeous:
			return 200;
		case BeautyCategory.Enchanting:
			return 500;
		default:
			Log.Error("Unknown beauty category " + cat);
			return 0;
		}
	}

	public override TipSignal GetTooltip()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(base.TooltipBase);
		stringBuilder.AppendLine();
		stringBuilder.AppendLine();
		stringBuilder.Append("EnvironmentTip".Translate());
		return new TipSignal(stringBuilder.ToString(), 772773);
	}
}
