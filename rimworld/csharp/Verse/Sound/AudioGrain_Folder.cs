using System.Collections.Generic;
using UnityEngine;

namespace Verse.Sound;

public class AudioGrain_Folder : AudioGrain
{
	[LoadAlias("clipPath")]
	public string clipFolderPath = string.Empty;

	public override IEnumerable<ResolvedGrain> GetResolvedGrains()
	{
		foreach (AudioClip folderClip in ContentFinder<AudioClip>.GetAllInFolder(clipFolderPath))
		{
			yield return new ResolvedGrain_Clip(folderClip);
		}
	}
}
