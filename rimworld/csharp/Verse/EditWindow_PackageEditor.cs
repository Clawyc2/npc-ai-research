using System.Linq;
using UnityEngine;

namespace Verse;

public class EditWindow_PackageEditor<T> : EditWindow where T : Def, new()
{
	private const float EditButSize = 24f;

	public Mod curMod = LoadedModManager.LoadedMods.First();

	private DefPackage<T> curPackage;

	private Vector2 scrollPosition = default(Vector2);

	private float viewHeight;

	public override string Title => "Package Editor: " + typeof(T).Name;

	public EditWindow_PackageEditor()
	{
		SetCentered(250f, 600f);
		exclusive = true;
		thinMargin = true;
	}

	protected override void FillWindow(Rect selectorInner)
	{
		Text.Font = GameFont.Tiny;
		float width = (selectorInner.width - 4f) / 2f;
		Rect rect = new Rect(0f, 0f, width, 24f);
		string name = curMod.name;
		if (Widgets.TextButton(rect, "Editing: " + name))
		{
			Messages.Message("Mod changing not implemented - it's always Core for now.");
		}
		TooltipHandler.TipRegion(rect, "Change the mod being edited.");
		Rect rect2 = new Rect(rect.xMax + 4f, 0f, width, 24f);
		string label = "No package loaded";
		if (curPackage != null)
		{
			label = curPackage.fileName;
		}
		if (Widgets.TextButton(rect2, label))
		{
			Find.LayerStack.Add(new Layer_PackageSelector<T>(delegate(DefPackage<T> pack)
			{
				if (pack != curPackage)
				{
					curPackage = pack;
				}
			}, curMod));
		}
		TooltipHandler.TipRegion(rect2, "Open a Def package for editing.");
		WidgetRow widgetRow = new WidgetRow(0f, 28f);
		if (widgetRow.DoIconButton(ButtonTex.NewFile, "Create a new Def package."))
		{
			ModDefSet<T> modDefSet = curMod.DefSetOf<T>();
			string name2 = modDefSet.UnusedPackageName();
			DefPackage<T> newPack = new DefPackage<T>(name2);
			modDefSet.AddPackage(newPack);
			curPackage = newPack;
		}
		if (curPackage != null)
		{
			if (widgetRow.DoIconButton(ButtonTex.Save, "Save the current Def package."))
			{
				curPackage.SaveIn(curMod);
			}
			if (widgetRow.DoIconButton(ButtonTex.RenameDev, "Rename the current Def package."))
			{
				Find.LayerStack.Add(new Layer_RenamePackage<T>(curPackage));
			}
		}
		float num = 56f;
		Rect rect3 = new Rect(0f, num, selectorInner.width, selectorInner.height - num);
		Rect rect4 = new Rect(0f, 0f, rect3.width - 16f, viewHeight);
		Widgets.DrawMenuSection(rect3);
		scrollPosition = Widgets.BeginScrollView(rect3, scrollPosition, rect4);
		Rect innerRect = rect4.GetInnerRect(4f);
		innerRect.height = 9999f;
		Listing_Standard listing_Standard = new Listing_Standard(innerRect);
		Text.Font = GameFont.Tiny;
		if (curPackage == null)
		{
			listing_Standard.DoLabel("(no package open)");
		}
		else
		{
			if (curPackage.defs.Count == 0)
			{
				listing_Standard.DoLabel("(package is empty)");
			}
			else
			{
				T deletingDef = (T)null;
				foreach (T def in curPackage)
				{
					if (!listing_Standard.DoSelectableDef(def.defName, selected: false, delegate
					{
						deletingDef = def;
					}))
					{
						continue;
					}
					bool flag = false;
					foreach (Layer item in Find.LayerStack)
					{
						if (item is EditWindow_DefEditor editWindow_DefEditor && editWindow_DefEditor.def == def)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						Find.LayerStack.Add(new EditWindow_DefEditor(def));
					}
				}
				if (deletingDef != null)
				{
					Find.LayerStack.Add(new Dialog_Confirm("Really delete Def " + deletingDef.defName + "?", delegate
					{
						curPackage.RemoveDef(deletingDef);
					}, destructiveAction: true));
				}
			}
			if (listing_Standard.DoImageButton(ButtonTex.Add, 24f, 24f))
			{
				T def2 = new T
				{
					defName = "NewSoundDef"
				};
				curPackage.AddDef(def2);
			}
		}
		if (Event.current.type == EventType.Layout)
		{
			viewHeight = listing_Standard.CurHeight;
		}
		listing_Standard.End();
		Widgets.EndScrollView();
	}
}
