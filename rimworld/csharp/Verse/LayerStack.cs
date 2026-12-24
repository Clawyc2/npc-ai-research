using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse.Sound;

namespace Verse;

public class LayerStack
{
	private const float SuperimposeAvoidThreshold = 8f;

	private const float SuperimposeAvoidOffset = 16f;

	private const float SuperimposeAvoidOffsetMinEdge = 200f;

	private List<Layer> layers = new List<Layer>();

	private Layer clickedLayer;

	public Layer TopLayer
	{
		get
		{
			if (layers.Count > 0)
			{
				return layers[layers.Count - 1];
			}
			return null;
		}
	}

	public bool HasOpenGameDialog
	{
		get
		{
			foreach (Layer layer in layers)
			{
				if (layer.category == LayerCategory.GameDialog)
				{
					return true;
				}
			}
			return false;
		}
	}

	public int LayerCount => layers.Count;

	public bool ForcePause => layers.Any((Layer d) => d.forcePause);

	public bool PreventCameraMotion => layers.Any((Layer d) => !(d is EditWindow));

	public Layer_FloatMenu FloatMenu => layers.FirstOrDefault((Layer l) => l is Layer_FloatMenu) as Layer_FloatMenu;

	public IEnumerator<Layer> GetEnumerator()
	{
		return ((IEnumerable<Layer>)layers).GetEnumerator();
	}

	public T FirstLayerOfType<T>() where T : Layer
	{
		return (T)layers.FirstOrDefault((Layer la) => la is T);
	}

	public void LayersUpdate()
	{
		for (int num = layers.Count - 1; num >= 0; num--)
		{
			layers[num].LayerUpdate();
		}
	}

	public void LayerStackOnGui()
	{
		if (Event.current.type != EventType.Repaint && Event.current.type != EventType.Layout)
		{
			for (int num = layers.Count - 1; num >= 0; num--)
			{
				layers[num].LayerOnGui();
			}
		}
		else
		{
			int num2;
			for (num2 = 0; num2 < layers.Count; num2++)
			{
				int count = layers.Count;
				layers[num2].LayerOnGui();
				num2 -= count - layers.Count;
			}
		}
		if (Event.current.type == EventType.Layout && clickedLayer != null)
		{
			layers.Remove(clickedLayer);
			InsertAtTopOfCategory(clickedLayer);
			clickedLayer = null;
		}
	}

	public Layer TopLayerOfType(Type t)
	{
		for (int i = 0; i < layers.Count; i++)
		{
			if (layers[i].GetType() == t)
			{
				return layers[i];
			}
		}
		return null;
	}

	public bool IsOpen(Type t)
	{
		return TopLayerOfType(t) != null;
	}

	public bool TryClose(Type t)
	{
		Layer layer = TopLayerOfType(t);
		if (layer != null)
		{
			layer.Close();
			return true;
		}
		return false;
	}

	public void Remove(Layer dialog)
	{
		layers.Remove(dialog);
		if (Game.Mode == GameMode.Entry && !layers.Any((Layer d) => !(d is EditWindow)))
		{
			Add(new Page_MainMenu());
		}
	}

	public void Add(Layer newLayer)
	{
		if (newLayer.exclusive && IsOpen(newLayer.GetType()))
		{
			return;
		}
		if (newLayer.clearNonEditDialogs)
		{
			layers.RemoveAll((Layer d) => !(d is EditWindow));
		}
		if (newLayer is EditWindow)
		{
			while (!(newLayer.winRect.x > (float)Screen.width - 200f) && !(newLayer.winRect.y > (float)Screen.height - 200f))
			{
				bool flag = false;
				foreach (Layer item in layers.Where((Layer di) => di is EditWindow))
				{
					if (Mathf.Abs(item.winRect.x - newLayer.winRect.x) < 8f && Mathf.Abs(item.winRect.y - newLayer.winRect.y) < 8f)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					break;
				}
				newLayer.winRect.x += 16f;
				newLayer.winRect.y += 16f;
			}
		}
		if (newLayer.category == LayerCategory.Undefined)
		{
			Log.Error(string.Concat(newLayer.GetType(), " has no category. Defaulting to Super..."));
			newLayer.category = LayerCategory.Super;
		}
		InsertAtTopOfCategory(newLayer);
		if (newLayer.soundAppear != null)
		{
			newLayer.soundAppear.PlayOneShotOnCamera();
		}
	}

	private void InsertAtTopOfCategory(Layer newLayer)
	{
		int num = layers.Count;
		while (num > 0 && layers[num - 1].category > newLayer.category)
		{
			num--;
		}
		layers.Insert(num, newLayer);
	}

	internal void Notify_Clicked(Layer dialog)
	{
		clickedLayer = dialog;
	}
}
