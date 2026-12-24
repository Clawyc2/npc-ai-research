using UnityEngine;

namespace Verse;

public class RealTime : Saveable
{
	private float lastRealTime;

	public float realDeltaTime;

	public RealtimeMoteList moteList = new RealtimeMoteList();

	public float timeUnpaused;

	public void ExposeData()
	{
		Scribe_Values.LookValue(ref timeUnpaused, "timeUnpaused", 0f);
	}

	public void Update()
	{
		realDeltaTime = Time.realtimeSinceStartup - lastRealTime;
		lastRealTime = Time.realtimeSinceStartup;
		moteList.MoteListUpdate();
		if (Game.Mode == GameMode.OnMap && !Find.TickManager.Paused)
		{
			timeUnpaused += Time.deltaTime;
		}
	}
}
