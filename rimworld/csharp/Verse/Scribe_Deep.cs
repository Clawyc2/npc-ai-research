namespace Verse;

public class Scribe_Deep
{
	public static void LookDeep<T>(ref T target, string label) where T : Saveable
	{
		LookDeep(ref target, label, new object[0]);
	}

	public static void LookDeep<T>(ref T target, string label, object singleCtorArg) where T : Saveable
	{
		LookDeep(ref target, label, new object[1] { singleCtorArg });
	}

	public static void LookDeep<T>(ref T target, string label, object[] ctorArgs) where T : Saveable
	{
		if (Scribe.mode == LoadSaveMode.Saving)
		{
			if (target == null)
			{
				Scribe.EnterNode(label);
				Scribe.WriteAttribute("IsNull", "True");
				Scribe.ExitNode();
				return;
			}
			Scribe.EnterNode(label);
			if (target.GetType() != typeof(T))
			{
				Scribe.WriteAttribute("Class", GenTypes.GetTypeNameWithoutIgnoredNamespaces(target.GetType()));
			}
			target.ExposeData();
			Scribe.ExitNode();
		}
		else if (Scribe.mode == LoadSaveMode.LoadingVars)
		{
			target = ScribeExtractor.SaveableFromNode<T>(Scribe.curParent[label], ctorArgs);
		}
	}
}
