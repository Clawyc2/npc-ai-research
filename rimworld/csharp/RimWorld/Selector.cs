using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace RimWorld;

public class Selector
{
	private const float PawnSelectRadius = 1f;

	private const int MaxNumSelected = 80;

	private DragBox dragBox = new DragBox();

	private List<object> selected = new List<object>();

	private bool ShiftIsHeld => Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);

	public IEnumerable<object> Selected => selected;

	public Thing SingleSelectedThing
	{
		get
		{
			if (selected.Count != 1)
			{
				return null;
			}
			if (selected[0] is Thing)
			{
				return (Thing)selected[0];
			}
			return null;
		}
	}

	public int NumSelected => selected.Count;

	public Zone SelectedZone
	{
		get
		{
			if (selected.Count == 0)
			{
				return null;
			}
			return selected[0] as Zone;
		}
		set
		{
			ClearSelection();
			if (value != null)
			{
				Select(value);
			}
		}
	}

	public void SelectorOnGUI()
	{
		dragBox.DragBoxOnGUI();
		HandleWorldClicks();
		if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape && selected.Count > 0)
		{
			ClearSelection();
			Event.current.Use();
		}
	}

	private void HandleWorldClicks()
	{
		if (Event.current.type == EventType.MouseDown)
		{
			if (Event.current.button == 0)
			{
				if (Event.current.clickCount == 1)
				{
					dragBox.active = true;
					dragBox.start = Gen.MouseWorldPosVector3();
				}
				if (Event.current.clickCount == 2)
				{
					SelectAllOfTypeUnderMouseOnScreen();
				}
				Event.current.Use();
			}
			if (Event.current.button == 1 && selected.Count > 0)
			{
				if (selected.Count == 1 && selected[0] is Pawn)
				{
					FloatMenuMaker.TryMakeFloatMenu((Pawn)selected[0]);
				}
				else
				{
					foreach (object item in selected)
					{
						if (item is Pawn pawn)
						{
							AutoOrderToCell(pawn, Gen.MouseWorldCell());
						}
					}
				}
				Event.current.Use();
			}
		}
		if (Event.current.type != EventType.MouseUp)
		{
			return;
		}
		if (Event.current.button == 0 && dragBox.active)
		{
			dragBox.active = false;
			if (!dragBox.IsValid)
			{
				SelectUnderMouse();
			}
			else
			{
				SelectInsideDragBox();
			}
		}
		Event.current.Use();
	}

	public bool IsSelected(object obj)
	{
		return selected.Contains(obj);
	}

	public void ClearSelection()
	{
		SelectionDrawer.Clear();
		selected.Clear();
	}

	public void Deselect(object obj)
	{
		if (selected.Contains(obj))
		{
			selected.Remove(obj);
		}
	}

	private void Select(object obj)
	{
		if (obj == null)
		{
			Log.Error("Cannot select null.");
		}
		if (SelectedZone != null && !(obj is Zone))
		{
			ClearSelection();
		}
		if (obj is Zone && SelectedZone == null)
		{
			ClearSelection();
		}
		if (selected.Count < 80)
		{
			PlaySelectionSoundFor(obj);
			selected.Add(obj);
			SelectionDrawer.Notify_Selected(obj);
		}
	}

	private void PlaySelectionSoundFor(object obj)
	{
		if (obj is Pawn && ((Pawn)obj).Faction == Faction.OfColony && ((Pawn)obj).RaceProps.humanoid)
		{
			SoundDefOf.ColonistSelected.PlayOneShotOnCamera();
		}
		else if (obj is Thing)
		{
			SoundDefOf.ThingSelected.PlayOneShotOnCamera();
		}
		else if (obj is Zone)
		{
			SoundDefOf.ZoneSelected.PlayOneShotOnCamera();
		}
		else
		{
			Log.Warning("Can't determine selection sound for " + obj);
		}
	}

	private void SelectInsideDragBox()
	{
		if (!ShiftIsHeld)
		{
			ClearSelection();
		}
		List<Thing> list = ThingSelectionUtility.MultiSelectableThingsInScreenRectDistinct(dragBox.ScreenRect).ToList();
		Predicate<Thing> isColonist = (Thing t) => t.Faction == Faction.OfColony && t.def.eType == EntityType.Pawn && ((Pawn)t).RaceProps.humanoid;
		if (list.Any((Thing t) => isColonist(t)))
		{
			list.RemoveAll((Thing t) => !isColonist(t));
		}
		else
		{
			Predicate<Thing> isRaiderHumanoid = (Thing t) => t.HostileTo(Faction.OfColony) && t.def.eType == EntityType.Pawn && ((Pawn)t).RaceProps.humanoid;
			if (list.Any((Thing t) => isRaiderHumanoid(t)))
			{
				list.RemoveAll((Thing t) => !isRaiderHumanoid(t));
			}
			else
			{
				Predicate<Thing> isResource = (Thing t) => t.def.CountAsResource;
				if (list.Any((Thing t) => isResource(t)))
				{
					list.RemoveAll((Thing t) => !isResource(t));
				}
				else
				{
					Predicate<Thing> isAnimal = (Thing t) => t.def.eType == EntityType.Pawn && !((Pawn)t).RaceProps.humanoid;
					if (list.Any((Thing t) => isAnimal(t)))
					{
						list.RemoveAll((Thing t) => !isAnimal(t));
					}
				}
			}
		}
		bool flag = false;
		foreach (Thing item in list)
		{
			flag = true;
			Select(item);
		}
		if (!flag)
		{
			SelectUnderMouse();
		}
	}

	private IEnumerable<object> SelectableObjectsUnderMouse()
	{
		if (!Gen.MouseWorldCell().InBounds())
		{
			yield break;
		}
		List<Thing> selectableList = GenUI.ThingsUnderMouse(1f, new TargetingParameters
		{
			mustBeSelectable = true,
			canTargetPawns = true,
			canTargetBuildings = true,
			canTargetItems = true
		});
		if (selectableList.Count > 0 && selectableList[0] is Pawn && (selectableList[0].DrawPos - Gen.MouseWorldPosVector3()).MagnitudeHorizontal() < 0.4f)
		{
			for (int i = selectableList.Count - 1; i >= 0; i--)
			{
				Thing t = selectableList[i];
				if (t.def.eType == EntityType.Pawn && (t.DrawPos - Gen.MouseWorldPosVector3()).MagnitudeHorizontal() > 0.4f)
				{
					selectableList.Remove(t);
				}
			}
		}
		foreach (Thing item in selectableList)
		{
			yield return item;
		}
		Zone z = Find.ZoneManager.ZoneAt(Gen.MouseWorldCell());
		if (z != null)
		{
			yield return z;
		}
	}

	public static IEnumerable<object> SelectableObjectsAt(IntVec3 sq)
	{
		foreach (Thing t in Find.ThingGrid.ThingsAt(sq))
		{
			if (t.SelectableNow())
			{
				yield return t;
			}
		}
		Zone z = Find.ZoneManager.ZoneAt(sq);
		if (z != null)
		{
			yield return z;
		}
	}

	private void SelectUnderMouse()
	{
		List<object> list = SelectableObjectsUnderMouse().ToList();
		if (list.Count == 0)
		{
			if (!ShiftIsHeld)
			{
				ClearSelection();
			}
		}
		else if (list.Count == 1)
		{
			object obj2 = list[0];
			if (!ShiftIsHeld)
			{
				ClearSelection();
				Select(obj2);
			}
			else if (!selected.Contains(obj2))
			{
				Select(obj2);
			}
			else
			{
				Deselect(obj2);
			}
		}
		else
		{
			if (list.Count <= 1)
			{
				return;
			}
			object obj3 = list.Where((object obj) => selected.Contains(obj)).FirstOrDefault();
			if (obj3 != null)
			{
				if (ShiftIsHeld)
				{
					foreach (object item in list)
					{
						if (selected.Contains(item))
						{
							Deselect(item);
						}
					}
					return;
				}
				int num = list.IndexOf(obj3) + 1;
				if (num >= list.Count)
				{
					num -= list.Count;
				}
				ClearSelection();
				Select(list[num]);
			}
			else
			{
				if (!ShiftIsHeld)
				{
					ClearSelection();
				}
				Select(list[0]);
			}
		}
	}

	public void SelectNextAt(IntVec3 sq)
	{
		if (Selected.Count() != 1)
		{
			Log.Error("Cannot select next at with < or > 1 selected.");
			return;
		}
		List<object> list = SelectableObjectsAt(sq).ToList();
		int num = list.IndexOf(SingleSelectedThing) + 1;
		if (num >= list.Count)
		{
			num -= list.Count;
		}
		ClearSelection();
		Select(list[num]);
	}

	private void SelectAllOfTypeUnderMouseOnScreen()
	{
		List<object> list = SelectableObjectsUnderMouse().ToList();
		if (list.Count <= 0)
		{
			return;
		}
		Thing clickedThing = list[0] as Thing;
		if (clickedThing == null || clickedThing.def.neverMultiSelect)
		{
			return;
		}
		IEnumerable enumerable = ThingSelectionUtility.MultiSelectableThingsInScreenRectDistinct(new Rect(0f, 0f, Screen.width, Screen.height));
		Predicate<Thing> predicate = delegate(Thing t)
		{
			if (t.def != clickedThing.def || IsSelected(t) || t.Faction != clickedThing.Faction)
			{
				return false;
			}
			if (clickedThing is Pawn pawn)
			{
				Pawn pawn2 = t as Pawn;
				if (pawn2.RaceProps != pawn.RaceProps)
				{
					return false;
				}
			}
			return true;
		};
		foreach (Thing item in enumerable)
		{
			if (predicate(item))
			{
				Select(item);
			}
		}
	}

	public void SelectNextColonist()
	{
		if (SingleSelectedThing == null || !(SingleSelectedThing is Pawn) || SingleSelectedThing.Faction != Faction.OfColony)
		{
			SingleSelectAndJumpTo(Find.ListerPawns.FreeColonists.FirstOrDefault());
			return;
		}
		bool flag = false;
		foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
		{
			if (flag)
			{
				SingleSelectAndJumpTo(freeColonist);
				return;
			}
			if (freeColonist == SingleSelectedThing)
			{
				flag = true;
			}
		}
		SingleSelectAndJumpTo(Find.ListerPawns.FreeColonists.FirstOrDefault());
	}

	public void SelectPreviousColonist()
	{
		if (SingleSelectedThing == null || !(SingleSelectedThing is Pawn) || SingleSelectedThing.Faction != Faction.OfColony)
		{
			SingleSelectAndJumpTo(Find.ListerPawns.FreeColonists.LastOrDefault());
			return;
		}
		Thing thing = null;
		foreach (Pawn freeColonist in Find.ListerPawns.FreeColonists)
		{
			if (SingleSelectedThing == freeColonist)
			{
				if (thing != null)
				{
					SingleSelectAndJumpTo(thing);
				}
				else
				{
					SingleSelectAndJumpTo(Find.ListerPawns.FreeColonists.LastOrDefault());
				}
				break;
			}
			thing = freeColonist;
		}
	}

	private void SingleSelectAndJumpTo(Thing t)
	{
		if (t != null)
		{
			ClearSelection();
			Select(t);
			Find.CameraMap.JumpTo(t.Position);
		}
	}

	private static void AutoOrderToCell(Pawn pawn, IntVec3 dest)
	{
		foreach (FloatMenuOption item in FloatMenuMaker.ChoicesAtFor(dest, pawn))
		{
			if (item.autoTakeable)
			{
				item.Chosen(colonistOrdering: true);
				break;
			}
		}
	}
}
