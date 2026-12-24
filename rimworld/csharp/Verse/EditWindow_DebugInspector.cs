using System;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse.AI;
using Verse.Sound;

namespace Verse;

public class EditWindow_DebugInspector : EditWindow
{
	private StringBuilder debugStringBuilder = new StringBuilder();

	public bool fullMode;

	private float columnWidth = 300f;

	public EditWindow_DebugInspector()
	{
		SetCentered(400f, 600f);
		winRect.x = 0f;
		winRect.y = 0f;
		defaultTitle = "Debug inspector";
		exclusive = true;
	}

	public override void LayerUpdate()
	{
		GenUI.RenderMouseoverBracket();
	}

	protected override void FillWindow(Rect inRect)
	{
		if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Quote)
		{
			Event.current.Use();
			Close();
		}
		WidgetRow widgetRow = new WidgetRow(0f, 0f);
		widgetRow.DoIconToggle(ref fullMode, ButtonTex.InspectModeToggle, "Toggle deep inspection mode for things on the map.");
		if (widgetRow.DoTextButton("Visibility", "Toggle what information should be reported by the inspector."))
		{
			Find.LayerStack.Add(new Dialog_DebugDrawSettingsMenu());
		}
		if (widgetRow.DoTextButton("Column Width +", "Make the columns wider."))
		{
			columnWidth += 20f;
			columnWidth = Mathf.Clamp(columnWidth, 200f, 1600f);
		}
		if (widgetRow.DoTextButton("Column Width -", "Make the columns narrower."))
		{
			columnWidth -= 20f;
			columnWidth = Mathf.Clamp(columnWidth, 200f, 1600f);
		}
		inRect.yMin += 30f;
		Listing_Standard listing_Standard = new Listing_Standard(inRect, GameFont.Tiny);
		listing_Standard.OverrideColumnWidth = columnWidth;
		string[] array = debugStringBuilder.ToString().Split('\n');
		string[] array2 = array;
		foreach (string lab in array2)
		{
			listing_Standard.DoLabel(lab, -6f);
		}
		listing_Standard.End();
		if (Event.current.type == EventType.Repaint)
		{
			debugStringBuilder = new StringBuilder();
			debugStringBuilder.Append(CurrentBaseDebugString());
		}
	}

	public void AppendDebugString(string str)
	{
		debugStringBuilder.AppendLine(str);
	}

	private string CurrentBaseDebugString()
	{
		IntVec3 intVec = Gen.MouseWorldCell();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("Tick " + Find.TickManager.tickCount);
		stringBuilder.AppendLine("Inspecting " + intVec.ToString());
		if (DebugDrawSettings.writeCellContents)
		{
			stringBuilder.AppendLine("---");
			if (intVec.InBounds())
			{
				foreach (Designation item in Find.DesignationManager.AllDesignationsAt(intVec))
				{
					stringBuilder.AppendLine(item.ToString());
				}
				foreach (Thing item2 in Find.ThingGrid.ThingsAt(intVec))
				{
					if (!fullMode)
					{
						stringBuilder.AppendLine(item2.Label + " - " + item2.ToString());
						continue;
					}
					stringBuilder.AppendLine(Scribe.DebugOutputFor(item2));
					stringBuilder.AppendLine();
				}
			}
		}
		if (Game.godModeOn)
		{
			stringBuilder.AppendLine("Mode: " + fullMode);
		}
		if (DebugDrawSettings.writeMoteSaturation)
		{
			stringBuilder.AppendLine("---");
			stringBuilder.AppendLine("Mote count: " + MoteCounter.MoteCount);
			stringBuilder.AppendLine("Mote saturation: " + MoteCounter.Saturation);
		}
		if (DebugDrawSettings.writeStoryteller)
		{
			stringBuilder.AppendLine("---");
			stringBuilder.AppendLine(Find.Storyteller.DebugReadout);
			stringBuilder.AppendLine("---");
			stringBuilder.AppendLine(Find.StoryWatcher.DebugReadout);
		}
		if (DebugDrawSettings.writePlayingSounds)
		{
			stringBuilder.AppendLine("---");
			stringBuilder.AppendLine("Sustainers:");
			foreach (Sustainer allSustainer in Find.SoundRoot.sustainerManager.AllSustainers)
			{
				stringBuilder.AppendLine(allSustainer.DebugString());
			}
			stringBuilder.AppendLine();
			stringBuilder.AppendLine("OneShots:");
			foreach (SampleOneShot playingOneShot in Find.SoundRoot.oneShotManager.PlayingOneShots)
			{
				stringBuilder.AppendLine(playingOneShot.ToString());
			}
		}
		if (DebugDrawSettings.writeSoundEventsRecord)
		{
			stringBuilder.AppendLine("---");
			stringBuilder.AppendLine("Recent sound events:\n       ...");
			stringBuilder.AppendLine(DebugSoundEventsLog.EventsListingDebugString);
		}
		if (DebugDrawSettings.writeSquadBrains)
		{
			stringBuilder.AppendLine("---");
			stringBuilder.AppendLine(Scribe.DebugOutputFor(Find.SquadBrianManager));
		}
		if (DebugDrawSettings.writeMusicManagerMap)
		{
			stringBuilder.AppendLine("---");
			stringBuilder.AppendLine(Find.MusicManagerMap.DebugString);
		}
		if (intVec.InBounds())
		{
			if (DebugDrawSettings.drawRegions)
			{
				stringBuilder.AppendLine("---");
				Region regionAt_InvalidAllowed = Find.RegionGrid.GetRegionAt_InvalidAllowed(intVec);
				stringBuilder.AppendLine("Region:\n" + ((regionAt_InvalidAllowed == null) ? "null" : regionAt_InvalidAllowed.DebugString));
			}
			if (DebugDrawSettings.drawRooms)
			{
				stringBuilder.AppendLine("---");
				Room room = RoomQuery.RoomAt(intVec);
				if (room != null)
				{
					stringBuilder.AppendLine(room.DebugString);
				}
				else
				{
					stringBuilder.AppendLine("(no room)");
				}
			}
			if (DebugDrawSettings.reportGlow)
			{
				stringBuilder.AppendLine("---");
				stringBuilder.AppendLine("Psych glow: " + Find.GlowGrid.PsychGlowAt(intVec));
				stringBuilder.AppendLine("GridGlow: " + Find.GlowGrid.GlowAt(intVec));
				stringBuilder.AppendLine("GlowReport:\n" + ((SectionLayer_LightingOverlay)Find.Map.mapDrawer.SectionAt(intVec).GetLayer(typeof(SectionLayer_LightingOverlay))).GlowReportAt(intVec));
				stringBuilder.AppendLine("curSkyGlowPercent: " + SkyManager.curSkyGlowPercent);
			}
			if (DebugDrawSettings.reportPathCosts)
			{
				stringBuilder.AppendLine("---");
				stringBuilder.AppendLine("Perceived path cost: " + Find.PathGrid.PerceivedPathCostAt(intVec));
				stringBuilder.AppendLine("Real path cost: " + PathGrid.CalculatedCostAt(intVec, perceived: false));
			}
			if (DebugDrawSettings.reportFertility)
			{
				stringBuilder.AppendLine("---");
				stringBuilder.AppendLine("\nFertility: " + Find.FertilityGrid.FertilityAt(intVec).ToString("##0.00"));
			}
			if (DebugDrawSettings.reportLinkFlags)
			{
				stringBuilder.AppendLine("---");
				stringBuilder.AppendLine("\nLinkFlags: ");
				foreach (object value in Enum.GetValues(typeof(LinkFlags)))
				{
					if (((uint)LinkGrid.LinkFlagsAt(intVec) & (uint)(int)value) != 0)
					{
						stringBuilder.Append(" " + value);
					}
				}
			}
			if (DebugDrawSettings.reportCover)
			{
				stringBuilder.AppendLine("---");
				stringBuilder.Append("\nCover: ");
				Thing thing = Find.CoverGrid.CoverAt(intVec);
				if (thing == null)
				{
					stringBuilder.AppendLine("null");
				}
				else
				{
					stringBuilder.AppendLine(thing.ToString());
				}
			}
			if (DebugDrawSettings.drawReportPower)
			{
				stringBuilder.AppendLine("---");
				foreach (Thing item3 in Find.ThingGrid.ThingsAt(intVec))
				{
					if (item3 is ThingWithComponents thingWithComponents && thingWithComponents.GetComp<CompPowerTrader>() != null)
					{
						stringBuilder.AppendLine(" " + thingWithComponents.GetComp<CompPowerTrader>().DebugString);
					}
				}
				PowerNet powerNet = PowerNetGrid.TransmittedPowerNetAt(intVec);
				if (powerNet != null)
				{
					stringBuilder.AppendLine(string.Empty + powerNet.ToString());
				}
				else
				{
					stringBuilder.AppendLine("(no PowerNet here)");
				}
			}
		}
		if (DebugDrawSettings.reportConcepts)
		{
			stringBuilder.AppendLine("---");
			stringBuilder.AppendLine(Find.ConceptTracker.DebugString);
		}
		return stringBuilder.ToString();
	}
}
