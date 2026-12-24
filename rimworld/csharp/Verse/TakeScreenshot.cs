using System;
using System.IO;
using RimWorld;
using UnityEngine;

namespace Verse;

public class TakeScreenshot : MonoBehaviour
{
	private int screenshotCount;

	private int lastShotFrame = -999;

	private string lastShotFilePath;

	private void Update()
	{
		if (Time.frameCount == lastShotFrame + 1)
		{
			Messages.Message("Screenshot saved as " + lastShotFilePath);
		}
		if (Input.GetKeyDown(KeyBinds.takeScreenshot))
		{
			TakeShot();
		}
	}

	private void TakeShot()
	{
		string screenshotFolderPath = GenFilePaths.ScreenshotFolderPath;
		try
		{
			string text;
			do
			{
				screenshotCount++;
				text = screenshotFolderPath + Path.DirectorySeparatorChar + "screenshot" + screenshotCount + ".png";
			}
			while (File.Exists(text));
			Application.CaptureScreenshot(text);
			lastShotFrame = Time.frameCount;
			lastShotFilePath = text;
		}
		catch (Exception ex)
		{
			Log.Error("Failed to save screenshot: " + ex.ToString());
		}
	}
}
