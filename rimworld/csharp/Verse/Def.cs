using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace Verse;

public class Def : Editable
{
	public const string DefaultDefName = "UnnamedDef";

	[Description("The name of this Def. It is used as an identifier by the game code.")]
	public string defName = "UnnamedDef";

	[Description("A human-readable label used to identify this in game.")]
	[DefaultValue(null)]
	public string label;

	[DefaultValue(null)]
	[Description("A human-readable description given when the Def is inspected by players.")]
	public string description;

	[Unsaved]
	public ushort shortHash;

	private static Regex alphaNumeric = new Regex("^[a-zA-Z0-9\\-_]*$");

	public virtual IEnumerable<Tuple<string, string>> DefCardStats
	{
		get
		{
			yield break;
		}
	}

	public override void PostLoad()
	{
		base.PostLoad();
		ShortHashGiver.GiveShortHash(this);
	}

	public override IEnumerable<string> ConfigErrors()
	{
		if (defName == "UnnamedDef")
		{
			yield return string.Concat(GetType(), " lacks defName. Label=", label);
		}
		if (defName == "null")
		{
			yield return "defName cannot be the string 'null'.";
		}
		if (!alphaNumeric.IsMatch(defName))
		{
			yield return "defName " + defName + " should only contain alphanumeric characters and the underscore character.";
		}
	}

	public override string ToString()
	{
		return defName;
	}
}
