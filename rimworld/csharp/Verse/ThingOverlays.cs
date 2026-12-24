namespace Verse;

public class ThingOverlays
{
	public void ThingOverlaysOnGUI()
	{
		IntRect currentViewRect = Find.CameraMap.CurrentViewRect;
		foreach (Thing item in Find.Map.listerThings.ThingsInGroup(ThingRequestGroup.HasGUIOverlay))
		{
			if (currentViewRect.Contains(item.Position) && !Find.FogGrid.IsFogged(item.Position))
			{
				item.DrawGUIOverlay();
			}
		}
	}
}
