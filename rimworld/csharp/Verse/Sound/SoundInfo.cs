using System.Collections.Generic;

namespace Verse.Sound;

public struct SoundInfo
{
	private Dictionary<string, float> parameters;

	public bool testPlay;

	public bool IsOnCamera { get; private set; }

	public TargetPack Maker { get; private set; }

	public MaintenanceType Maintenance { get; private set; }

	public IEnumerable<KeyValuePair<string, float>> DefinedParameters
	{
		get
		{
			if (parameters == null)
			{
				yield break;
			}
			foreach (KeyValuePair<string, float> parameter in parameters)
			{
				yield return parameter;
			}
		}
	}

	public static SoundInfo OnCamera(MaintenanceType maint = MaintenanceType.None)
	{
		SoundInfo result = default(SoundInfo);
		result.IsOnCamera = true;
		result.Maintenance = maint;
		result.Maker = TargetPack.Invalid;
		result.testPlay = false;
		return result;
	}

	public static SoundInfo InWorld(TargetPack maker, MaintenanceType maint = MaintenanceType.None)
	{
		SoundInfo result = default(SoundInfo);
		result.IsOnCamera = false;
		result.Maintenance = maint;
		result.Maker = maker;
		result.testPlay = false;
		return result;
	}

	public void SetParameter(string key, float value)
	{
		if (parameters == null)
		{
			parameters = new Dictionary<string, float>();
		}
		parameters[key] = value;
	}

	public override string ToString()
	{
		string text = null;
		if (parameters != null && parameters.Count > 0)
		{
			text = "parameters=";
			foreach (KeyValuePair<string, float> parameter in parameters)
			{
				string text2 = text;
				text = text2 + parameter.Key.ToString() + "-" + parameter.Value + " ";
			}
		}
		string text3 = null;
		if (Maker.HasThing || Maker.Loc.IsValid)
		{
			text3 = Maker.ToString();
		}
		string text4 = null;
		if (Maintenance != 0)
		{
			text4 = ", Maint=" + Maintenance;
		}
		return "(" + ((!IsOnCamera) ? "World from " : "Camera") + text3 + text + text4 + ")";
	}

	public static implicit operator SoundInfo(IntVec3 sourceLoc)
	{
		return InWorld(sourceLoc);
	}

	public static implicit operator SoundInfo(Thing sourceThing)
	{
		return InWorld(sourceThing);
	}
}
