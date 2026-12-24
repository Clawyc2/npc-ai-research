using System;
using Verse;

namespace VerseBase;

public class RootMap : Root
{
	public Map curMap;

	public override void Start()
	{
		base.Start();
		if (MapInitData.mapToLoad.NullOrEmpty())
		{
			MapIniter_NewGame.InitNewGeneratedMap();
		}
		else
		{
			MapIniter_LoadFromFile.InitMapFromFile(MapInitData.mapToLoad);
		}
	}

	protected override void Update()
	{
		base.Update();
		try
		{
			SkyManager.UpdateSkylight();
			WindManager.UpdateWindVector();
			DragSliderManager.DragSlidersUpdate();
			realTime.Update();
			curMap.MapUpdate();
		}
		catch (Exception e)
		{
			Log.Notify_Exception(e);
			throw;
		}
	}
}
