using UnityEngine;
using VerseBase;

namespace RimWorld;

public static class PowerOverlayMats
{
	public static readonly Material MatTransmitterAtlas;

	public static readonly Material MatConnectorBase;

	public static readonly Material MatConnectorLine;

	public static readonly Material MatConnectorAnticipated;

	public static readonly Material MatConnectorBaseAnticipated;

	static PowerOverlayMats()
	{
		MatTransmitterAtlas = MaterialPool.MatFrom("Things/Special/Power/TransmitterAtlas", MatBases.MetaOverlay);
		MatConnectorBase = MaterialPool.MatFrom("Things/Special/Power/OverlayBase", MatBases.MetaOverlay);
		MatConnectorLine = MaterialPool.MatFrom("Things/Special/Power/OverlayWire", MatBases.MetaOverlay);
		MatConnectorAnticipated = MaterialPool.MatFrom("Things/Special/Power/OverlayWireAnticipated", MatBases.MetaOverlay);
		MatConnectorBaseAnticipated = MaterialPool.MatFrom("Things/Special/Power/OverlayBaseAnticipated", MatBases.MetaOverlay);
		MatTransmitterAtlas.renderQueue = 3600;
		MatConnectorBase.renderQueue = 3600;
		MatConnectorLine.renderQueue = 3600;
	}
}
