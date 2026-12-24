using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace RimWorld;

public class ITab_Pawn_Gear : ITab
{
	private const float topPadding = 20f;

	private const float infoRectHeight = 100f;

	private const float separatorLabelHeight = 20f;

	private const float thingRowHeight = 30f;

	private Vector2 scrollPosition = Vector2.zero;

	private float scrollViewHeight;

	private static readonly Color separatorLabelColor = new Color(0.8f, 0.8f, 0.8f, 1f);

	private static readonly Color separatorLineColor = new Color(0.3f, 0.3f, 0.3f, 1f);

	private static readonly Color thingLabelColor = new Color(0.9f, 0.9f, 0.9f, 1f);

	private static readonly Color highlightColor = new Color(0.5f, 0.5f, 0.5f, 1f);

	public override bool IsVisible => SelPawnForGear.RaceProps.humanoid;

	private bool CanEdit => SelPawnForGear.UnderPlayerControl;

	private Pawn SelPawnForGear
	{
		get
		{
			if (base.SelPawn != null)
			{
				return base.SelPawn;
			}
			if (base.SelThing is Corpse corpse)
			{
				return corpse.sourcePawn;
			}
			throw new InvalidOperationException("Gear tab on non-pawn non-corpse " + base.SelThing);
		}
	}

	public ITab_Pawn_Gear()
	{
		size = new Vector2(400f, 450f);
		labelKey = "TabGear";
	}

	protected override void FillTab()
	{
		Text.Font = GameFont.Small;
		Rect rect = new Rect(0f, 20f, size.x, size.y - 20f);
		Rect innerRect = rect.GetInnerRect(10f);
		Rect position = new Rect(innerRect.x, innerRect.y, innerRect.width, innerRect.height - 100f);
		Rect position2 = new Rect(innerRect.x, innerRect.y + innerRect.height - 100f, innerRect.width, 100f);
		GUI.BeginGroup(position);
		Text.Font = GameFont.Small;
		GUI.color = Color.white;
		Rect outRect = new Rect(0f, 0f, position.width, position.height);
		Rect viewRect = new Rect(0f, 0f, position.width - 16f, scrollViewHeight);
		scrollPosition = Widgets.BeginScrollView(outRect, scrollPosition, viewRect);
		float curY = 0f;
		if (SelPawnForGear.equipment != null)
		{
			curY = DrawSeparator(curY, viewRect.width, "Equipment".Translate());
			foreach (Equipment item in SelPawnForGear.equipment.AllEquipment)
			{
				curY = DrawThingRow(curY, viewRect.width, item);
			}
		}
		if (SelPawnForGear.apparel != null)
		{
			curY = DrawSeparator(curY, viewRect.width, "Apparel".Translate());
			foreach (Apparel item2 in SelPawnForGear.apparel.WornApparel)
			{
				curY = DrawThingRow(curY, viewRect.width, item2);
			}
		}
		if (SelPawnForGear.inventory != null)
		{
			curY = DrawSeparator(curY, viewRect.width, "Inventory".Translate());
			foreach (Thing content in SelPawnForGear.inventory.container.Contents)
			{
				curY = DrawThingRow(curY, viewRect.width, content);
			}
		}
		if (Event.current.type == EventType.Layout)
		{
			scrollViewHeight = curY;
		}
		Widgets.EndScrollView();
		GUI.EndGroup();
		GUI.BeginGroup(position2);
		GUI.color = Color.white;
		Text.Alignment = TextAnchor.UpperLeft;
		float num = 0f;
		Widgets.Label(new Rect(0f, num, position2.width, 20f), new GUIContent("TotalModifiers".Translate()));
		num += 20f;
		if (SelPawnForGear.apparel != null)
		{
			int num2 = Mathf.RoundToInt(SelPawnForGear.apparel.DamageAbsorption * 100f);
			if (num2 != 0)
			{
				Widgets.Label(new Rect(0f, num, position2.width, 20f), new GUIContent("DamageAbsorption".Translate() + ": " + num2.ToString("+#;-#") + '%'));
				num += 20f;
			}
			int num3 = Mathf.RoundToInt(SelPawnForGear.apparel.MoveSpeedMultiplier * 100f - 100f);
			if (num3 != 0)
			{
				Widgets.Label(new Rect(0f, num, position2.width, 20f), new GUIContent("MoveSpeed".Translate() + ": " + num3.ToString("+#;-#") + '%'));
				num += 20f;
			}
		}
		GUI.EndGroup();
		GUI.color = Color.white;
		Text.Alignment = TextAnchor.UpperLeft;
	}

	private float DrawSeparator(float curY, float width, string str)
	{
		GUI.color = separatorLabelColor;
		Widgets.Label(new Rect(0f, curY, width, 20f), new GUIContent(str));
		curY += 20f;
		GUI.color = separatorLineColor;
		GenUI.DrawLineHorizontal(new Vector2(0f, curY), width);
		curY += 2f;
		return curY;
	}

	private float DrawThingRow(float curY, float width, Thing th)
	{
		Rect rect = new Rect(0f, curY, width, 30f);
		if (Widgets.InvisibleButton(rect) && Event.current.button == 1)
		{
			List<FloatMenuOption> list = new List<FloatMenuOption>();
			list.Add(new FloatMenuOption("ThingInfo".Translate(), delegate
			{
				Find.LayerStack.Add(new Dialog_DefCard(th.def, null));
			}));
			if (CanEdit)
			{
				Action action = null;
				Equipment eq = th as Equipment;
				Apparel ap = th as Apparel;
				if (eq != null)
				{
					action = delegate
					{
						SelPawnForGear.equipment.TryDropEquipment(eq, out var _, SelPawnForGear.Position);
					};
				}
				else if (ap != null)
				{
					action = delegate
					{
						SelPawnForGear.apparel.TryDropApparel(ap, out var _, SelPawnForGear.Position);
					};
				}
				else if (!th.def.destroyOnDrop)
				{
					action = delegate
					{
						SelPawnForGear.inventory.TryDrop(th, out var _);
					};
				}
				list.Add(new FloatMenuOption("DropThing".Translate(), action));
			}
			Layer_FloatMenu newLayer = new Layer_FloatMenu(list, th.Label);
			Find.LayerStack.Add(newLayer);
		}
		if (rect.Contains(Event.current.mousePosition))
		{
			GUI.color = highlightColor;
			GUI.DrawTexture(rect, GenUI.HighlightTex);
		}
		if (th.def.drawMat != null && th.def.drawMat.mainTexture != null)
		{
			GUI.color = Color.white;
			if (th is Apparel apparel)
			{
				GUI.color = apparel.color;
			}
			GUI.DrawTexture(new Rect(4f, curY, 30f, 30f), th.def.drawMat.mainTexture);
		}
		Text.Alignment = TextAnchor.MiddleLeft;
		GUI.color = thingLabelColor;
		float num = 49f;
		Widgets.Label(new Rect(num, curY, width - num, 30f), new GUIContent(th.Label));
		curY += 30f;
		return curY;
	}
}
