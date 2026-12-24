using System.IO;
using UnityEngine;

namespace Verse;

public class Layer_RenamePackage<T> : Layer where T : Def, new()
{
	private DefPackage<T> renamingPackage;

	private string proposedName;

	public Layer_RenamePackage(DefPackage<T> renamingPackage)
	{
		this.renamingPackage = renamingPackage;
		proposedName = renamingPackage.fileName;
		SetCentered(new Vector2(400f, 200f));
		category = LayerCategory.Super;
		closeOnEscapeKey = true;
		doCloseX = true;
		forcePause = true;
	}

	protected override void FillWindow(Rect inRect)
	{
		Text.Font = GameFont.Small;
		proposedName = Widgets.TextField(new Rect(0f, 0f, 200f, 32f), proposedName);
		if (Widgets.TextButton(new Rect(0f, 40f, 100f, 32f), "Rename") && TrySave())
		{
			Close();
		}
	}

	private bool TrySave()
	{
		if (string.IsNullOrEmpty(proposedName) || proposedName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
		{
			Messages.Message("Invalid filename.");
			return false;
		}
		if (Path.GetExtension(proposedName) != ".xml")
		{
			Messages.Message("Data package file names must end with .xml");
			return false;
		}
		renamingPackage.fileName = proposedName;
		return true;
	}
}
