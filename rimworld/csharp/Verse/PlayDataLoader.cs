using System;
using RimWorld;

namespace Verse;

public static class PlayDataLoader
{
	public static bool loaded;

	public static void LoadAllPlayData()
	{
		if (loaded)
		{
			Log.Error("Loading play data when already loaded. Call ClearAllPlayData first.");
			return;
		}
		DeepProfiler.Start("Load all active mods.");
		LoadedModManager.LoadAllActiveMods();
		DeepProfiler.End();
		DeepProfiler.Start("Load language data from mods.");
		LanguageDatabase.LoadMetadataFromActiveMods();
		DeepProfiler.End();
		DeepProfiler.Start("Copy all Defs from mods to global databases.");
		foreach (Type item in typeof(Def).AllSubclasses())
		{
			GenGeneric.InvokeStaticMethodOnGenericType(typeof(DefDatabase<>), item, "AddAllInMods");
		}
		DeepProfiler.End();
		foreach (TraitDef item2 in TraitDefsFromWords.AllTraitDefsFromWords())
		{
			DefDatabase<TraitDef>.Add(item2);
		}
		DeepProfiler.Start("Resolve cross-references between non-implied Defs.");
		XmlCrossRefLoader.ResolveAllWantedCrossReferences(FailMode.Silent);
		DeepProfiler.End();
		DeepProfiler.Start("Generate implied Defs.");
		ThingDefGenerator.GenerateImpliedThingDefs();
		DeepProfiler.End();
		DeepProfiler.Start("Resolve cross-references between Defs made by the implied defs.");
		XmlCrossRefLoader.ResolveAllWantedCrossReferences(FailMode.LogErrors);
		DeepProfiler.End();
		DeepProfiler.Start("Rebind defs.");
		DefOfHelper.RebindDefsAllTypes();
		KnowledgeDatabase.ReloadAndRebind();
		ShortHashGiver.Reset();
		DeepProfiler.End();
		DeepProfiler.Start("Finalize thing category database.");
		ThingCategoryNodeDatabase.FinalizeInit();
		DeepProfiler.End();
		DeepProfiler.Start("Resolve references and error check all defs.");
		foreach (Type item3 in typeof(Def).AllSubclasses())
		{
			if (item3 != typeof(ThingDef))
			{
				GenGeneric.InvokeStaticMethodOnGenericType(typeof(DefDatabase<>), item3, "FinalizeLoad");
			}
		}
		DefDatabase<ThingDef>.FinalizeLoad();
		DeepProfiler.End();
		DeepProfiler.Start("Load backstories and bios.");
		BackstoryDatabase.ReloadAllBackstories();
		SolidBioDatabase.LoadAllBios();
		DeepProfiler.End();
		DeepProfiler.Start("Inject selected language data into defs.");
		LanguageDatabase.activeLanguage.InjectIntoDefs();
		DeepProfiler.End();
		loaded = true;
	}

	public static void ClearAllPlayData()
	{
		LanguageDatabase.Clear();
		LoadedModManager.ClearDestroy();
		foreach (Type item in typeof(Def).AllSubclasses())
		{
			GenGeneric.InvokeStaticMethodOnGenericType(typeof(DefDatabase<>), item, "Clear");
		}
		ThingCategoryNodeDatabase.Clear();
		BackstoryDatabase.Clear();
		SolidBioDatabase.Clear();
		loaded = false;
	}
}
