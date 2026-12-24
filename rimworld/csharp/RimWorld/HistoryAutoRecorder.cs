using System;
using System.Collections.Generic;
using System.Linq;
using Verse;

namespace RimWorld;

public class HistoryAutoRecorder : Saveable
{
	public HistoryAutoRecorderDef def;

	public List<float> records;

	public HistoryAutoRecorder()
	{
		records = new List<float>();
	}

	public void Tick()
	{
		int tickCount = Find.TickManager.tickCount;
		if (tickCount % def.recordTicksFrequency == 0 || !records.Any())
		{
			float item = def.Worker.PullRecord();
			records.Add(item);
		}
	}

	public void ExposeData()
	{
		Scribe_Defs.LookDef(ref def, "def");
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			byte[] array = new byte[records.Count * 4];
			for (int i = 0; i < records.Count; i++)
			{
				byte[] bytes = BitConverter.GetBytes(records[i]);
				for (int j = 0; j < 4; j++)
				{
					array[i * 4 + j] = bytes[j];
				}
			}
			string compressedString = Convert.ToBase64String(array);
			compressedString = GridSaveUtility.AddLineBreaksTo(compressedString);
			Scribe_Values.LookValue(ref compressedString, "records");
		}
		else if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			string value = string.Empty;
			Scribe_Values.LookValue(ref value, "records");
			byte[] array2 = Convert.FromBase64String(value);
			int num = array2.Length / 4;
			records.Clear();
			for (int k = 0; k < num; k++)
			{
				float item = BitConverter.ToSingle(array2, k * 4);
				records.Add(item);
			}
		}
	}
}
