using System.Collections.Generic;
using System.Linq;

namespace Verse.Sound;

public class SustainerManager
{
	private List<Sustainer> allSustainers = new List<Sustainer>();

	public IEnumerable<Sustainer> AllSustainers => allSustainers;

	public void RegisterSustainer(Sustainer newSustainer)
	{
		allSustainers.Add(newSustainer);
	}

	public void DeregisterSustainer(Sustainer oldSustainer)
	{
		allSustainers.Remove(oldSustainer);
	}

	public void SustainerManagerUpdate()
	{
		for (int num = allSustainers.Count - 1; num >= 0; num--)
		{
			allSustainers[num].SustainerUpdate();
		}
		UpdateAllSustainerScopes();
	}

	public void UpdateAllSustainerScopes()
	{
		Dictionary<SoundDef, List<Sustainer>> dictionary = new Dictionary<SoundDef, List<Sustainer>>();
		for (int i = 0; i < allSustainers.Count; i++)
		{
			Sustainer sustainer = allSustainers[i];
			if (!dictionary.ContainsKey(sustainer.def))
			{
				List<Sustainer> list = new List<Sustainer>();
				list.Add(sustainer);
				dictionary.Add(sustainer.def, list);
			}
			else
			{
				dictionary[sustainer.def].Add(sustainer);
			}
		}
		foreach (KeyValuePair<SoundDef, List<Sustainer>> item in dictionary)
		{
			SoundDef key = item.Key;
			List<Sustainer> value = item.Value;
			int num = value.Count - key.maxVoices;
			if (num < 0)
			{
				for (int j = 0; j < value.Count; j++)
				{
					value[j].scopeFader.inScope = true;
				}
				continue;
			}
			for (int k = 0; k < value.Count; k++)
			{
				value[k].scopeFader.inScope = false;
			}
			int num2 = 0;
			foreach (Sustainer item2 in value.OrderBy((Sustainer lo) => lo.CameraDistanceSquared))
			{
				item2.scopeFader.inScope = true;
				num2++;
				if (num2 >= key.maxVoices)
				{
					break;
				}
			}
			for (int l = 0; l < value.Count; l++)
			{
				if (!value[l].scopeFader.inScope)
				{
					value[l].scopeFader.inScopePercent = 0f;
				}
			}
		}
	}
}
