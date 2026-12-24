using UnityEngine;

namespace Verse;

internal class BlackScreenFixer : MonoBehaviour
{
	private void Start()
	{
		if (!Screen.fullScreen)
		{
			Screen.SetResolution(Screen.width, Screen.height, Screen.fullScreen);
		}
	}
}
