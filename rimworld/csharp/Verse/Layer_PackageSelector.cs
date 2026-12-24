using System;
using System.IO;
using UnityEngine;

namespace Verse;

public class Layer_PackageSelector<T> : Layer where T : Def, new()
{
	private Action<DefPackage<T>> setPackageCallback;

	private Mod mod;

	public Layer_PackageSelector(Action<DefPackage<T>> setPackageCallback, Mod mod)
	{
		this.setPackageCallback = setPackageCallback;
		this.mod = mod;
		SetCentered(new Vector2(1000f, 700f));
		category = LayerCategory.Super;
		doCloseX = true;
		closeOnEscapeKey = true;
		exclusive = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		Listing_Standard listing_Standard = new Listing_Standard(inRect.AtZero());
		listing_Standard.OverrideColumnWidth = 240f;
		foreach (DefPackage<T> allPackage in mod.DefSetOf<T>().AllPackages)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(allPackage.fileName);
			if (listing_Standard.DoButton(fileNameWithoutExtension))
			{
				setPackageCallback(allPackage);
				Close();
			}
		}
		listing_Standard.End();
	}
}
